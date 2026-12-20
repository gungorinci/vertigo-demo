using System.Collections.Generic;

namespace VertigoDemo.Core
{
    public static class RewardTiers
    {
        #region Public API

        // The unlocked tier with the highest FromZone, or null while only the base pool is unlocked.
        public static TTier Select<TTier>(IReadOnlyList<TTier> tiers, int zone) where TTier : class, IRewardTier
        {
            TTier best = null;
            for (int i = 0; i < tiers.Count; i++)
            {
                TTier tier = tiers[i];
                if (tier.FromZone > zone)
                {
                    continue;
                }
                if (best == null || tier.FromZone > best.FromZone)
                {
                    best = tier;
                }
            }
            return best;
        }

        #endregion
    }
}
