using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Manimal.LoadAmmoAnim
{
    public enum AnimationStyle
    {
        ABI,
        BSG,
    }

    // Each replacement uses states with matching start, loop and end durations.
    // Keep the original controller and all of its transitions on the pooled prefab.
    internal sealed partial class ExtendedClips : MonoBehaviour
    {
        // start, loop and end, and the one that trades magazines without putting the hands away
        private sealed class ClipSet
        {
            public string[] Prefixes;
            public string Swap;
        }

        // one embedded clip bundle. each fails on its own, so a bad one only costs its own animations
        private sealed class Pack
        {
            public string Name;
            public string Resource;
            public ClipSet Load;
            public ClipSet Unload;
            public Dictionary<string, MagAnimFamily> Families;
            public Dictionary<string, AnimationClip> Clips;
            public bool Failed;
        }

        // also what the controller calls its own clips
        private static readonly string[] Prefixes = { "abi_fill_start_", "abi_fill_loop_", "abi_fill_end_" };
        // the swap plays in another family's copy of the states, as its draw, so the graph carries on into the loop
        internal const string SwapSuffix = " aug30";

        // built on first use: ByTemplate sits in the other half of this class and may not be filled yet
        private static Pack _abi;
        private static Pack _bsg;
        private static Pack Abi => _abi ??= new Pack
        {
            Name = "extended", Resource = "Manimal.LoadAmmoAnim.ExtendedClips", Families = ByTemplate,
            Load = new ClipSet { Prefixes = Prefixes },
        };
        private static Pack Bsg => _bsg ??= new Pack
        {
            Name = "BSG", Resource = "Manimal.LoadAmmoAnim.BsgClips", Families = BsgClipData.ByTemplate,
            Load = new ClipSet
            {
                Prefixes = new[] { "bsg_fill_start_", "bsg_fill_loop_", "bsg_fill_end_" }, Swap = "bsg_fill_swap_",
            },
            Unload = new ClipSet
            {
                Prefixes = new[] { "bsg_unload_start_", "bsg_unload_loop_", "bsg_unload_end_" }, Swap = "bsg_unload_swap_",
            },
        };

        private Animator _animator;
        private RuntimeAnimatorController _original;
        private AnimatorOverrideController _override;
        private MagAnimFamily _active;
        private ClipSet _set;

        internal static bool HasTemplate(string id) => ByTemplate.ContainsKey(id);

        internal static void Warm()
        {
            Load(Abi);
            Load(Bsg);
        }

        // only bsg made unloading clips
        internal static bool CanUnload
        {
            get
            {
                Load(Bsg);
                return Bsg.Clips != null;
            }
        }

        internal static bool CanSwap(Animator animator)
        {
            var binding = animator ? animator.GetComponent<ExtendedClips>() : null;
            return binding && binding._override && binding._set.Swap != null;
        }

        private static IEnumerable<string> Names(ClipSet set, string key)
        {
            if (set == null) yield break;
            foreach (var prefix in set.Prefixes) yield return prefix + key;
            if (set.Swap != null) yield return set.Swap + key;
        }

        private static void Load(Pack pack)
        {
            if (pack.Failed || pack.Clips != null) return;
            AssetBundle bundle = null;
            try
            {
                using var stream = typeof(ExtendedClips).Assembly.GetManifestResourceStream(pack.Resource);
                if (stream == null) throw new InvalidDataException("Missing clip resource");
                using var reader = new BinaryReader(stream);
                bundle = AssetBundle.LoadFromMemory(reader.ReadBytes(checked((int)stream.Length)));
                if (!bundle) throw new InvalidDataException("Unity rejected the clip bundle");
                var clips = new Dictionary<string, AnimationClip>();
                foreach (var clip in bundle.LoadAllAssets<AnimationClip>())
                    clips.Add(clip.name, clip);
                foreach (var family in pack.Families.Values)
                    foreach (var set in new[] { pack.Load, pack.Unload })
                        foreach (var name in Names(set, family.Key))
                            if (!clips.ContainsKey(name))
                                throw new InvalidDataException("Missing " + name);
                pack.Clips = clips;
                Plugin.LogSource?.LogInfo($"[LoadAmmoAnim] Loaded {clips.Count} {pack.Name} clips for {pack.Families.Count} magazine templates.");
            }
            catch (Exception ex)
            {
                pack.Failed = true;
                Plugin.LogSource?.LogWarning($"[LoadAmmoAnim] No {pack.Name} animations, using the original ones. {ex.Message}");
            }
            finally
            {
                if (bundle) bundle.Unload(pack.Clips == null);
            }
        }

        // null: the controller's own clips play
        internal static MagAnimFamily Select(Animator animator, string id, bool unloading = false)
        {
            if (!animator) return null;
            var binding = animator.GetComponent<ExtendedClips>();
            if (unloading || Plugin.Style?.Value == AnimationStyle.BSG)
            {
                var bsg = BsgClipData.Get(id);
                if (TryUse(animator, ref binding, Bsg, unloading ? Bsg.Unload : Bsg.Load, bsg)) return bsg;
            }
            // The real-model toggle controls the mesh, never the selected hand motion.
            if (id != null && ByTemplate.TryGetValue(id, out var family)
                && TryUse(animator, ref binding, Abi, Abi.Load, family)) return family;
            if (binding) binding.Restore();
            return null;
        }

        private static bool TryUse(Animator animator, ref ExtendedClips binding, Pack pack, ClipSet set, MagAnimFamily family)
        {
            try
            {
                if (binding && binding._active == family && binding._set == set && binding._override &&
                    animator.runtimeAnimatorController == binding._override) return true;

                // Unity can release unused native objects during a scene change.
                if (pack.Clips != null)
                    foreach (var name in Names(set, family.Key))
                        if (!pack.Clips[name]) { pack.Clips = null; break; }
                Load(pack);
                if (pack.Clips == null) return false;
                if (!binding) binding = animator.gameObject.AddComponent<ExtendedClips>();
                binding.Bind(animator, pack, set, family);
                return true;
            }
            catch (Exception ex)
            {
                Plugin.LogSource?.LogWarning($"[LoadAmmoAnim] Using original animation instead of {pack.Name} {family.Key}. {ex.Message}");
                return false;
            }
        }

        private void Bind(Animator animator, Pack pack, ClipSet set, MagAnimFamily family)
        {
            Restore();
            _animator = animator;
            _original = animator.runtimeAnimatorController;
            if (!_original) throw new InvalidOperationException("Animator has no controller");
            var existing = _original as AnimatorOverrideController;
            _override = new AnimatorOverrideController(existing ? existing.runtimeAnimatorController : _original);
            var pairs = new List<KeyValuePair<AnimationClip, AnimationClip>>(_override.overridesCount);
            if (existing) existing.GetOverrides(pairs);
            else _override.GetOverrides(pairs);

            for (int i = 0; i < Prefixes.Length; i++)
            {
                var clip = pack.Clips[set.Prefixes[i] + family.Key];
                Replace(pairs, Prefixes[i] + family.StateSuffix.TrimStart(), clip);
                if (set.Swap != null)
                    Replace(pairs, Prefixes[i] + SwapSuffix.TrimStart(), i == 0 ? pack.Clips[set.Swap + family.Key] : clip);
            }
            _override.ApplyOverrides(pairs);
            animator.runtimeAnimatorController = _override;
            _active = family;
            _set = set;
        }

        private static void Replace(List<KeyValuePair<AnimationClip, AnimationClip>> pairs, string name, AnimationClip clip)
        {
            var index = pairs.FindIndex(p => p.Key && p.Key.name == name);
            if (index < 0) throw new InvalidDataException("Missing controller clip " + name);
            var source = pairs[index].Key;
            if (!clip || Mathf.Abs(clip.length - source.length) > 0.001f)
                throw new InvalidDataException("Clip duration mismatch for " + name);
            pairs[index] = new KeyValuePair<AnimationClip, AnimationClip>(source, clip);
        }

        private void OnDisable() => Restore();

        private void Restore()
        {
            if (_override)
            {
                if (_animator && _animator.runtimeAnimatorController == _override)
                    _animator.runtimeAnimatorController = _original;
                Destroy(_override);
            }
            _override = null;
            _active = null;
            _set = null;
            _original = null;
            _animator = null;
        }
    }
}
