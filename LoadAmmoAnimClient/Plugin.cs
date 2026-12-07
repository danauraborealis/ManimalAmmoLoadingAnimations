using BepInEx;
using BepInEx.Bootstrap;
using BepInEx.Configuration;
using BepInEx.Logging;
using Manimal.LoadAmmoAnim.Patches;
using System;
using System.IO;
using System.Reflection;

// the Fika compat assembly is a separate DLL that hard-refs Fika.Core. it lives
// next to this one and gets sideloaded at Awake if Fika is installed. give it
// access to our internals so it can drive the per-player session state directly.
[assembly: System.Runtime.CompilerServices.InternalsVisibleTo("LoadAmmoAnimClientFika")]

namespace Manimal.LoadAmmoAnim
{
    [BepInPlugin(BuildInfo.ModGuid, "Manimal-LoadAmmoAnim", BuildInfo.Version)]
    [BepInDependency("com.wtt.commonlib", "3.0.6")]
    // soft-dep on CLA so we load AFTER it. our plugin's GUID sorts alphabetically
    // before CLA's, which means without this hint BepInEx loads us first — and our
    // Awake-time IsInstalled check would then miss CLA in the plugin registry,
    // skipping the compat patches and breaking chained-mag loading.
    [BepInDependency("com.ozen.continuousloadammo", BepInDependency.DependencyFlags.SoftDependency)]
    [BepInDependency("com.fika.core", BepInDependency.DependencyFlags.SoftDependency)]
    [BepInDependency(FikaHeadlessGuid, BepInDependency.DependencyFlags.SoftDependency)]
    public class Plugin : BaseUnityPlugin
    {
        private const string FikaGuid = "com.fika.core";
        private const string FikaHeadlessGuid = "com.fika.headless";
        private const string FikaCompatAssemblyFileName = "LoadAmmoAnimClientFika.dll";
        private const string FikaCompatTypeName = "Manimal.LoadAmmoAnim.Fika.FikaCompatModule";

        public static bool IsHeadless => Chainloader.PluginInfos.ContainsKey(FikaHeadlessGuid);

        public static ManualLogSource LogSource;
        public static ConfigEntry<bool> UseRealModels;
        public static ConfigEntry<bool> TraceHandoff;
        public static ConfigEntry<UnlistedMagRule> UnlistedMags;

        private void Awake()
        {
            LogSource = Logger;
            UseRealModels = Config.Bind("General", "Use real magazine and round models", true,
                "Show the magazine being loaded and its rounds with the game's own models. Off: the mesh baked into the bundle.");
            UnlistedMags = Config.Bind("General", "Magazines without their own animations", UnlistedMagRule.SameWeaponOrAmmo,
                "What a magazine plays when the mod has no animations made for it (other mods' magazines, mostly). " +
                "SameWeapon: those of a magazine that fits the same weapon, nearest in capacity. " +
                "SameWeaponOrAmmo: failing that, those of a magazine for the same ammo that holds about as many. " +
                "StanagSet: always the AR-15 ones.");
            UnlistedMags.SettingChanged += (_, __) => MagAnimLookup.ForgetGuesses();
            // dev aid, on for now — turn off before a release build
            TraceHandoff = Config.Bind("Debug", "Log each round hand-off", true,
                "One log line per loaded round: how far the round in the hand was from the slot round that replaces it.");
            LogSource.LogInfo("LoadAmmoAnim loaded!");

            if (IsHeadless)
            {
                LogSource.LogInfo("[LoadAmmoAnim] headless host: item type and packet handlers only.");
                if (Chainloader.PluginInfos.ContainsKey(FikaGuid))
                    LoadFikaCompat();
                return;
            }

            // LoadMagazineProcess hooks — detect mag-loading sessions + extend the first-bullet
            // delay to fit the bundle's draw clip. driver-side, unrelated to controller dispatch.
            new LoadAmmoAnimDetectPatch().Enable();
            new LoadMagazineDrawDelayPatch().Enable();
            new RaidStartBundleWarmPatch().Enable();

            // dispatch patches. route LoadAmmoBundleItem through LoadAmmoBundleController
            // instead of the engine's default usable-item handlers. mirror of HackerMod's
            // four-patch shim for custom items.
            new SetInHandsBundlePatch().Enable();
            new ClientUsableBundleCreateAsyncPatch().Enable();
            new HandsControllerAnimationTypeBundlePatch().Enable();
            new UsableBundleInterfaceDispatchPatch().Enable();

            // defensive PWA guards — there's still a brief window during controller
            // teardown/respawn where WeaponRootAnim can be null/destroyed before the
            // new firearm controllers Setup rebinds. these silence the NRE storm
            // for those frames.
            new ProcessEffectorsNullGuardPatch().Enable();
            new VisualPassNullGuardPatch().Enable();

            if (ContinuousLoadAmmoCompat.IsInstalled)
                ContinuousLoadAmmoCompat.EnablePatches();

            // sideload the Fika compat assembly only when Fika is installed. doing
            // it via reflection means the main DLL never resolves Fika.Core types,
            // so non-Fika setups load cleanly with no missing-dependency errors.
            if (Chainloader.PluginInfos.ContainsKey(FikaGuid))
                LoadFikaCompat();
        }

        private static void LoadFikaCompat()
        {
            try
            {
                var here = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
                var dllPath = Path.Combine(here, FikaCompatAssemblyFileName);
                if (!File.Exists(dllPath))
                {
                    LogSource.LogWarning(
                        $"[LoadAmmoAnim] Fika detected but compat DLL missing at {dllPath}. " +
                        "multiplayer animations wont sync. reinstall the mod to restore the compat assembly.");
                    return;
                }

                var asm = Assembly.LoadFrom(dllPath);
                var type = asm.GetType(FikaCompatTypeName);
                if (type == null)
                {
                    LogSource.LogError($"[LoadAmmoAnim] couldnt find {FikaCompatTypeName} in {FikaCompatAssemblyFileName}.");
                    return;
                }

                var enable = type.GetMethod("Enable", BindingFlags.Public | BindingFlags.Static);
                if (enable == null)
                {
                    LogSource.LogError($"[LoadAmmoAnim] {FikaCompatTypeName}.Enable() not found.");
                    return;
                }

                enable.Invoke(null, null);
            }
            catch (Exception ex)
            {
                LogSource.LogError($"[LoadAmmoAnim] Fika compat load failed: {ex}");
            }
        }
    }
}
