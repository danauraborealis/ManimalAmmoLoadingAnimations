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
        private const string MagazineSlot = "mod_magazine";
        // a same-ammo magazine only stands in when it holds within this many times as much
        private const double AmmoMatchCapacityRatio = 2.0;

        private static readonly Dictionary<string, MagAnimFamily> _guessed = new Dictionary<string, MagAnimFamily>();
        private static List<KeyValuePair<string, MagAnimFamily>> _listed;
        private static Dictionary<string, HashSet<string>> _weaponsByMag;

        // which clip set a magazine loads with. the table is in MagAnimFamilies.cs.
        public static MagAnimFamily GetFamily(string templateId)
        {
            if (templateId == null) return MagAnimFamily.Stanag556;
            if (MagAnimFamily.ByTemplate.TryGetValue(templateId, out var family)) return family;
            if (_meshByTemplateId.ContainsKey(templateId)) return MagAnimFamily.Stanag556;

            var rule = Plugin.UnlistedMags != null ? Plugin.UnlistedMags.Value : UnlistedMagRule.StanagSet;
            if (rule == UnlistedMagRule.StanagSet) return MagAnimFamily.Stanag556;
            if (_guessed.TryGetValue(templateId, out family)) return family;

            try
            {
                // false: the item tables arent up yet, ask again next time
                if (!Guess(templateId, rule == UnlistedMagRule.SameWeaponOrAmmo, out family)) return MagAnimFamily.Stanag556;
            }
            catch (Exception ex)
            {
                Plugin.LogSource?.LogWarning($"[LoadAmmoAnim] no set picked for magazine {templateId}: {ex.GetType().Name}: {ex.Message}");
                family = MagAnimFamily.Stanag556;
            }
            _guessed[templateId] = family;
            return family;
        }

        public static void ForgetGuesses() => _guessed.Clear();

        // another mod's magazine, or one with no set made yet: play the set of the listed magazine nearest
        // to it. one that fits a weapon this one fits comes first, then one that takes the same ammo and
        // holds about as many; nearest capacity either way.
        private static bool Guess(string templateId, bool ammoToo, out MagAnimFamily family)
        {
            family = MagAnimFamily.Stanag556;
            if (!Singleton<ItemFactory>.Instantiated) return false;
            var templates = Singleton<ItemFactory>.Instance.ItemTemplates;
            if (templates == null) return false;
            if (!templates.TryGetValue(templateId, out var template) || !(template is MagazineTemplate mine)) return true;

            if (_listed == null)
            {
                // the stanag set's own magazines are only in the mesh table
                _listed = new List<KeyValuePair<string, MagAnimFamily>>(MagAnimFamily.ByTemplate);
                foreach (var id in _meshByTemplateId.Keys)
                    if (!MagAnimFamily.ByTemplate.ContainsKey(id))
                        _listed.Add(new KeyValuePair<string, MagAnimFamily>(id, MagAnimFamily.Stanag556));
            }
            if (_weaponsByMag == null) _weaponsByMag = MapWeapons(templates);

            _weaponsByMag.TryGetValue(templateId, out var myWeapons);
            var myAmmo = AmmoIds(mine);
            int myCapacity = Capacity(mine);
            bool external = IsExternal(mine);

            string like = null;
            int bestTier = int.MaxValue, bestWeapons = 0, bestAmmo = 0;
            double bestFar = 0;
            for (int i = 0; i < _listed.Count; i++)
            {
                string id = _listed[i].Key;
                if (!templates.TryGetValue(id, out var other) || !(other is MagazineTemplate known)) continue;
                _weaponsByMag.TryGetValue(id, out var itsWeapons);
                int weapons = Shared(myWeapons, itsWeapons);
                int ammo = Shared(myAmmo, AmmoIds(known));
                double far = Math.Abs(Math.Log((double)Capacity(known) / myCapacity));

                int tier;
                if (weapons > 0) tier = 0;
                else if (ammoToo && ammo > 0 && external && IsExternal(known) && far <= Math.Log(AmmoMatchCapacityRatio) + 1e-6) tier = 1;
                else continue;

                bool better = tier != bestTier ? tier < bestTier
                    : Math.Abs(far - bestFar) > 1e-6 ? far < bestFar
                    : weapons != bestWeapons ? weapons > bestWeapons
                    : ammo != bestAmmo ? ammo > bestAmmo
                    : string.CompareOrdinal(id, like) < 0;
                if (like != null && !better) continue;
                like = id;
                family = _listed[i].Value;
                bestTier = tier;
                bestFar = far;
                bestWeapons = weapons;
                bestAmmo = ammo;
            }

            Plugin.LogSource?.LogInfo(like == null
                ? $"[LoadAmmoAnim] magazine {templateId} ({myCapacity} rounds) has no set and nothing listed is like it: playing {family.Key}"
                : $"[LoadAmmoAnim] magazine {templateId} ({myCapacity} rounds) has no set: playing {family.Key}, like {like} ({(bestTier == 0 ? "same weapon" : "same ammo")})");
            return true;
        }

        // magazine id -> the weapons whose magazine slot lists it
        private static Dictionary<string, HashSet<string>> MapWeapons(Dictionary<MongoID, ItemTemplate> templates)
        {
            var map = new Dictionary<string, HashSet<string>>();
            foreach (var pair in templates)
            {
                if (!(pair.Value is CompoundItemTemplate compound) || compound.Slots == null) continue;
                foreach (var slot in compound.Slots)
                {
                    if (slot == null || slot.ID != MagazineSlot || slot.Filters == null) continue;
                    string weapon = pair.Key;
                    foreach (var filter in slot.Filters)
                    {
                        if (filter?.Filter == null) continue;
                        foreach (var id in filter.Filter)
                        {
                            string mag = id;
                            if (!map.TryGetValue(mag, out var set)) map[mag] = set = new HashSet<string>();
                            set.Add(weapon);
                        }
                    }
                }
            }
            return map;
        }

        private static HashSet<string> AmmoIds(MagazineTemplate mag)
        {
            var set = new HashSet<string>();
            if (mag.Cartridges == null) return set;
            foreach (var stack in mag.Cartridges)
            {
                if (stack?.Filters == null) continue;
                foreach (var filter in stack.Filters)
                {
                    if (filter?.Filter == null) continue;
                    foreach (var id in filter.Filter) set.Add(id);
                }
            }
            return set;
        }

        private static int Capacity(MagazineTemplate mag)
        {
            int count = mag.Cartridges != null && mag.Cartridges.Length > 0 && mag.Cartridges[0] != null ? mag.Cartridges[0].MaxCount : 0;
            return Math.Max(1, count);
        }

        // tubes and cylinders are loaded in the gun, belts are linked: a box magazine's clips say nothing about them
        private static bool IsExternal(MagazineTemplate mag)
        {
            if (mag.MagazineWithBelt) return false;
            return mag.ReloadMagType == Weapon.EReloadMode.ExternalMagazine
                || mag.ReloadMagType == Weapon.EReloadMode.ExternalMagazineWithInternalReloadSupport;
        }

        private static int Shared(HashSet<string> a, HashSet<string> b)
        {
            if (a == null || b == null) return 0;
            int n = 0;
            foreach (var id in a)
                if (b.Contains(id)) n++;
            return n;
        }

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
