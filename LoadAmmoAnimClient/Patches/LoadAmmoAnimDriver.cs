using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using HarmonyLib;
using Manimal.LoadAmmoAnim.CustomEFTData;
using SPT.Reflection.Patching;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

namespace Manimal.LoadAmmoAnim.Patches
{
    // event seam used by the Fika compat assembly. the main client raises these
    // for local-player session lifecycle changes, the Fika layer subscribes and
    // turns them into network packets. fire-and-forget — handlers must not throw.
    internal static class LoadAmmoAnimEvents
    {
        public static event Action<Player, string, float> AnimStarted;
        public static event Action<Player, bool> AnimStopped;
        public static event Action<Player, string> MagSwapped;

        internal static void RaiseStarted(Player p, string magTpl, float speed)
        {
            try { AnimStarted?.Invoke(p, magTpl, speed); }
            catch (Exception ex) { Plugin.LogSource?.LogError($"[LoadAmmoAnim] AnimStarted handler threw: {ex.Message}"); }
        }

        internal static void RaiseStopped(Player p, bool playPutAway)
        {
            try { AnimStopped?.Invoke(p, playPutAway); }
            catch (Exception ex) { Plugin.LogSource?.LogError($"[LoadAmmoAnim] AnimStopped handler threw: {ex.Message}"); }
        }

        internal static void RaiseMagSwapped(Player p, string magTpl)
        {
            try { MagSwapped?.Invoke(p, magTpl); }
            catch (Exception ex) { Plugin.LogSource?.LogError($"[LoadAmmoAnim] MagSwapped handler threw: {ex.Message}"); }
        }
    }

    // Keep task completion independent of Unity objects. A late completion after a
    // full magazine belongs to the previous batch, even if a new load has begun.
    internal sealed class LoadBatch
    {
        private int _count;
        public bool IsLoading => Volatile.Read(ref _count) > 0;
        public bool Begin() => Interlocked.Increment(ref _count) == 1;
        public void End()
        {
            int count;
            do
            {
                count = Volatile.Read(ref _count);
                if (count == 0) return;
            } while (Interlocked.CompareExchange(ref _count, count - 1, count) != count);
        }
    }

    // Identity is per animation, including the deferred draw and final put-away.
    // A pooled controller can be used again before the old coroutine resumes.
    internal sealed class AnimationRun
    {
        public bool Observed;
        public bool Announced;
        public bool Ending;
        public Player.AbstractHandsController Dropping;
        public bool Dropped;
        public int SwapRevision;
        public LoadAmmoBundleController Controller;
    }

    // per-player session bag. one of these per Player that has ever started a load.
    // keeps everything that used to be on the static LoadAmmoAnimState class so
    // multi-player setups (Fika) can run independent sessions side by side.
    internal sealed class PlayerSession
    {
        // tracks how many LoadMagazineProcess sessions are alive for this player. the
        // visible anim only starts on the 0 to 1 edge.
        public LoadBatch Loads = new LoadBatch();
        public AnimationRun Run;
        public bool IsOurAnimation => Run != null && !Run.Ending;
        public LoadAmmoBundleController ActiveController => Run?.Controller;

        // seconds per round at the player's current mag drills level. reset from
        // _loadOneAmmoSpeed each session, then follows _cooldown per round for the elite ramp.
        public float LoadOneAmmoSpeed = 1f;

        // armed at the start of each session, consumed by LoadMagazineDrawDelayPatch on
        // the first bullet only. that way we only stretch the initial delay, not every one.
        public bool DrawPhasePending;

        // rounds are coming out instead of going in.
        public bool Unloading;

        // the same as DrawPhasePending for unloading, but armed for every magazine: the first round
        // waits for the hands to reach it.
        public bool FirstRoundPending;
        private TaskCompletionSource<bool> _hands;

        // holstering, drawing and a swap together stay well under this
        private const int HandsMaxWaitMs = 3000;

        public Task WaitForHands()
        {
            ReleaseHands();
            _hands = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            return Task.WhenAny(_hands.Task, Task.Delay(HandsMaxWaitMs));
        }

        public void ReleaseHands()
        {
            _hands?.TrySetResult(true);
            _hands = null;
        }

        // template id of the mag we are loading. captured in LoadMagazineProcess.Start, so
        // ApplyMeshSelection knows which mesh to switch on.
        public string CurrentMagTemplateId;
        // Keep the chosen animation stable for the draw, loop and put-away, including chained loads.
        public string AnimationTemplateId;

        // the live mag item. AnimLoop checks this every frame to know when its full
        // and we should stop.
        public Magazine CurrentMag;

        // the renderer we enabled this session. cleared in tear-down so the bundle
        // returns to pool clean.
        public MeshRenderer ActiveRenderer;

        public MagazineRoundStack Rounds;

        // set when the real magazine model is in use instead of a baked mesh.
        public LiveMagVisual Live;

        public bool IsLoading => Loads.IsLoading;
    }

    // registry of per-player sessions. patches that have a Player handle look up
    // through here. patches without one (rare) fall back to MainPlayer.
    internal static class LoadAmmoAnimState
    {
        private static readonly Dictionary<Player, PlayerSession> _sessions =
            new Dictionary<Player, PlayerSession>();

        public static PlayerSession Get(Player player)
        {
            if (player == null) return null;
            if (!_sessions.TryGetValue(player, out var s))
                _sessions[player] = s = new PlayerSession();
            return s;
        }

        public static PlayerSession TryGet(Player player)
        {
            if (player == null) return null;
            _sessions.TryGetValue(player, out var s);
            return s;
        }

        public static void Clear(Player player)
        {
            if (player == null) return;
            _sessions.Remove(player);
        }

        // global probe for patches without a player handle (eg. CLA's static methods).
        public static bool AnyIsOurAnimation()
        {
            foreach (var s in _sessions.Values)
                if (s.IsOurAnimation) return true;
            return false;
        }

        public static void OnLoadingStarted(Player player)
        {
            if (player == null) return;
            var s = Get(player);
            // only start a new anim on the 0 to 1 edge. anything else is just an extra
            // session piling on top of one we are already animating for.
            if (s.Loads.Begin() && !s.IsOurAnimation)
                LoadAmmoAnimDriver.QueueStart(player, s, observed: false);
        }

        public static void RemoveDestroyed()
        {
            foreach (var player in new List<Player>(_sessions.Keys))
                if (player == null) _sessions.Remove(player);
        }

        // Pass the owner of an animated load through Harmony's per-call state.
        // A skipped load must never decrement another load's count on completion.
        public static Player BeginLoad(
            InventoryController owner, Magazine mag, Ammo sourceAmmo, float secondsPerRound) =>
            Begin(owner, mag, sourceAmmo, secondsPerRound, unloading: false);

        public static Player BeginUnload(InventoryController owner, Magazine mag, float secondsPerRound) =>
            Plugin.AnimateUnloading.Value && mag != null && mag.Count > 0 && ExtendedClips.CanUnload
                ? Begin(owner, mag, null, secondsPerRound, unloading: true)
                : null;

        private static Player Begin(
            InventoryController owner, Magazine mag, Ammo sourceAmmo, float secondsPerRound, bool unloading)
        {
            var player = LocalOwner(owner);
            if (player == null || !MagAnimLookup.TryResolve(mag?.Template as MagazineTemplate, out var donor)) return null;
            var session = Get(player);

            if (secondsPerRound > 0f) session.LoadOneAmmoSpeed = secondsPerRound;
            session.CurrentMagTemplateId = mag.TemplateId;
            session.AnimationTemplateId = donor;
            // Snapshot before Start can add a round, not after drawing the magazine.
            // CLA can switch source stacks without starting a new animation.
            if (!session.IsOurAnimation || session.CurrentMag != mag || session.Rounds == null
                || session.Unloading != unloading)
                session.Rounds = new MagazineRoundStack(mag, sourceAmmo) { Unloading = unloading };
            else
                session.Rounds.Source = sourceAmmo;
            session.CurrentMag = mag;
            session.Unloading = unloading;
            session.FirstRoundPending = unloading;

            OnLoadingStarted(player);
            return player;
        }

        public static void TrackLoadEnd(Player player, Task<IResult> process)
        {
            var batch = TryGet(player)?.Loads;
            if (batch == null) return;
            if (process == null || process.IsCompleted) batch.End();
            else process.ContinueWith(_ => batch.End(), TaskScheduler.Default);
        }

        private static Player LocalOwner(InventoryController owner)
        {
            var player = Singleton<GameWorld>.Instance?.MainPlayer;
            return player != null && player.InventoryController == owner ? player : null;
        }

        public static void OnLoadingEnded(Player player)
        {
            TryGet(player)?.Loads.End();
        }
    }

    // creates the virtual bundle item, runs the controller swap, drives the per-frame
    // loop that watches mag count and triggers teardown.
    internal static class LoadAmmoAnimDriver
    {
        // matches the template id in hidden_anim_STANAGS.jsonc. factory.CreateItem
        // produces LoadAmmoBundleItem via WTTClientCommonLib's [CustomParent].
        private const string BundleItemTplId = "69d69c70ed183ba9c882f7f7";

        // length of the bundle's draw clip. LoadMagazineDrawDelayPatch pads the
        // first-bullet wait by this, scaled to the actual playback speed.
        internal const float DrawClipSeconds = 0.667f;

        // how long the other clips take when a round takes a second. every one is DrawClipSeconds long in the
        // bundle. changing magazines takes as long as bsgs swap in either style
        private const float LoadSwapSeconds = 0.867f;
        // bsgs unloading loop is a third of a second, so the clips that go with it count triple
        private const float UnloadDrawSeconds = 1f;
        private const float UnloadPutAwaySeconds = 1.7f;
        private const float UnloadSwapSeconds = 2.4f;

        // ceiling on the put-away wait. clip is roughly 1s.
        private const float PutAwayMaxWaitSeconds = 1.5f;

        // CLA can finish a load for a tick between bullets, so we wait this
        // long before deciding the session is actually over.
        private const float ClaStopTimeoutSeconds = 0.3f;

        // process-wide flag, the asset cache is shared across players.
        private static bool _bundleWarmed;

        internal static void QueueStart(Player player, PlayerSession session, bool observed)
        {
            var hands = player.HandsController;
            var previous = session.Run;
            // Reliable ordered packets can deliver Stop and Start before EFT's
            // hide callback fires. Continue that one drop with the newest magazine.
            if (observed && previous != null && previous.Observed && previous.Ending
                && !ReferenceEquals(previous.Dropping, null)
                && (hands == null || ReferenceEquals(hands, previous.Dropping)))
            {
                previous.Ending = false;
                return;
            }
            if (hands == null || hands.Destroyed)
            {
                if (observed) session.Loads = new LoadBatch();
                return;
            }

            // A new load can arrive while the last put-away is still on screen.
            // Reuse that bundle without dropping it again. Old work loses ownership.
            var run = new AnimationRun { Observed = observed };
            if (previous != null && ReferenceEquals(previous.Controller, hands))
                run.Controller = previous.Controller;
            else if (previous != null)
                ClearMagVisual(session);
            session.Run = run;
            session.DrawPhasePending = !observed && !session.Unloading;
            RunCoroutine(player, run, StartNextFrame(player, run, hands));
        }

        private static bool Current(Player player, AnimationRun run) =>
            player != null && LoadAmmoAnimState.TryGet(player)?.Run == run;

        // Unity stops an iterator that throws. Always release our hands on that path.
        private static void RunCoroutine(Player player, AnimationRun run, IEnumerator routine,
            bool canFinishInline = false)
        {
            try
            {
                // A synchronous swap can complete without returning a Coroutine.
                if (player.StartCoroutine(Guarded(player, run, routine)) == null && !canFinishInline
                    && Current(player, run))
                    EndRun(player, run, false);
            }
            catch (Exception ex)
            {
                Plugin.LogSource?.LogError($"[LoadAmmoAnim] Starting animation coroutine: {ex.Message}");
                EndRun(player, run, false);
            }
        }

        private static IEnumerator Guarded(Player player, AnimationRun run, IEnumerator routine)
        {
            while (Current(player, run))
            {
                bool more;
                try { more = routine.MoveNext(); }
                catch (Exception ex)
                {
                    Plugin.LogSource?.LogError($"[LoadAmmoAnim] Animation interrupted: {ex}");
                    EndRun(player, run, false);
                    yield break;
                }
                if (!more) yield break;
                yield return routine.Current;
            }
        }

        private static bool CanDrop(Player player, Player.AbstractHandsController original) =>
            original != null && !original.Destroyed && ReferenceEquals(player.HandsController, original);

        private static IEnumerator StartNextFrame(Player player, AnimationRun run, Player.AbstractHandsController original)
        {
            yield return null;
            var session = LoadAmmoAnimState.TryGet(player);
            if (!session.IsLoading || !CanDrop(player, original))
            {
                EndRun(player, run, false);
                yield break;
            }

            var bundleItem = run.Controller == null ? CreateBundleItem() : null;
            if (run.Controller == null && bundleItem == null)
            {
                Plugin.LogSource?.LogWarning("[LoadAmmoAnim] could not obtain bundle item, skipping animation.");
                EndRun(player, run, false);
                yield break;
            }

            if (!_bundleWarmed && bundleItem?.UsePrefab != null)
            {
                var assets = Singleton<ObjectsFactory>.Instance?.EasyAssets;
                if (assets != null)
                {
                    var retain = assets.RetainSeparateTask(new[] { bundleItem.UsePrefab.path });
                    while (!retain.IsCompleted && session.IsLoading) yield return null;
                    if (session.IsLoading)
                    {
                        var job = retain.Result?.LoadingJob;
                        while (job != null && !job.IsCompleted && session.IsLoading) yield return null;
                        if (job != null && (job.IsCanceled || job.IsFaulted))
                            throw new InvalidOperationException("Bundle loading failed.");
                        _bundleWarmed = session.IsLoading;
                    }
                }
            }

            if (!session.IsLoading || !CanDrop(player, original))
            {
                EndRun(player, run, false);
                yield break;
            }

            if (!run.Observed)
            {
                run.Announced = true;
                LoadAmmoAnimEvents.RaiseStarted(player, session.CurrentMagTemplateId, session.LoadOneAmmoSpeed);
                if (!Current(player, run)) yield break;
            }
            if (run.Controller != null)
            {
                ClearMagVisual(session);
                BeginPlayback(player, run, redraw: true);
                yield break;
            }

            try { player.StopBlindFire(); } catch { }
            try { player.RemoveLeftHandItem(); } catch { }
            if (!Current(player, run) || !CanDrop(player, original))
            {
                EndRun(player, run, false);
                yield break;
            }

            run.Dropping = original;
            try
            {
                player.DropCurrentController(
                    () => CreateAndSpawnBundleController(player, run, original, bundleItem),
                    fastDrop: false, nextControllerItem: bundleItem);
            }
            catch
            {
                run.Dropping = null;
                run.Dropped = player.HandsController == null;
                throw;
            }

            // Another action can take the hands without ever delivering our hide
            // callback. Retire the run so CLA and remote players aren't left waiting.
            while (!ReferenceEquals(run.Dropping, null))
            {
                yield return null;
                if (ReferenceEquals(run.Dropping, null)) yield break;
                if (player.HandsController != null && ReferenceEquals(player.HandsController, original))
                    continue;
                run.Dropping = null;
                run.Dropped = player.HandsController == null;
                EndRun(player, run, false);
                yield break;
            }
        }

        private static void CreateAndSpawnBundleController(Player player, AnimationRun run,
            Player.AbstractHandsController original, LoadAmmoBundleItem bundleItem)
        {
            if (!Current(player, run) || !ReferenceEquals(run.Dropping, original)) return;
            run.Dropping = null;
            try
            {
                var hands = player.HandsController;
                if (hands != null && !ReferenceEquals(hands, original))
                {
                    EndRun(player, run, false);
                    return;
                }

                // After Drop completes only its original controller may be removed.
                run.Dropped = true;
                if (hands != null) player.DestroyController();
                if (!Current(player, run)) return;
                var session = LoadAmmoAnimState.TryGet(player);
                if (player.HandsController != null || run.Ending || !session.IsLoading)
                {
                    EndRun(player, run, false);
                    return;
                }

                // The bundle lives on UsePrefab rather than the item's default Prefab.
                var controller = Player.ItemHandsController.smethod_1<LoadAmmoBundleController>(
                    player, bundleItem, new Player.ItemHandsController.Delegate8(
                        Singleton<ObjectsFactory>.Instance.CreateItemUsablePrefab));
                if (controller == null)
                    throw new InvalidOperationException("The bundle factory returned no controller.");

                try
                {
                    Player.UsableItemController.Setup<LoadAmmoBundleController>(controller, player);
                    if (controller.BundleAnimator == null)
                        throw new InvalidOperationException("The bundle has no animator.");
                }
                catch
                {
                    // Setup failed before SpawnController attached the component.
                    // DestroyController only knows about a controller already in hands.
                    if (Current(player, run) && player.HandsController == null && controller != null)
                    {
                        try { controller.Destroy(); }
                        finally { UnityEngine.Object.Destroy(controller); }
                    }
                    throw;
                }
                if (!Current(player, run) || player.HandsController != null)
                {
                    EndRun(player, run, false);
                    return;
                }
                run.Controller = controller;
                player.SpawnController(controller, () => { });
                BeginPlayback(player, run, redraw: false);
            }
            catch (Exception ex)
            {
                Plugin.LogSource?.LogError($"[LoadAmmoAnim] CreateAndSpawnBundleController threw: {ex}");
                EndRun(player, run, false);
            }
        }

        private static float RoundSpeed(PlayerSession session) =>
            session.LoadOneAmmoSpeed > 0f ? 1f / session.LoadOneAmmoSpeed : 1f;

        private static float ClipSpeed(PlayerSession session, float seconds) =>
            RoundSpeed(session) * DrawClipSeconds / seconds;

        private static float DrawSpeed(PlayerSession session) =>
            ClipSpeed(session, session.Unloading ? UnloadDrawSeconds : DrawClipSeconds);

        private static float SwapSpeed(PlayerSession session) =>
            ClipSpeed(session, session.Unloading ? UnloadSwapSeconds : LoadSwapSeconds);

        private static void BeginPlayback(Player player, AnimationRun run, bool redraw)
        {
            if (!CanPlay(player, run)) return;
            var session = LoadAmmoAnimState.TryGet(player);
            var controller = run.Controller;

            ApplyMeshSelection(player);
            controller.SetSpeeds(RoundSpeed(session), DrawSpeed(session));
            if (redraw) controller.PlayDraw(DrawSpeed(session));
            RunCoroutine(player, run, AnimLoop(player, run));
        }

        // builds a throwaway bundle item that only lives in memory. it never enters
        // any inventory and never gets consumed.
        private static LoadAmmoBundleItem CreateBundleItem()
        {
            try
            {
                var factory = Singleton<ItemFactory>.Instance;
                if (factory == null) return null;
                return factory.CreateItem(
                    MongoID.Generate(false).ToString(),
                    BundleItemTplId,
                    null) as LoadAmmoBundleItem;
            }
            catch (Exception ex)
            {
                Plugin.LogSource?.LogWarning(
                    $"[LoadAmmoAnim] could not create bundle item: {ex.Message}");
                return null;
            }
        }

        // preloads the bundle at raid start so the first reload doesnt hitch waiting
        // for it to load.
        public static IEnumerator WarmBundleAsync()
        {
            _bundleWarmed = false;
            ExtendedClips.Warm();

            string bundlePath = null;
            try
            {
                var factory = Singleton<ItemFactory>.Instance;
                if (factory != null)
                {
                    var tmp = factory.CreateItem(
                        MongoID.Generate(false).ToString(),
                        BundleItemTplId, null) as LoadAmmoBundleItem;
                    bundlePath = tmp?.UsePrefab?.path;
                }
            }
            catch { }

            if (string.IsNullOrEmpty(bundlePath)) yield break;

            var poolManager = Singleton<ObjectsFactory>.Instance;
            if (poolManager?.EasyAssets == null) yield break;

            var retainTask = poolManager.EasyAssets.RetainSeparateTask(new[] { bundlePath });
            while (!retainTask.IsCompleted) yield return null;

            if (!retainTask.IsFaulted && retainTask.Result?.LoadingJob != null)
            {
                var loadTask = retainTask.Result.LoadingJob;
                while (!loadTask.IsCompleted) yield return null;
            }

            _bundleWarmed = true;
        }

        // finds the target renderer and enables it. all other meshes are already
        // disabled in the bundle. controller's prefab root is the spawned bundle
        // gameobject, so GetComponentsInChildren only walks our small bundle.
        private static void ApplyMeshSelection(Player player)
        {
            var session = LoadAmmoAnimState.TryGet(player);
            if (session == null) return;

            string targetMesh = MagAnimLookup.GetMeshName(session.AnimationTemplateId);

            // a chained magazine can belong to another family: the draw that follows has to be its own
            if (session.ActiveController != null)
                session.ActiveController.SelectMagazine(session.AnimationTemplateId, session.Unloading);

            var prefabRoot = session.ActiveController?.ControllerGameObject;
            if (prefabRoot == null)
            {
                Plugin.LogSource?.LogWarning(
                    "[LoadAmmoAnim] ApplyMeshSelection: ControllerGameObject is null. is the bundle loaded?");
                return;
            }

            // observed players have no magazine item on this client, they keep the baked mesh.
            if (Plugin.UseRealModels.Value && session.CurrentMag != null)
            {
                session.Live = LiveMagVisual.TryAttach(
                    prefabRoot, player, session.CurrentMag, session.Rounds, session.ActiveController);
                if (session.Live) return;
            }

            foreach (var mr in prefabRoot.GetComponentsInChildren<MeshRenderer>(true))
            {
                if (mr.gameObject.name != targetMesh) continue;
                mr.enabled = true;
                session.ActiveRenderer = mr;
                return;
            }

            Plugin.LogSource?.LogWarning(
                $"[LoadAmmoAnim] couldn't find mesh '{targetMesh}' under ControllerGameObject.");
        }

        // drops whichever magazine visual this session put up.
        private static void ClearMagVisual(PlayerSession session)
        {
            if (session == null) return;
            var live = session.Live;
            var renderer = session.ActiveRenderer;
            session.Live = null;
            session.ActiveRenderer = null;
            if (renderer != null) renderer.enabled = false;
            if (live) live.Detach();
        }

        // the game can finish loading a round before the hands have pushed it in. cutting to the
        // put-away there skips it, so when one is still on its way (or the mag just filled) the loop
        // in progress plays to its end first. a plain cancel doesnt wait.
        private static IEnumerator FinishRound(PlayerSession session, LoadAmmoBundleController controller, bool magFull)
        {
            var live = session.Live;
            if (!live || !(magFull || !live.CaughtUp)) yield break;

            float deadline = Time.unscaledTime + session.LoadOneAmmoSpeed * 1.5f;
            while (controller && live && session.Live == live && Time.unscaledTime < deadline
                   && !(live.CaughtUp && live.AtLoopStart))
                yield return null;
        }

        // unloading: the round in the fingers has left the magazine already, so the loop plays out. the last one can
        // still be waiting for its loop when the game is done with it
        private static IEnumerator FinishUnload(PlayerSession session, LoadAmmoBundleController controller)
        {
            var live = session.Live;
            if (live) live.Closing = true;
            controller.MarkLoop();
            float deadline = Time.unscaledTime + session.LoadOneAmmoSpeed * 2.5f;
            while (controller && Time.unscaledTime < deadline)
            {
                if (controller.LoopEnded)
                {
                    if (!live || !live.Behind || !controller.InLoop) yield break;
                    controller.MarkLoop();
                }
                yield return null;
            }
        }

        private static bool OwnsHands(Player player, AnimationRun run) =>
            run.Controller != null && ReferenceEquals(player.HandsController, run.Controller);

        private static bool CanPlay(Player player, AnimationRun run)
        {
            if (!Current(player, run) || run.Ending) return false;
            if (OwnsHands(player, run)) return true;
            EndRun(player, run, false);
            return false;
        }

        // CLA is already inside TrySetLastEquippedWeapon. Leave the equip to its caller.
        internal static void StopAnimationInstantly(Player player)
        {
            var run = LoadAmmoAnimState.TryGet(player)?.Run;
            if (run != null) EndRun(player, run, false, equip: false);
        }

        private static void EndRun(Player player, AnimationRun run, bool putAway, bool equip = true)
        {
            if (!Current(player, run)) return;
            var session = LoadAmmoAnimState.TryGet(player);
            run.Ending = true;
            session.DrawPhasePending = false;
            session.FirstRoundPending = false;
            session.ReleaseHands();
            if (run.Observed) session.Loads = new LoadBatch();
            if (run.Announced)
            {
                run.Announced = false;
                LoadAmmoAnimEvents.RaiseStopped(player, putAway);
            }
            if (!Current(player, run)) return;

            // A remote stop can beat the weapon's hide callback. Let that callback
            // finish the drop and restore the weapon without spawning a bundle.
            if (!ReferenceEquals(run.Dropping, null) && equip) return;
            if (putAway && OwnsHands(player, run))
                RunCoroutine(player, run, PlayPutawayThenRestore(player, run));
            else
                RestoreHands(player, run, equip);
        }

        private static IEnumerator PlayPutawayThenRestore(Player player, AnimationRun run)
        {
            var hands = run.Controller;
            hands.PlayPutAway(ClipSpeed(LoadAmmoAnimState.TryGet(player),
                hands.Unloading ? UnloadPutAwaySeconds : DrawClipSeconds));
            float deadline = Time.unscaledTime + PutAwayMaxWaitSeconds;
            while (Time.unscaledTime < deadline && OwnsHands(player, run)
                   && !run.Controller.IsPutAwayNearlyDone())
                yield return null;

            RestoreHands(player, run, true);
        }

        private static void RestoreHands(Player player, AnimationRun run, bool equip)
        {
            if (!Current(player, run)) return;
            var session = LoadAmmoAnimState.TryGet(player);
            ClearMagVisual(session);
            if (!Current(player, run)) return;
            session.Run = null;

            // Never remove a replacement, even another LoadAmmoBundleController.
            // If the factory failed after removing the weapon, there is no owner yet.
            if (!run.Dropped && ReferenceEquals(run.Controller, null)) return;
            if (player.HandsController != null)
            {
                if (!OwnsHands(player, run)) return;
                try { player.DestroyController(); }
                catch (Exception ex)
                {
                    Plugin.LogSource?.LogError($"[LoadAmmoAnim] DestroyController failed: {ex}");
                }
            }

            if (!equip || player == null || player.HandsController != null
                || session.Run != null || LoadAmmoAnimState.TryGet(player) != session) return;
            try { player.TrySetLastEquippedWeapon(true, null); }
            catch (Exception ex)
            {
                Plugin.LogSource?.LogError($"[LoadAmmoAnim] Restoring weapon failed: {ex}");
            }
        }

        // Observed players have no local load task. The stop packet ends their
        // synthetic load, and their playback never broadcasts events back.
        internal static void StartBundleAnim(Player player, string magTemplateId, float loadOneAmmoSpeed, bool unloading = false)
        {
            if (unloading && !ExtendedClips.CanUnload) return;
            if (player == null || !MagAnimLookup.TryResolveRemote(magTemplateId, out var donor)) return;
            var session = LoadAmmoAnimState.Get(player);
            if (session.IsOurAnimation) return;

            session.LoadOneAmmoSpeed = loadOneAmmoSpeed > 0f ? loadOneAmmoSpeed : 1f;
            session.CurrentMagTemplateId = magTemplateId;
            session.AnimationTemplateId = donor;
            session.Unloading = unloading;
            session.CurrentMag = null;
            session.Rounds = null;
            session.Loads = new LoadBatch();
            session.Loads.Begin();
            QueueStart(player, session, observed: true);
        }

        internal static void StopBundleAnim(Player player, bool playPutAway)
        {
            var run = LoadAmmoAnimState.TryGet(player)?.Run;
            if (run != null && run.Observed && !run.Ending) EndRun(player, run, playPutAway);
        }

        internal static void SwapMagMesh(Player player, string newMagTemplateId, float loadOneAmmoSpeed = 0f, bool unloading = false)
        {
            var session = LoadAmmoAnimState.TryGet(player);
            var run = session?.Run;
            if (run == null || !run.Observed || run.Ending) return;
            if (!MagAnimLookup.TryResolveRemote(newMagTemplateId, out var donor) || (unloading && !ExtendedClips.CanUnload))
            {
                StopBundleAnim(player, true);
                return;
            }
            session.CurrentMagTemplateId = newMagTemplateId;
            session.AnimationTemplateId = donor;
            session.Unloading = unloading;
            if (loadOneAmmoSpeed > 0f) session.LoadOneAmmoSpeed = loadOneAmmoSpeed;
            if (run.Controller != null && CanPlay(player, run))
                RunCoroutine(player, run, SwapMagMeshCoroutine(player, run, ++run.SwapRevision),
                    canFinishInline: true);
        }

        private static IEnumerator SwapMagMeshCoroutine(Player player, AnimationRun run, int revision)
        {
            var controller = run.Controller;
            var session = LoadAmmoAnimState.TryGet(player);
            // a swap starts and ends on the pose of its own loop, so going from one to the other takes both halves
            bool swap = controller.CanSwap && controller.Unloading == session.Unloading;
            float half = SwapSpeed(session) * 2f;
            if (swap) controller.PlaySwap(SwapSpeed(session));
            else controller.PlayPutAway(half);
            float deadline = Time.unscaledTime + PutAwayMaxWaitSeconds;
            while (Time.unscaledTime < deadline && CanPlay(player, run) && revision == run.SwapRevision
                   && !(swap ? controller.IsSwapOutOfView() : controller.IsPutAwayNearlyDone()))
                yield return null;

            if (!CanPlay(player, run) || revision != run.SwapRevision) yield break;
            ClearMagVisual(session);
            ApplyMeshSelection(player);
            if (!run.Observed) LoadAmmoAnimEvents.RaiseMagSwapped(player, session.CurrentMagTemplateId);
            // the style can change between two magazines
            if (swap && controller.InSwapStates) controller.SetSpeeds(RoundSpeed(session), SwapSpeed(session));
            else
            {
                controller.SetSpeeds(RoundSpeed(session), half);
                controller.PlayDraw(half);
            }
        }

        private static IEnumerator AnimLoop(Player player, AnimationRun run)
        {
            var session = LoadAmmoAnimState.Get(player);
            var controller = run.Controller;
            bool claInstalled = ContinuousLoadAmmoCompat.IsInstalled;
            float idleSince = -1f;
            Magazine sessionMag = session.CurrentMag;

            while (true)
            {
                yield return null;
                if (!CanPlay(player, run)) yield break;
                controller.KeepInFamily();
                controller.Pace();

                bool unloading = controller.Unloading;
                bool next = IsNextMag(session, sessionMag, unloading);
                if (unloading && !next && controller.InLoop) session.ReleaseHands();

                bool filled = !unloading && sessionMag != null && sessionMag.Count >= sessionMag.MaxCount;
                if (session.IsLoading)
                {
                    idleSince = -1f;
                    if (!filled && !next) continue;
                }
                else if (claInstalled && !unloading)
                {
                    if (idleSince < 0f) idleSince = Time.realtimeSinceStartup;
                    if (Time.realtimeSinceStartup - idleSince < ClaStopTimeoutSeconds) continue;
                }

                var finish = unloading
                    ? FinishUnload(session, controller)
                    : FinishRound(session, controller, filled || next);
                while (CanPlay(player, run) && finish.MoveNext())
                {
                    yield return null;
                    if (CanPlay(player, run)) controller.Pace();
                }
                if (!CanPlay(player, run)) yield break;

                if (session.IsLoading && IsNextMag(session, sessionMag, unloading))
                {
                    // Keep the controller across a chained load. Swap while off-screen.
                    var swap = SwapMagMeshCoroutine(player, run, ++run.SwapRevision);
                    while (swap.MoveNext()) yield return null;
                    if (!CanPlay(player, run)) yield break;
                    sessionMag = session.CurrentMag;
                    continue;
                }

                // stopped and started again on the same magazine
                if (session.IsLoading && !filled)
                {
                    if (session.Live) session.Live.Closing = false;
                    continue;
                }
                session.Loads = new LoadBatch();
                EndRun(player, run, true);
                yield break;
            }
        }

        // the game has moved on from what the hands are holding. a remote player is told with a packet instead
        private static bool IsNextMag(PlayerSession session, Magazine shown, bool unloading) =>
            session.CurrentMag != null && (session.CurrentMag != shown || session.Unloading != unloading);
    }

    // catches LoadMagazineProcess.Start, so we can grab the mag's per-bullet speed and
    // template id before the loading session actually starts.
    public class LoadAmmoAnimDetectPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod() =>
            AccessTools.Method(typeof(Player.PlayerInventoryController.LoadMagazineProcess),
                nameof(Player.PlayerInventoryController.LoadMagazineProcess.Start));

        [PatchPrefix]
        private static void Prefix(Player.PlayerInventoryController.LoadMagazineProcess __instance, out Player __state) =>
            __state = LoadAmmoAnimState.BeginLoad(
                __instance._inventoryController, __instance._magazine,
                __instance._sourceAmmo, __instance._loadOneAmmoSpeed);

        // Start returns a Task that resolves when the session ends. hook the
        // continuation so the captured batch decrements no matter how it ends.
        [PatchPostfix]
        private static void Postfix(Player __state, Task<IResult> __result) =>
            LoadAmmoAnimState.TrackLoadEnd(__state, __result);
    }

    // method_5 on LoadMagazineProcess is the per-bullet wait. on the first bullet of a
    // session we extend it by the draw clip duration so the bundle's draw anim has time
    // to finish before a round actually loads. every bullet after gets the normal wait.
    public class LoadMagazineDrawDelayPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod() =>
            AccessTools.Method(typeof(Player.PlayerInventoryController.LoadMagazineProcess), "method_5");

        [PatchPrefix]
        public static bool Prefix(Player.PlayerInventoryController.LoadMagazineProcess __instance, ref Task __result)
        {
            var player = Singleton<GameWorld>.Instance?.MainPlayer;
            if (player == null || player.InventoryController != __instance._inventoryController) return true;
            var session = LoadAmmoAnimState.TryGet(player);
            if (session == null || !session.IsLoading || session.Unloading
                || session.CurrentMag != __instance._magazine) return true;

            // elite mag drills shrinks _cooldown after every round, and this call's wait
            // is built from the current value — keep the anim in step with it.
            float cooldown = __instance._cooldown;
            if (cooldown > 0f)
            {
                session.LoadOneAmmoSpeed = cooldown;
                var controller = session.ActiveController;
                if (session.IsOurAnimation && controller && ReferenceEquals(player.HandsController, controller)
                    && !controller.Unloading)
                    controller.SetRoundSpeed(1f / cooldown);
            }

            if (!session.DrawPhasePending) return true;
            session.DrawPhasePending = false;

            // animator runs at 1 / LoadOneAmmoSpeed, so the actual draw-clip duration
            // is DrawClipSeconds * LoadOneAmmoSpeed. without this, fast loads finish
            // the draw and idle, slow loads cut it short.
            int normalMs = Mathf.CeilToInt(session.LoadOneAmmoSpeed * 1000f);
            int drawMs   = Mathf.RoundToInt(
                LoadAmmoAnimDriver.DrawClipSeconds * session.LoadOneAmmoSpeed * 1000f);

            __result = Task.Delay(drawMs + normalMs);
            return false;
        }
    }

    // the unloading counterparts. the process takes its rounds out one per wait, off the top.
    public class UnloadAmmoAnimDetectPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod() =>
            AccessTools.Method(typeof(Player.PlayerInventoryController.UnloadMagazineProcess),
                nameof(Player.PlayerInventoryController.UnloadMagazineProcess.Start));

        [PatchPrefix]
        private static void Prefix(Player.PlayerInventoryController.UnloadMagazineProcess __instance, out Player __state) =>
            __state = LoadAmmoAnimState.BeginUnload(
                __instance._inventoryController, __instance._magazine, __instance._loadOneAmmoSpeed);

        [PatchPostfix]
        private static void Postfix(Player __state, Task<IResult> __result) =>
            LoadAmmoAnimState.TrackLoadEnd(__state, __result);
    }

    // method_4 is the wait before each round. the first one ends when the hands get to the round, so the round
    // and its sound leave with them. the waits after it are the games own, and the loop is kept in step.
    public class UnloadMagazineDelayPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod() =>
            AccessTools.Method(typeof(Player.PlayerInventoryController.UnloadMagazineProcess), "method_4");

        [PatchPrefix]
        public static bool Prefix(Player.PlayerInventoryController.UnloadMagazineProcess __instance, ref Task __result)
        {
            var player = Singleton<GameWorld>.Instance?.MainPlayer;
            if (player == null || player.InventoryController != __instance._inventoryController) return true;
            var session = LoadAmmoAnimState.TryGet(player);
            if (session == null || !session.IsLoading || !session.Unloading || !session.IsOurAnimation
                || session.CurrentMag != __instance._magazine) return true;

            float cooldown = __instance._cooldown;
            if (cooldown > 0f)
            {
                session.LoadOneAmmoSpeed = cooldown;
                var controller = session.ActiveController;
                if (controller && controller.Unloading && ReferenceEquals(player.HandsController, controller))
                    controller.KeepStep(1f / cooldown);
            }

            if (!session.FirstRoundPending) return true;
            session.FirstRoundPending = false;
            __result = session.WaitForHands();
            return false;
        }
    }

    // EFT has finished preparing the item factory and notifying application-loaded listeners.
    internal sealed class MagazineCacheWarmPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod() =>
            typeof(TarkovApplication).GetMethod(nameof(TarkovApplication.OnApplicationLoaded));

        [PatchPostfix]
        public static void Postfix() => MagAnimLookup.EnsureMatcher();
    }

    // preload the bundle as soon as the raid starts so the first reload in-raid
    // doesnt hitch waiting for it to load.
    public class RaidStartBundleWarmPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod() =>
            typeof(GameWorld).GetMethod("OnGameStarted");

        [PatchPostfix]
        public static void Postfix()
        {
            LoadAmmoAnimState.RemoveDestroyed();
            var player = Singleton<GameWorld>.Instance?.MainPlayer;
            if (player != null)
                player.StartCoroutine(LoadAmmoAnimDriver.WarmBundleAsync());
        }
    }

    // every PWA method that runs from LateUpdate eventually derefs WeaponRootAnim
    // with no null check (ApplyPosition, ApplyComplexRotation, AvoidObstacles,
    // LerpCamera, FOV coroutines). guarding ProcessEffectors at the top of the
    // call chain catches almost all of them. costs one frame of skipped weapon-
    // position processing during a controller swap.
    public class ProcessEffectorsNullGuardPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod() =>
            AccessTools.Method(typeof(EFT.Animations.ProceduralWeaponAnimation), "ProcessEffectors");

        [PatchPrefix]
        public static bool Prefix(EFT.Animations.ProceduralWeaponAnimation __instance)
        {
            if (__instance?.HandsContainer?.WeaponRootAnim == null) return false;
            return true;
        }
    }

    // Player.VisualPass directly reads WeaponRootAnim.localPosition / localRotation
    // (Player.cs lines 1447-1448) AFTER calling ProcessEffectors. patching VisualPass
    // bails before either dereference.
    public class VisualPassNullGuardPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod() =>
            AccessTools.Method(typeof(Player), "VisualPass");

        [PatchPrefix]
        public static bool Prefix(Player __instance)
        {
            if (__instance?.ProceduralWeaponAnimation?.HandsContainer?.WeaponRootAnim == null)
                return false;
            return true;
        }
    }
}
