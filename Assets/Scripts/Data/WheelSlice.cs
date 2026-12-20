using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using VertigoDemo.Core;

namespace VertigoDemo.Data
{
    [Serializable]
    public class WheelSlice
    {
        [SerializeField, FormerlySerializedAs("rewardPool"), Tooltip("The rewards from zone 1 until the first tier unlocks.")]
        private List<RewardData> _rewardPool = new List<RewardData>();
        [SerializeField, Tooltip("Better pools that replace the base pool from their zone on.")]
        private List<RewardTier> _tiers = new List<RewardTier>();
        [SerializeField, Min(1), FormerlySerializedAs("minAmount")] private int _minAmount = 1;
        [SerializeField, Min(1), FormerlySerializedAs("maxAmount")] private int _maxAmount = 1;
        [SerializeField, Min(0), FormerlySerializedAs("weight")] private int _weight = 10;
        [SerializeField, Tooltip("Off for single items such as weapons, whose count should not grow.")]
        private bool _scalesWithZone = true;

        public IReadOnlyList<RewardData> RewardPool
        {
            get { return _rewardPool; }
        }

        public IReadOnlyList<RewardTier> Tiers
        {
            get { return _tiers; }
        }

        public int MinAmount
        {
            get { return _minAmount; }
        }

        public int MaxAmount
        {
            get { return _maxAmount; }
        }

        public int Weight
        {
            get { return _weight; }
        }

        public bool ScalesWithZone
        {
            get { return _scalesWithZone; }
        }

        #region Public API

        public IReadOnlyList<RewardData> PoolFor(int zone)
        {
            RewardTier tier = RewardTiers.Select(_tiers, zone);
            if (tier == null)
            {
                return _rewardPool;
            }
            return tier.RewardPool;
        }

        #endregion
    }
}
