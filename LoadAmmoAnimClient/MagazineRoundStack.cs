using System.Collections.Generic;
using EFT.InventoryLogic;

namespace Manimal.LoadAmmoAnim
{
    // EFT positions are bottom-first. The animation can be one round ahead of
    // inventory, or behind it while the weapon is still being put away.
    internal sealed class MagazineRoundStack
    {
        private readonly Magazine _mag;
        private readonly List<Ammo> _confirmed;
        private Ammo _pending;

        internal int InitialCount { get; }
        internal Ammo Source { get; set; }
        // rounds are leaving: remember them all, the hands can show one after the game has moved it
        internal bool Unloading { get; set; }

        internal MagazineRoundStack(Magazine mag, Ammo source)
        {
            _mag = mag;
            Source = source;
            InitialCount = mag.Count;
            _confirmed = new List<Ammo>(InitialCount + 1);
            Sync(InitialCount);
        }

        internal void Sync(int real)
        {
            if (Unloading || real == _confirmed.Count) return;
            _pending = null;
            if (real < _confirmed.Count)
                _confirmed.RemoveRange(real, _confirmed.Count - real);
            while (_confirmed.Count < real)
                _confirmed.Add(_mag.GetBulletAtPosition(_confirmed.Count));
        }

        // Freeze the type the hand actually seated until EFT confirms that position.
        internal void Seat(int position, Ammo round)
        {
            if (position == _confirmed.Count) _pending = round;
        }

        internal Ammo Next(int shown) => shown < _confirmed.Count ? _confirmed[shown] : Source;

        internal Ammo At(int shown, int depth)
        {
            int position = shown - 1 - depth;
            if (position < 0 || position > _confirmed.Count) return null;
            return position == _confirmed.Count ? _pending : _confirmed[position];
        }
    }
}
