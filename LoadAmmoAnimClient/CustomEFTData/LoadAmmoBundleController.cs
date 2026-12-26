using System;
using EFT;
using UnityEngine;

namespace Manimal.LoadAmmoAnim.CustomEFTData
{
    // hands controller for the mag-loading bundle. binds the animator inside
    // InitializeController when the engine attaches us to the spawned WeaponPrefab.
    public class LoadAmmoBundleController : Player.UsableItemController
    {
        // layer 1 is the firearms-anim convention used everywhere FirearmsAnimator's
        // Play call sites live. our bundle borrows the IFAK animator graph.
        internal const int HandsLayer = 1;

        // state names in the bundle's animator graph.
        private const string PutAwayStateName = "USE TO OUT S";
        private const string DrawStateName    = "OUT TO USE S";
        private const string LoopStateNameA   = "USE S 0";
        private const string LoopStateNameB   = "USE S 1";

        // the hands and the magazine are out of view here in every bsg swap
        private const float SwapExchangeTime = 0.53f;

        public Animator BundleAnimator { get; private set; }

        // which family's copy of the states to play. set before the draw, and again when a chained
        // magazine belongs to another family.
        internal MagAnimFamily Family { get; private set; } = MagAnimFamily.Stanag556;

        // what the hands are doing right now, the session may already be on to the next thing
        internal bool Unloading { get; private set; }

        // a swap moves over to its own copy of the states, and the loop after it stays there
        internal bool InSwapStates { get; private set; }

        internal bool CanSwap => ExtendedClips.CanSwap(BundleAnimator);

        // state hashes of the copy in use, looked up every frame
        private string _suffix;
        private int _draw;
        private int _putAway;
        private int _loopA;
        private int _loopB;

        private float _roundSpeed = 1f;
        private float _clipSpeed = 1f;
        private int _markedLoop;
        private float _markedTime;

        internal void SelectMagazine(string templateId, bool unloading)
        {
            float swapTime = -1f;
            if (InSwapStates && BundleAnimator)
            {
                var info = BundleAnimator.GetCurrentAnimatorStateInfo(HandsLayer);
                if (info.shortNameHash == _draw) swapTime = info.normalizedTime;
            }

            Family = ExtendedClips.Select(BundleAnimator, templateId, unloading) ?? MagAnimLookup.GetFamily(templateId);
            Unloading = unloading;
            UseStates(InSwapStates && CanSwap);

            // new clips restart the graph, so a swap is put back where it was
            if (InSwapStates && swapTime >= 0f)
            {
                BundleAnimator.Play(_draw, HandsLayer, swapTime);
                BundleAnimator.SetBool("Active", true);
            }
        }

        private void UseStates(bool swap)
        {
            InSwapStates = swap;
            var suffix = swap ? ExtendedClips.SwapSuffix : Family.StateSuffix;
            if (suffix == _suffix) return;
            _suffix = suffix;
            _draw = Animator.StringToHash(DrawStateName + suffix);
            _putAway = Animator.StringToHash(PutAwayStateName + suffix);
            _loopA = Animator.StringToHash(LoopStateNameA + suffix);
            _loopB = Animator.StringToHash(LoopStateNameB + suffix);
        }

        internal bool IsLoop(AnimatorStateInfo info) =>
            info.shortNameHash == _loopA || info.shortNameHash == _loopB;

        public bool InLoop =>
            BundleAnimator && IsLoop(BundleAnimator.GetCurrentAnimatorStateInfo(HandsLayer));

        public override void InitializeController(Player player, WeaponPrefab weaponPrefab)
        {
            try
            {
                base.InitializeController(player, weaponPrefab);

                if (weaponPrefab == null) return;
                BundleAnimator = weaponPrefab.GetComponentInChildren<Animator>();
                if (BundleAnimator == null) return;

                var session = Patches.LoadAmmoAnimState.TryGet(player);
                SelectMagazine(session?.AnimationTemplateId, session != null && session.Unloading);

                // pool-reuse reset. between sessions the bundle gameobject is just
                // deactivated, not destroyed, so the animator wakes up in whatever
                // state it was in last session. force-jump to the draw state and
                // SetActive(true) so the engine's use-loop machinery takes over.
                BundleAnimator.Play(_draw, HandsLayer, 0f);
                BundleAnimator.Update(0f);
                BundleAnimator.SetBool("Active", true);
            }
            catch (Exception ex)
            {
                // Signal a failed setup even if binding failed after finding the animator.
                // The driver can then release this controller and restore the weapon.
                BundleAnimator = null;
                Plugin.LogSource?.LogError(
                    $"[LoadAmmoAnim] LoadAmmoBundleController.InitializeController threw: {ex.GetType().Name}: {ex.Message}");
            }
        }

        // the loop lasts as long as a round does, the clips around it have a speed of their own
        public void SetSpeeds(float round, float clip)
        {
            _roundSpeed = round;
            _clipSpeed = clip;
            Pace();
        }

        public void SetRoundSpeed(float round) => _roundSpeed = round;

        // the game takes a round out at the start of a loop. it has just done that, so run the next loop a
        // little long or short to be back in step: its timer always comes in a few frames late
        public void KeepStep(float round)
        {
            float off = 0f;
            if (BundleAnimator)
            {
                var info = BundleAnimator.GetCurrentAnimatorStateInfo(HandsLayer);
                if (IsLoop(info)) off = info.normalizedTime % 1f;
                if (off > 0.5f) off -= 1f;
            }
            _roundSpeed = round * Mathf.Clamp(1f - off, 0.75f, 1.25f);
        }

        // called every frame: the graph goes from the draw or the swap into the loop by itself
        public void Pace() => FirearmsAnimator?.SetAnimationSpeed(InLoop ? _roundSpeed : _clipSpeed);

        private void PlayClip(int state, float speed, bool active)
        {
            _clipSpeed = speed;
            BundleAnimator.SetBool("Active", active);
            BundleAnimator.Play(state, HandsLayer, 0f);
            FirearmsAnimator?.SetAnimationSpeed(speed);
        }

        // play the put-away clip. SetActive(false) handles the engine side; the
        // explicit Play covers the case where the animator graph has no transition
        // out of the put-away state once entered.
        public void PlayPutAway(float speed)
        {
            if (BundleAnimator == null) return;
            try
            {
                PlayClip(_putAway, speed, false);
            }
            catch (Exception ex)
            {
                Plugin.LogSource?.LogError(
                    $"[LoadAmmoAnim] PlayPutAway: {ex.GetType().Name}: {ex.Message}");
            }
        }

        // play the draw clip. used by the chained-mag transition after the mesh
        // has been swapped off-screen.
        public void PlayDraw(float speed)
        {
            if (BundleAnimator == null) return;
            try
            {
                UseStates(false);
                PlayClip(_draw, speed, true);
            }
            catch (Exception ex)
            {
                Plugin.LogSource?.LogError(
                    $"[LoadAmmoAnim] PlayDraw: {ex.GetType().Name}: {ex.Message}");
            }
        }

        // one move that lowers the finished magazine and comes up with the next, then goes on into the loop
        public void PlaySwap(float speed)
        {
            if (BundleAnimator == null) return;
            try
            {
                UseStates(true);
                PlayClip(_draw, speed, true);
            }
            catch (Exception ex)
            {
                Plugin.LogSource?.LogError(
                    $"[LoadAmmoAnim] PlaySwap: {ex.GetType().Name}: {ex.Message}");
            }
        }

        // true once the put-away clip has played past 95% normalized time. AnimLoop
        // polls this so it knows when the mag is off-screen and its safe to swap.
        public bool IsPutAwayNearlyDone() => HasPlayed(_putAway, 0.95f);

        public bool IsSwapOutOfView() => HasPlayed(_draw, SwapExchangeTime);

        private bool HasPlayed(int state, float time)
        {
            if (BundleAnimator == null) return true;
            try
            {
                var info = BundleAnimator.GetCurrentAnimatorStateInfo(HandsLayer);
                return info.shortNameHash == state && info.normalizedTime >= time;
            }
            catch { return true; }
        }

        // for letting the loop in progress play to its end
        public void MarkLoop()
        {
            if (!BundleAnimator) return;
            var info = BundleAnimator.GetCurrentAnimatorStateInfo(HandsLayer);
            _markedLoop = info.shortNameHash;
            _markedTime = info.normalizedTime;
        }

        public bool LoopEnded
        {
            get
            {
                if (!BundleAnimator) return true;
                var info = BundleAnimator.GetCurrentAnimatorStateInfo(HandsLayer);
                return !IsLoop(info) || info.shortNameHash != _markedLoop || info.normalizedTime < _markedTime;
            }
        }

        private static readonly string[] BaseStates =
            { DrawStateName, "BREAK -1 S", LoopStateNameA, LoopStateNameB, PutAwayStateName };

        // the graph's own way in (idle, then Active) leads to the first family's states. if the animator
        // restarts and takes it while another family is loading, step across to that family's copy.
        public void KeepInFamily()
        {
            if (BundleAnimator == null || string.IsNullOrEmpty(_suffix)) return;
            try
            {
                var info = BundleAnimator.GetCurrentAnimatorStateInfo(HandsLayer);
                for (int i = 0; i < BaseStates.Length; i++)
                {
                    if (!info.IsName(BaseStates[i])) continue;
                    BundleAnimator.Play(BaseStates[i] + _suffix, HandsLayer, info.normalizedTime % 1f);
                    return;
                }
            }
            catch (Exception ex)
            {
                Plugin.LogSource?.LogError($"[LoadAmmoAnim] KeepInFamily: {ex.GetType().Name}: {ex.Message}");
            }
        }
    }
}
