using UnityEngine;
using VertigoDemo.Core;

namespace VertigoDemo.Data
{
    [CreateAssetMenu(fileName = "Effect_Bomb", menuName = "Vertigo Demo/Effects/Bomb")]
    public class BombRewardEffect : RewardEffect
    {
        #region Public API

        public override void Apply(IRunRewards<RewardData> run, RewardData reward, int amount)
        {
            run.LoseAll();
        }

        public override void Present(IRewardPresentation presentation, RewardData reward)
        {
            presentation.ShowLost();
        }

        #endregion
    }
}
