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

    // per-player session bag. one of these per Player that has ever started a load.
    // keeps everything that used to be on the static LoadAmmoAnimState class so
    // multi-player setups (Fika) can run independent sessions side by side.
    internal sealed class PlayerSession
    {
        // tracks how many LoadMagazineProcess sessions are alive for this player. the
        // visible anim only starts on the 0 to 1 edge.
        public int LoadingCount;

        public bool IsOurAnimation;
        public LoadAmmoBundleController ActiveController;
        public Coroutine LoopCoroutine;

        // seconds per round at the player's current mag drills level. reset from
        // _loadOneAmmoSpeed each session, then follows _cooldown per round for the elite ramp.
        public float LoadOneAmmoSpeed = 1f;

        // armed at the start of each session, consumed by LoadMagazineDrawDelayPatch on
        // the first bullet only. that way we only stretch the initial delay, not every one.
        public bool DrawPhasePending;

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

        // the stack of ammo being loaded from, for the round shown in the hand.
        public Ammo CurrentAmmo;

        // set when the real magazine model is in use instead of a baked mesh.
        public LiveMagVisual Live;

        public bool IsLoading => LoadingCount > 0;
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
            if (s.LoadingCount++ == 0 && !s.IsOurAnimation)
            {
                s.DrawPhasePending = true;
                player.StartCoroutine(LoadAmmoAnimDriver.StartNextFrame(player));
                // notify Fika compat layer so it can broadcast.
                LoadAmmoAnimEvents.RaiseStarted(player, s.CurrentMagTemplateId, s.LoadOneAmmoSpeed);
            }
        }

        public static void RemoveDestroyed()
        {
            foreach (var player in new List<Player>(_sessions.Keys))
                if (player == null) _sessions.Remove(player);
        }

        // Pass the owner of an animated load through Harmony's per-call state.
        // A skipped load must never decrement another load's count on completion.
        public static Player BeginLoad(
            InventoryController owner, Magazine mag, Ammo sourceAmmo, float secondsPerRound)
        {
            var player = LocalOwner(owner);
            if (player == null || !MagAnimLookup.TryResolve(mag?.Template as MagazineTemplate, out var donor)) return null;
            var session = Get(player);

            if (secondsPerRound > 0f) session.LoadOneAmmoSpeed = secondsPerRound;
            session.CurrentMagTemplateId = mag.TemplateId;
            session.AnimationTemplateId = donor;
            session.CurrentMag = mag;
            session.CurrentAmmo = sourceAmmo;

            OnLoadingStarted(player);
            return player;
        }

        public static void TrackLoadEnd(Player player, Task<IResult> process)
        {
            if (player == null) return;
            if (process == null) OnLoadingEnded(player);
            else process.ContinueWith(_ => OnLoadingEnded(player));
        }

        private static Player LocalOwner(InventoryController owner)
        {
            var player = Singleton<GameWorld>.Instance?.MainPlayer;
            return player != null && player.InventoryController == owner ? player : null;
        }

        public static void OnLoadingEnded(Player player)
        {
            var s = TryGet(player);
            if (s == null) return;
            if (--s.LoadingCount < 0) s.LoadingCount = 0;
        }

        // hard reset for LoadingCount, used when the stall logic decides things have gone off the rails.
        internal static void ForceResetLoading(Player player)
        {
            var s = TryGet(player);
            if (s != null) s.LoadingCount = 0;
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

        // ceiling on the put-away wait. clip is roughly 1s.
        private const float PutAwayMaxWaitSeconds = 1.5f;

        // CLA can dip LoadingCount to 0 for a tick between bullets, so we wait this
        // long before deciding the session is actually over.
        private const float ClaStopTimeoutSeconds = 0.3f;

        // process-wide flag, the asset cache is shared across players.
        private static bool _bundleWarmed;

        public static IEnumerator StartNextFrame(Player player)
        {
            // wait one frame so LoadMagazineProcess.Start can finish its synchronous setup.
            // proceeding inline races the inventory state.
            yield return null;
            if (player == null) yield break;

            var session = LoadAmmoAnimState.TryGet(player);
            if (session == null || !session.IsLoading) yield break;

            var bundleItem = CreateBundleItem();
            if (bundleItem == null)
            {
                Plugin.LogSource?.LogWarning("[LoadAmmoAnim] could not obtain bundle item, skipping animation.");
                yield break;
            }

            // raid-start warm-up hasnt finished yet, so retain the bundle inline here.
            // the first reload of the raid sometimes lands on this path. every reload
            // after is a no-op since _bundleWarmed sticks around.
            if (!_bundleWarmed)
            {
                var usePrefab = bundleItem.UsePrefab;
                if (usePrefab != null)
                {
                    var poolManager = Singleton<ObjectsFactory>.Instance;
                    if (poolManager?.EasyAssets != null)
                    {
                        var retainTask = poolManager.EasyAssets.RetainSeparateTask(new[] { usePrefab.path });
                        while (!retainTask.IsCompleted) yield return null;

                        if (!retainTask.IsFaulted && retainTask.Result?.LoadingJob != null)
                        {
                            var loadTask = retainTask.Result.LoadingJob;
                            while (!loadTask.IsCompleted) yield return null;
                        }
                        _bundleWarmed = true;
                    }
                }
            }

            TryStart(player, bundleItem);
        }

        private static void TryStart(Player player, LoadAmmoBundleItem bundleItem)
        {
            var session = LoadAmmoAnimState.Get(player);
            session.IsOurAnimation = true;

            try { player.StopBlindFire(); } catch { }
            try { player.RemoveLeftHandItem(); } catch { }

            // hand-stitched controller swap. Player.Proceed<T> uses ObjectsFactory.CreateItem
            // as its factory, which reads the item's Prefab field. our bundle is on UsePrefab,
            // so Proceed loads PortableRangeFinder's default mesh and Setup NREs trying
            // to find the WeaponPrefab component.
            //
            // Drop fires the current weapon's put-away. when it finishes, our callback
            // does destroy + create + spawn back-to-back so PWA never sees stale transforms.
            player.DropCurrentController(
                () => CreateAndSpawnBundleController(player, bundleItem),
                fastDrop: false,
                nextControllerItem: bundleItem);
        }

        // post-drop callback. CreateItemUsablePrefab is the factory delegate that reads
        // UsePrefab where our bundle path lives.
        private static void CreateAndSpawnBundleController(Player player, LoadAmmoBundleItem bundleItem)
        {
            var session = LoadAmmoAnimState.Get(player);
            try
            {
                if (player.HandsController != null)
                {
                    try { player.DestroyController(); }
                    catch (Exception ex)
                    {
                        Plugin.LogSource?.LogError(
                            $"[LoadAmmoAnim] DestroyController in spawn callback: {ex.Message}");
                    }
                }

                var controller = Player.ItemHandsController.smethod_1<LoadAmmoBundleController>(
                    player,
                    bundleItem,
                    new Player.ItemHandsController.Delegate8(
                        Singleton<ObjectsFactory>.Instance.CreateItemUsablePrefab));

                if (controller == null)
                {
                    Plugin.LogSource?.LogError("[LoadAmmoAnim] smethod_1 returned null controller.");
                    session.IsOurAnimation = false;
                    return;
                }

                Player.UsableItemController.Setup<LoadAmmoBundleController>(controller, player);

                // SpawnController calls controller.Spawn(1f, ...) which forces animator
                // speed to 1f and registers the equip-event callback. by the time that
                // callback resolves the draw clip is already done, so we set animSpeed
                // synchronously after SpawnController returns. that way it applies to
                // the entire draw, not just the post-draw loop.
                player.SpawnController(controller, () => { });

                session.ActiveController = controller;

                // tie playback to the player's current mag-drills speed.
                var firearmsAnim = controller.FirearmsAnimator;
                if (firearmsAnim != null && session.LoadOneAmmoSpeed > 0f)
                    firearmsAnim.SetAnimationSpeed(1f / session.LoadOneAmmoSpeed);

                ApplyMeshSelection(player);
                session.LoopCoroutine = player.StartCoroutine(AnimLoop(player, controller));
            }
            catch (Exception ex)
            {
                Plugin.LogSource?.LogError(
                    $"[LoadAmmoAnim] CreateAndSpawnBundleController threw: {ex.GetType().Name}: {ex.Message}");
                session.IsOurAnimation = false;
            }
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
                session.ActiveController.SelectMagazine(session.AnimationTemplateId);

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
                    prefabRoot, player, session.CurrentMag, session.CurrentAmmo,
                    session.ActiveController.BundleAnimator, session.ActiveController.Family);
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
            if (session.Live)
            {
                session.Live.Detach();
                session.Live = null;
            }
            if (session.ActiveRenderer != null)
            {
                session.ActiveRenderer.enabled = false;
                session.ActiveRenderer = null;
            }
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

        // immediate teardown. used when bailing without animating.
        public static void StopAnimationInstantly(Player player)
        {
            var session = LoadAmmoAnimState.TryGet(player);
            ClearMagVisual(session);
            if (player?.HandsController is LoadAmmoBundleController)
            {
                try { player.DestroyController(); }
                catch (Exception ex)
                {
                    Plugin.LogSource?.LogError(
                        $"[LoadAmmoAnim] DestroyController failed: {ex.GetType().Name}: {ex.Message}");
                }
            }
        }

        // terminal teardown. play put-away with the mesh visible, then once the mag
        // is off-screen disable it, destroy the controller, equip the last weapon.
        // DestroyController + TrySetLastEquippedWeapon back-to-back hits Process.Execute's
        // null-hands fast-path so the swap is synchronous and PWA rebinds cleanly.
        internal static IEnumerator PlayPutawayThenRestore(
            Player player,
            LoadAmmoBundleController controller)
        {
            controller?.PlayPutAway();

            float deadline = Time.unscaledTime + PutAwayMaxWaitSeconds;
            while (Time.unscaledTime < deadline)
            {
                if (controller == null) break;
                if (controller.IsPutAwayNearlyDone()) break;
                yield return null;
            }

            var session = LoadAmmoAnimState.TryGet(player);
            ClearMagVisual(session);

            if (player == null) yield break;

            if (player.HandsController is LoadAmmoBundleController)
            {
                try { player.DestroyController(); }
                catch (Exception ex)
                {
                    Plugin.LogSource?.LogError(
                        $"[LoadAmmoAnim] DestroyController failed: {ex.GetType().Name}: {ex.Message}");
                }
            }

            if (!(player.HandsController is Player.FirearmController))
                player.TrySetLastEquippedWeapon(true, null);
        }

        // entry point for the Fika compat layer to start the anim on a remote
        // (observed) player when a Start packet arrives. doesnt fire AnimStarted —
        // only the local LoadMagazineProcess path does, to avoid re-broadcast loops.
        //
        // sets LoadingCount = 1 manually so AnimLoop's IsLoading check passes
        // until StopBundleAnim flips it back. observed players have no
        // LoadMagazineProcess to drive the count naturally.
        internal static void StartBundleAnim(Player player, string magTemplateId, float loadOneAmmoSpeed)
        {
            if (player == null || !MagAnimLookup.TryResolveRemote(magTemplateId, out var donor)) return;
            var session = LoadAmmoAnimState.Get(player);
            // already running for this player (eg. duplicate packet) — ignore.
            if (session.IsOurAnimation) return;

            session.LoadOneAmmoSpeed = loadOneAmmoSpeed > 0f ? loadOneAmmoSpeed : 1f;
            session.CurrentMagTemplateId = magTemplateId;
            session.AnimationTemplateId = donor;
            session.CurrentMag = null;          // observed: we dont have the source's mag item
            session.LoadingCount = 1;           // synthetic, kept up by Stop packet
            session.DrawPhasePending = false;   // LoadMagazineDrawDelayPatch is local-only

            player.StartCoroutine(StartNextFrame(player));
        }

        // entry point for the Fika compat layer to end an observed player's anim
        // when a Stop packet arrives. playPutAway=true gives the put-away clip,
        // false destroys instantly. doesnt fire AnimStopped to avoid re-broadcast.
        internal static void StopBundleAnim(Player player, bool playPutAway)
        {
            var session = LoadAmmoAnimState.TryGet(player);
            if (session == null || (!session.IsLoading && !session.IsOurAnimation)) return;

            var controller = session.ActiveController;
            session.LoadingCount = 0;
            session.IsOurAnimation = false;

            if (playPutAway && controller != null && player != null)
                player.StartCoroutine(PlayPutawayThenRestore(player, controller));
            else
                StopAnimationInstantly(player);
        }

        // entry point for the Fika compat layer to swap the visible mag mesh on
        // an observed player when a SwapMesh packet arrives. mirrors the inline
        // chained-mag block inside AnimLoop. doesnt fire MagSwapped.
        internal static void SwapMagMesh(Player player, string newMagTemplateId)
        {
            var session = LoadAmmoAnimState.TryGet(player);
            if (session == null || !session.IsOurAnimation) return;
            if (!MagAnimLookup.TryResolveRemote(newMagTemplateId, out var donor))
            {
                // Older clients may chain a belt onto a visible magazine.
                StopBundleAnim(player, true);
                return;
            }
            session.CurrentMagTemplateId = newMagTemplateId;
            session.AnimationTemplateId = donor;
            var controller = session.ActiveController;
            if (controller != null && player != null)
                player.StartCoroutine(SwapMagMeshCoroutine(player, controller));
        }

        private static IEnumerator SwapMagMeshCoroutine(Player player, LoadAmmoBundleController controller)
        {
            controller.PlayPutAway();

            float deadline = Time.unscaledTime + PutAwayMaxWaitSeconds;
            while (Time.unscaledTime < deadline)
            {
                if (controller == null) break;
                if (controller.IsPutAwayNearlyDone()) break;
                yield return null;
            }

            var session = LoadAmmoAnimState.TryGet(player);
            ClearMagVisual(session);
            ApplyMeshSelection(player);

            controller.PlayDraw();
        }

        private static IEnumerator AnimLoop(Player player, LoadAmmoBundleController controller)
        {
            var session = LoadAmmoAnimState.Get(player);
            bool claInstalled = ContinuousLoadAmmoCompat.IsInstalled;
            float idleSince = -1f;

            // snapshot the mag this session was started for. once the next mag's
            // LoadMagazineProcess.Start fires, CurrentMag gets overwritten, so we cant
            // trust it inside the loop body.
            Magazine sessionMag = session.CurrentMag;

            while (session.IsOurAnimation)
            {
                yield return null;

                if (!session.IsOurAnimation || controller == null)
                    break;

                controller.KeepInFamily();

                if (!session.IsLoading)
                {
                    bool filled = sessionMag != null && sessionMag.Count >= sessionMag.MaxCount;

                    if (!claInstalled)
                    {
                        var finish = FinishRound(session, controller, filled);
                        while (finish.MoveNext()) yield return null;
                        if (session.IsLoading) continue;

                        // always run put-away + destroy + re-equip, regardless of
                        // inventory state. instant-teardown leaves PWA stale.
                        session.IsOurAnimation = false;
                        LoadAmmoAnimEvents.RaiseStopped(player, true);
                        if (player != null)
                            player.StartCoroutine(PlayPutawayThenRestore(player, controller));
                        break;
                    }

                    if (idleSince < 0f) idleSince = Time.realtimeSinceStartup;
                    if (Time.realtimeSinceStartup - idleSince >= ClaStopTimeoutSeconds)
                    {
                        var finish = FinishRound(session, controller, filled);
                        while (finish.MoveNext()) yield return null;
                        if (session.IsLoading) continue;

                        session.IsOurAnimation = false;
                        LoadAmmoAnimEvents.RaiseStopped(player, true);
                        if (player != null)
                            player.StartCoroutine(PlayPutawayThenRestore(player, controller));
                        break;
                    }

                    continue;
                }

                idleSince = -1f;

                if (sessionMag != null && sessionMag.Count >= sessionMag.MaxCount)
                {
                    var finishFull = FinishRound(session, controller, true);
                    while (finishFull.MoveNext()) yield return null;

                    bool nextMagAlreadyLoading = session.CurrentMag != null
                                                 && session.CurrentMag != sessionMag;

                    // chained mag. play put-away, swap mesh while off-screen, play
                    // draw, all on the same controller. keeps the controller alive
                    // across the swap so the next mag flows in seamlessly.
                    if (nextMagAlreadyLoading)
                    {
                        controller.PlayPutAway();

                        float deadline = Time.unscaledTime + PutAwayMaxWaitSeconds;
                        while (Time.unscaledTime < deadline)
                        {
                            if (controller == null) break;
                            if (controller.IsPutAwayNearlyDone()) break;
                            yield return null;
                        }

                        ClearMagVisual(session);
                        ApplyMeshSelection(player);
                        sessionMag = session.CurrentMag;
                        LoadAmmoAnimEvents.RaiseMagSwapped(player, session.CurrentMagTemplateId);

                        controller.PlayDraw();
                        continue;
                    }

                    // terminal. put-away + destroy + re-equip.
                    session.IsOurAnimation = false;
                    LoadAmmoAnimState.ForceResetLoading(player);
                    LoadAmmoAnimEvents.RaiseStopped(player, true);
                    if (player != null)
                        player.StartCoroutine(PlayPutawayThenRestore(player, controller));

                    break;
                }
            }

            session.LoopCoroutine = null;
            session.ActiveController = null;
        }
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
        // continuation so LoadingCount decrements no matter how it ends.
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
            if (session == null || !session.IsLoading || session.CurrentMag != __instance._magazine) return true;

            // elite mag drills shrinks _cooldown after every round, and this call's wait
            // is built from the current value — keep the anim in step with it.
            float cooldown = __instance._cooldown;
            if (cooldown > 0f)
            {
                session.LoadOneAmmoSpeed = cooldown;
                var controller = session.ActiveController;
                if (controller && controller.FirearmsAnimator != null)
                    controller.FirearmsAnimator.SetAnimationSpeed(1f / cooldown);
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
