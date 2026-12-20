using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using VertigoDemo.Core;

namespace VertigoDemo.Data
{
    [CreateAssetMenu(fileName = "Wheel_", menuName = "Vertigo Demo/Wheel Config")]
    public class WheelConfig : ScriptableObject
    {
        [SerializeField, FormerlySerializedAs("wheelSprite")] private Sprite _wheelSprite;
        [SerializeField, FormerlySerializedAs("indicatorSprite")] private Sprite _indicatorSprite;
        [SerializeField, FormerlySerializedAs("slices")] private List<WheelSlice> _slices = new List<WheelSlice>();
        [SerializeField, Range(0f, 0.5f)] private float _growthPerZone = 0.08f;

        public Sprite WheelSprite
        {
            get { return _wheelSprite; }
        }

        public Sprite IndicatorSprite
        {
            get { return _indicatorSprite; }
        }

        public IReadOnlyList<WheelSlice> Slices
        {
            get { return _slices; }
        }

        public float GrowthPerZone
        {
            get { return _growthPerZone; }
        }

        #region Validation

#if UNITY_EDITOR
        private void OnValidate()
        {
            for (int i = 0; i < _slices.Count; i++)
            {
                WheelSlice slice = _slices[i];
                ValidatePool(slice.RewardPool, $"slice {i}");

                int previousZone = ZoneRules.FIRST_ZONE;
                foreach (RewardTier tier in slice.Tiers)
                {
                    ValidatePool(tier.RewardPool, $"slice {i}, tier from zone {tier.FromZone},");
                    if (tier.FromZone <= previousZone)
                    {
                        LogProblem($"slice {i} has tiers out of zone order.");
                    }
                    previousZone = tier.FromZone;
                }

                if (slice.MaxAmount < slice.MinAmount)
                {
                    LogProblem($"slice {i} has Max Amount below Min Amount.");
                }
            }
        }

        private void ValidatePool(IReadOnlyList<RewardData> pool, string owner)
        {
            int rewards = 0;
            foreach (RewardData reward in pool)
            {
                if (!reward)
                {
                    continue;
                }
                rewards++;
                if (reward.Effect is BombRewardEffect)
                {
                    LogProblem($"{owner} has a bomb, bombs are placed by the zone type.");
                }
            }

            if (rewards == 0)
            {
                LogProblem($"{owner} has an empty reward pool.");
            }
        }

        private void LogProblem(string problem)
        {
            Debug.LogError($"{name}: {problem}", this);
        }
#endif

        #endregion
    }
}
