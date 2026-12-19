using System;
using System.Collections.Generic;
using EFT;
using EFT.InventoryLogic;
using ZLinq;

namespace Manimal.LoadAmmoAnim
{
    // A match names an existing animation template. The real item and Fika packet keep the original ID.
    internal sealed class MagazineMatcher
    {
        private const double MaxCapacityRatio = 2.0;
        private readonly Dictionary<string, Match> _matches;
        internal int Count => _matches.Count;

        private sealed class Profile
        {
            public string Id;
            public int Capacity;
            public bool Listed;
            public bool BeltOnly;
            public HashSet<string> Weapons;
            public HashSet<string> Classes;
            public HashSet<MongoID> Ammo;
            public HashSet<string> Calibers;
        }

        private readonly struct Match
        {
            public readonly string Donor;
            public readonly bool SameWeapon;
            public readonly bool Listed;
            public Match(string donor, bool sameWeapon, bool listed = false)
            {
                Donor = donor;
                SameWeapon = sameWeapon;
                Listed = listed;
            }
        }

        internal MagazineMatcher(Dictionary<MongoID, ItemTemplate> templates, Func<string, bool> listed)
        {
            var weapons = templates.Values.AsValueEnumerable()
                .Where(item => item is WeaponTemplate)
                .Select(item => (WeaponTemplate)item)
                .Where(weapon => weapon.Slots != null)
                .SelectMany(weapon => weapon.Slots.AsValueEnumerable()
                    .Where(slot => slot?.ID == "mod_magazine" && slot.Filters != null)
                    .SelectMany(slot => slot.Filters.AsValueEnumerable())
                    .Where(filter => filter?.Filter != null)
                    .SelectMany(filter => filter.Filter.AsValueEnumerable()
                        .Select(id => (Id: id, Weapon: weapon, filter.ExcludedFilter))))
                .ToLookup(entry => entry.Id);

            var ammo = templates.Values.AsValueEnumerable()
                .Where(item => item is AmmoTemplate)
                .Select(item => (AmmoTemplate)item)
                .SelectMany(round => Lineage(round).AsValueEnumerable().Select(id => (Id: id, Round: round)))
                .ToLookup(entry => entry.Id, entry => entry.Round);

            Profile Describe(MagazineTemplate mag)
            {
                var hosts = Lineage(mag).AsValueEnumerable()
                    .SelectMany(id => weapons[id])
                    .Where(entry => !Excluded(mag, entry.ExcludedFilter))
                    .Select(entry => entry.Weapon)
                    .DistinctBy(weapon => weapon.StringId)
                    .ToArray();
                var normal = hosts.AsValueEnumerable().Where(host => !host.IsBeltMachineGun).ToArray();
                var stacks = mag.Cartridges ?? Array.Empty<StackSlot>();
                var rounds = stacks.AsValueEnumerable().Where(stack => stack?.Filters != null)
                    .SelectMany(stack => stack.Filters.AsValueEnumerable())
                    .Where(filter => filter?.Filter != null)
                    .SelectMany(filter => filter.Filter.AsValueEnumerable()
                        .SelectMany(id => ammo[id])
                        .Where(round => !Excluded(round, filter.ExcludedFilter)))
                    .DistinctBy(round => round._id)
                    .ToArray();
                var calibers = rounds.AsValueEnumerable().Select(round => round.Caliber)
                    .Where(caliber => !string.IsNullOrEmpty(caliber)).ToHashSet(StringComparer.OrdinalIgnoreCase);
                if (calibers.Count == 0)
                    calibers.UnionWith(normal.AsValueEnumerable().Select(host => host.ammoCaliber)
                        .Where(caliber => !string.IsNullOrEmpty(caliber)).ToArray());

                return new Profile
                {
                    Id = mag.StringId,
                    Listed = listed(mag.StringId),
                    Capacity = stacks.AsValueEnumerable().Sum(stack => Math.Max(0, stack?.MaxCount ?? 0)),
                    BeltOnly = hosts.Length > 0 && normal.Length == 0,
                    Weapons = normal.AsValueEnumerable().Select(host => host.StringId).ToHashSet(),
                    Classes = normal.AsValueEnumerable().Select(host => host.weapClass)
                        .Where(c => !string.IsNullOrEmpty(c)).ToHashSet(StringComparer.OrdinalIgnoreCase),
                    Ammo = rounds.AsValueEnumerable().Select(round => round._id).ToHashSet(),
                    Calibers = calibers
                };
            }

            var profiles = templates.Values.AsValueEnumerable()
                .Where(item => item is MagazineTemplate mag && IsDetachable(mag))
                .Select(item => Describe((MagazineTemplate)item))
                .Where(p => !p.BeltOnly).ToArray();
            var donors = profiles.AsValueEnumerable().Where(p => p.Listed && p.Capacity > 0).ToArray();
            _matches = profiles.AsValueEnumerable().ToDictionary(p => p.Id, p =>
                p.Listed ? new Match(p.Id, true, true) : Find(p, donors));
        }

        // Template filters may list a category instead of each individual item.
        private static IEnumerable<MongoID> Lineage(ItemTemplate item)
        {
            yield return item._id;
            for (int depth = 0; depth < 16 && item?.ParentId != null; depth++, item = item.Parent)
                yield return item.ParentId.Value;
        }

        private static bool Excluded(ItemTemplate item, MongoID[] ids) =>
            ids != null && ids.Length != 0 && Lineage(item).AsValueEnumerable().Any(id => Array.IndexOf(ids, id) >= 0);

        internal static bool IsDetachable(MagazineTemplate mag) =>
            mag != null && !mag.MagazineWithBelt && !mag.IsMagazineForStationaryWeapon
            && (mag.ReloadMagType == Weapon.EReloadMode.ExternalMagazine
                || mag.ReloadMagType == Weapon.EReloadMode.ExternalMagazineWithInternalReloadSupport)
            && mag.StringId != "5cffa483d7ad1a049e54ef1c"  // NSV
            && mag.StringId != "5d52d479a4b936793d58c76b"; // AGS-30

        private static Match Find(Profile mine, Profile[] donors)
        {
            if (mine.Capacity <= 0) return default;
            var best = donors.AsValueEnumerable()
                .Where(d => Math.Max(mine.Capacity, d.Capacity) <= MaxCapacityRatio * Math.Min(mine.Capacity, d.Capacity))
                .Select(d => (
                    Donor: d,
                    Hosts: mine.Weapons.AsValueEnumerable().Count(d.Weapons.Contains),
                    SameClass: mine.Classes.Overlaps(d.Classes),
                    Ammo: mine.Ammo.AsValueEnumerable().Count(d.Ammo.Contains)))
                .Where(m => m.Ammo > 0 || mine.Calibers.Overlaps(m.Donor.Calibers)
                    || (m.Hosts > 0 && (mine.Calibers.Count == 0 || m.Donor.Calibers.Count == 0)))
                .Where(m => m.Hosts > 0 || m.SameClass || mine.Classes.Count == 0 || m.Donor.Classes.Count == 0
                    || (!mine.Classes.Contains("pistol") && !m.Donor.Classes.Contains("pistol")))
                .OrderByDescending(m => m.Hosts > 0)
                .ThenByDescending(m => m.SameClass)
                .ThenBy(m => Math.Abs(Math.Log((double)m.Donor.Capacity / mine.Capacity)))
                .ThenByDescending(m => m.Hosts)
                .ThenByDescending(m => m.Ammo)
                .ThenBy(m => m.Donor.Id, StringComparer.Ordinal)
                .FirstOrDefault();
            return best.Donor == null ? default : new Match(best.Donor.Id, best.Hosts > 0);
        }

        internal string Resolve(string id, UnlistedMagRule rule)
        {
            if (string.IsNullOrEmpty(id) || !_matches.TryGetValue(id, out var match)) return null;
            if (match.Listed) return id;
            if (rule == UnlistedMagRule.StanagSet) return "55d4887d4bdc2d962f8b4570";
            if (rule == UnlistedMagRule.SameWeapon && !match.SameWeapon) return null;
            return match.Donor;
        }
    }
}
