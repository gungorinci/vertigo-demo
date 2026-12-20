using System;
using System.Collections.Generic;
using UnityEngine;
using VertigoDemo.Core;

namespace VertigoDemo.Data
{
    [Serializable]
    public class RewardTier : IRewardTier
    {
        [SerializeField, Min(2)] private int _fromZone = 2;
        [SerializeField] private List<RewardData> _rewardPool = new List<RewardData>();

        public int FromZone
        {
            get { return _fromZone; }
        }

        public IReadOnlyList<RewardData> RewardPool
        {
            get { return _rewardPool; }
        }
    }
}
