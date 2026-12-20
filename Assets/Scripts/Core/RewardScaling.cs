using System;

namespace VertigoDemo.Core
{
    public static class RewardScaling
    {
        private const float BASE_MULTIPLIER = 1f;

        #region Public API

        public static float Multiplier(int zone, float growthPerZone)
        {
            return BASE_MULTIPLIER + growthPerZone * (zone - ZoneRules.FIRST_ZONE);
        }

        public static int ScaleAmount(int baseAmount, int zone, float growthPerZone)
        {
            double scaled = baseAmount * Multiplier(zone, growthPerZone);
            return Math.Max(1, (int)Math.Round(scaled, MidpointRounding.AwayFromZero));
        }

        #endregion
    }
}
