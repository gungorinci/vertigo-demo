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
                RewardData reward = slice.RewardPool.Count > 0
                    ? slice.RewardPool[random.Range(0, slice.RewardPool.Count)]
                    : null;

                int max = slice.MaxAmount < slice.MinAmount ? slice.MinAmount : slice.MaxAmount;
                int baseAmount = random.Range(slice.MinAmount, max + 1);
                int amount = RewardScaling.ScaleAmount(baseAmount, zone, config.GrowthPerZone);
                int weight = reward ? slice.Weight : 0;
                rolled.Add(new RolledSlice(reward, amount, weight));
            }

            return rolled;
        }

        #endregion
    }
}
