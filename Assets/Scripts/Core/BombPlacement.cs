using System;
using System.Collections.Generic;

namespace VertigoDemo.Core
{
    public static class BombPlacement
    {
        #region Public API

        // Bombs only come from the zone type, so any bomb left in the regular slices is dropped first.
        public static void Apply<TSlice>(List<TSlice> slices, Predicate<TSlice> isBomb, bool hasBomb, TSlice bomb, int slot)
        {
            slices.RemoveAll(isBomb);
            if (!hasBomb)
            {
                return;
            }

            int clampedSlot = Math.Max(0, Math.Min(slot, slices.Count));
            slices.Insert(clampedSlot, bomb);
        }

        #endregion
    }
}
