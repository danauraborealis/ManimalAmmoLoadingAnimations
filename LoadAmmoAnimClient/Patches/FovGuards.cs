using EFT;
using EFT.Animations;
using HarmonyLib;
using SPT.Reflection.Patching;
using System.Reflection;
using UnityEngine;

namespace Manimal.LoadAmmoAnim.Patches
{
    // The FOV coroutine can survive the hands-controller swap by one frame. EFT's
    // FirstPersonStrategy assumes that both the controller and its hierarchy are
    // still present, so let the caller settle without starting another coroutine.
    public sealed class FovCoroutineNullGuardPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod() =>
            AccessTools.Method(typeof(ProceduralWeaponAnimation), "StartFovCoroutine");

        [PatchPrefix]
        public static bool Prefix(Player __0) => FovGuard.HasHandsHierarchy(__0);
    }

    // The first-person strategy reads both transforms during the initial apply.
    public sealed class FovApplyNullGuardPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod() =>
            AccessTools.Method(typeof(FirstPersonStrategy), nameof(FirstPersonStrategy.ApplyFovAdjustments));

        [PatchPrefix]
        public static bool Prefix(Player __1) =>
            FovGuard.HasHandsHierarchy(__1) && __1.PlayerBones?.Ribcage?.Original != null;
    }

    // Reset normally restores both the ribcage and the hands hierarchy. If the
    // hierarchy has already been torn down, retain the useful ribcage cleanup and
    // skip only the dereference that would throw.
    public sealed class FovResetNullGuardPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod() =>
            AccessTools.Method(typeof(FirstPersonStrategy), nameof(FirstPersonStrategy.ResetFovAdjustments));

        [PatchPrefix]
        public static bool Prefix(Player __1)
        {
            if (__1 == null) return false;
            var ribcage = __1.PlayerBones?.Ribcage?.Original;
            if (ribcage == null) return false;
            if (FovGuard.HasHandsHierarchy(__1)) return true;
            // Match EFT's early return when it did not apply the scale change.
            if (!Mathf.Approximately(ribcage.localScale.z, 1f))
                ribcage.localScale = Vector3.one;
            return false;
        }
    }

    internal static class FovGuard
    {
        internal static bool HasHandsHierarchy(Player player)
        {
            if (player == null) return false;
            var hands = player.HandsController;
            if (hands == null) return false;
            var hierarchy = hands.HandsHierarchy;
            return hierarchy != null && hierarchy.Self != null;
        }
    }
}
