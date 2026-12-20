using UnityEngine;
using VertigoDemo.Core;

namespace VertigoDemo.Data
{
    [CreateAssetMenu(fileName = "Effect_Collect", menuName = "Vertigo Demo/Effects/Collect")]
    public class CollectRewardEffect : RewardEffect
    {
        #region Public API

        public override void Apply(IRunRewards<RewardData> run, RewardData reward, int amount)
        {
            run.Collect(reward, amount);
        }

        public override void Present(IRewardPresentation presentation, RewardData reward)
        {
            presentation.ShowCollected(reward);
        }

        #endregion
    }
}
