using UnityEngine;
using VertigoDemo.Core;

namespace VertigoDemo.Data
{
    public abstract class RewardEffect : ScriptableObject, IRewardEffect<RewardData>
    {
        public virtual bool ShowsInWallet
        {
            get { return false; }
        }

        #region Public API

        public abstract void Apply(IRunRewards<RewardData> run, RewardData reward, int amount);

        public abstract void Present(IRewardPresentation presentation, RewardData reward);

        #endregion
    }
}
