using System.Collections.Generic;
using VertigoDemo.Core;

namespace VertigoDemo.Data
{
    public static class WheelRoller
    {
        #region Public API

        public static List<RolledSlice> Roll(WheelConfig config, int zone, IRandomSource random)
        {
            var rolled = new List<RolledSlice>(config.Slices.Count + 1);

            foreach (WheelSlice slice in config.Slices)
            {
                IReadOnlyList<RewardData> pool = slice.PoolFor(zone);
                RewardData reward = pool.Count > 0 ? pool[random.Range(0, pool.Count)] : null;

                int max = slice.MaxAmount < slice.MinAmount ? slice.MinAmount : slice.MaxAmount;
                int amount = random.Range(slice.MinAmount, max + 1);
                if (slice.ScalesWithZone)
                {
                    amount = RewardScaling.ScaleAmount(amount, zone, config.GrowthPerZone);
                }
                int weight = reward ? slice.Weight : 0;
                rolled.Add(new RolledSlice(reward, amount, weight));
            }

            return rolled;
        }

        #endregion
    }
}
