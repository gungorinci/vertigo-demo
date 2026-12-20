using UnityEngine;
using VertigoDemo.Data;

namespace VertigoDemo.UI
{
    public interface IRewardHudView
    {
        void Reveal(RewardData reward);
        Vector3 GetTargetPosition(RewardData reward);
    }
}
