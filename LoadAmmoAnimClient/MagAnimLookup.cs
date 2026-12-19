using System;
using System.Collections.Generic;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;

namespace Manimal.LoadAmmoAnim
{
    // what a magazine with no clip set of its own plays
    public enum UnlistedMagRule
    {
        StanagSet,
        SameWeapon,
        SameWeaponOrAmmo,
    }

    // mag template id -> the GameObject name we turn on inside the bundle prefab.
    // the mesh names have to match the bundle exactly. dont rename them without
    // re-exporting the bundle too.
    internal static class MagAnimLookup
    {
        private static readonly Dictionary<string, string> _meshByTemplateId =
            new Dictionary<string, string>
            {
                // standard stanag variants
                ["55d4887d4bdc2d962f8b4570"] = "stanag_MESH",           // stanag 30rd
                ["544a37c44bdc2d25388b4567"] = "stanag_60_MESH",        // stanag 60rd coffin
                ["5c6592372e221600133e47d7"] = "stanag_100_MESH",       // stanag 100rd drum

                // pmag variants
                ["5aaa5e60e5b5b000140293d6"] = "pmag_10_MESH",          // pmag 10rd
                ["5448c1d04bdc2dff2f8b4569"] = "pmag_20_MESH",          // pmag 20rd
                ["5aaa5dfee5b5b000140293d3"] = "pmag_MESH",             // pmag 30rd
                ["5d1340b3d7ad1a0b52682ed7"] = "pmag_FDE_MESH",         // pmag 30rd fde
                ["544a378f4bdc2d30388b4567"] = "pmag_40_MESH",          // pmag 40rd
                ["5d1340bdd7ad1a0e8d245aab"] = "pmag_40_FDE_MESH",      // pmag 40rd fde
                ["55802d5f4bdc2dac148b458e"] = "pmag_window_MESH",      // pmag 30rd window
                ["5d1340cad7ad1a0b0b249869"] = "pmag_window_FDE_MESH",  // pmag 30rd window fde

                // hk + other stanag-ish variants
                ["5c6d42cb2e2216000e69d7d1"] = "stanag_hk_polymer_MESH",            // hk polymer
                ["5c05413a0db834001c390617"] = "stanag_hk_416_steel_maritime_MESH", // hk 416 steel maritime
                ["5c6d450c2e221600114c997d"] = "stanag_hk_gen2_MESH",               // hk gen2
                ["5c6d46132e221601da357d56"] = "stanag_troy_battlemag_MESH",        // troy battlemag
                ["61840bedd92c473c77021635"] = "stanag_mk16_MESH",                  // mk16
                ["61840d85568c120fdd2962a5"] = "stanag_mk16_MESH",                  // mk16 fde
            };

        private const string FallbackMesh = "stanag_MESH";
        private static Dictionary<MongoID, ItemTemplate> _templates;
        private static int _templateCount;
        private static MagazineMatcher _matcher;

        private static bool Listed(string id) => MagAnimFamily.ByTemplate.ContainsKey(id)
            || _meshByTemplateId.ContainsKey(id) || ExtendedClips.HasTemplate(id);

        // One cache per loaded item catalog. Re-entering the menu or starting another
        // raid reuses it. A new backend catalog or a late template addition invalidates it.
        internal static bool EnsureMatcher()
        {
            if (!Singleton<ItemFactory>.Instantiated) return false;
            var items = Singleton<ItemFactory>.Instance.ItemTemplates;
            if (items == null || items.Count == 0) return false;
            if (ReferenceEquals(items, _templates) && items.Count == _templateCount) return _matcher != null;

            _templates = items;
            _templateCount = items.Count;
            _matcher = null;
            try
            {
                var timer = System.Diagnostics.Stopwatch.StartNew();
                _matcher = new MagazineMatcher(items, Listed);
                Plugin.LogSource?.LogInfo($"[LoadAmmoAnim] Cached animation choices for {_matcher.Count} magazines in {timer.ElapsedMilliseconds} ms.");
                return true;
            }
            catch (Exception ex)
            {
                Plugin.LogSource?.LogWarning($"[LoadAmmoAnim] Magazine matching unavailable. Using listed magazines only. {ex}");
                return false;
            }
        }

        internal static bool TryResolve(MagazineTemplate mag, out string donor)
        {
            donor = null;
            if (!MagazineMatcher.IsDetachable(mag)) return false;
            var id = mag.StringId;
            if (EnsureMatcher())
                donor = _matcher.Resolve(id, Plugin.UnlistedMags?.Value ?? UnlistedMagRule.SameWeaponOrAmmo);
            else if (Listed(id))
                donor = id;
            return donor != null;
        }

        internal static bool TryResolveRemote(string id, out string donor)
        {
            donor = null;
            if (string.IsNullOrEmpty(id) || !Singleton<ItemFactory>.Instantiated) return false;
            var items = Singleton<ItemFactory>.Instance.ItemTemplates;
            return items != null && items.TryGetValue(id, out var item)
                && TryResolve(item as MagazineTemplate, out donor);
        }

        internal static MagAnimFamily GetFamily(string donor) =>
            donor != null && MagAnimFamily.ByTemplate.TryGetValue(donor, out var family)
                ? family : MagAnimFamily.Stanag556;

        // every mesh name the bundle has. ApplyMeshSelection uses this so we only
        // toggle our own mag meshes, and leave the hand/arm renderers alone.
        public static readonly HashSet<string> AllMeshNames =
            new HashSet<string>(_meshByTemplateId.Values);

        // returns the mesh name for a given mag template id. falls back to stanag_MESH
        // if the mag isnt in the table yet.
        public static string GetMeshName(string templateId)
        {
            if (templateId != null && _meshByTemplateId.TryGetValue(templateId, out var mesh))
                return mesh;

            return FallbackMesh;
        }
    }
}
