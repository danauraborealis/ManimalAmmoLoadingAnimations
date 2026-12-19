using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Manimal.LoadAmmoAnim
{
    // Each replacement uses states with matching start, loop and end durations.
    // Keep the original controller and all of its transitions on the pooled prefab.
    internal sealed partial class ExtendedClips : MonoBehaviour
    {
        private const string Resource = "Manimal.LoadAmmoAnim.ExtendedClips";
        private static readonly string[] Prefixes = { "abi_fill_start_", "abi_fill_loop_", "abi_fill_end_" };
        private static Dictionary<string, AnimationClip> _clips;
        private static bool _failed;

        private Animator _animator;
        private RuntimeAnimatorController _original;
        private AnimatorOverrideController _override;
        private MagAnimFamily _active;

        internal static bool HasTemplate(string id) => ByTemplate.ContainsKey(id);

        internal static void Warm()
        {
            if (_failed || _clips != null) return;
            AssetBundle bundle = null;
            try
            {
                using var stream = typeof(ExtendedClips).Assembly.GetManifestResourceStream(Resource);
                if (stream == null) throw new InvalidDataException("Missing clip resource");
                using var reader = new BinaryReader(stream);
                bundle = AssetBundle.LoadFromMemory(reader.ReadBytes(checked((int)stream.Length)));
                if (!bundle) throw new InvalidDataException("Unity rejected the clip bundle");
                var clips = new Dictionary<string, AnimationClip>();
                foreach (var clip in bundle.LoadAllAssets<AnimationClip>())
                    clips.Add(clip.name, clip);
                foreach (var family in ByTemplate.Values)
                    foreach (var prefix in Prefixes)
                        if (!clips.ContainsKey(prefix + family.Key))
                            throw new InvalidDataException("Missing " + prefix + family.Key);
                _clips = clips;
                Plugin.LogSource?.LogInfo($"[LoadAmmoAnim] Loaded {clips.Count} extended clips for {ByTemplate.Count} magazine templates.");
            }
            catch (Exception ex)
            {
                _failed = true;
                Plugin.LogSource?.LogWarning($"[LoadAmmoAnim] Using original animations. {ex.Message}");
            }
            finally
            {
                if (bundle) bundle.Unload(_clips == null);
            }
        }

        internal static MagAnimFamily Select(Animator animator, string id)
        {
            if (!animator) return null;
            var binding = animator.GetComponent<ExtendedClips>();
            try
            {
                // The real-model toggle controls the mesh, never the selected hand motion.
                if (id != null && ByTemplate.TryGetValue(id, out var family))
                {
                    if (binding && binding._active == family && binding._override &&
                        animator.runtimeAnimatorController == binding._override) return family;

                    // Unity can release unused native objects during a scene change.
                    if (_clips != null)
                        foreach (var prefix in Prefixes)
                            if (!_clips[prefix + family.Key]) { _clips = null; break; }
                    Warm();
                    if (_clips != null)
                    {
                        if (!binding) binding = animator.gameObject.AddComponent<ExtendedClips>();
                        binding.Bind(animator, family);
                        return family;
                    }
                }
            }
            catch (Exception ex)
            {
                Plugin.LogSource?.LogWarning($"[LoadAmmoAnim] Using original animation for {id}. {ex.Message}");
            }
            if (binding) binding.Restore();
            return null;
        }

        private void Bind(Animator animator, MagAnimFamily family)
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

            var donor = family.StateSuffix.TrimStart();
            foreach (var prefix in Prefixes)
            {
                var name = prefix + donor;
                var index = pairs.FindIndex(p => p.Key && p.Key.name == name);
                if (index < 0) throw new InvalidDataException("Missing controller clip " + name);
                var clip = _clips[prefix + family.Key];
                var source = pairs[index].Key;
                if (!clip || Mathf.Abs(clip.length - source.length) > 0.001f)
                    throw new InvalidDataException("Clip duration mismatch for " + name);
                pairs[index] = new KeyValuePair<AnimationClip, AnimationClip>(source, clip);
            }
            _override.ApplyOverrides(pairs);
            animator.runtimeAnimatorController = _override;
            _active = family;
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
            _original = null;
            _animator = null;
        }
    }
}
