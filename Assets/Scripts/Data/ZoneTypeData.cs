using System;
using System.Collections.Generic;
using UnityEngine;
using VertigoDemo.Core;

namespace VertigoDemo.Data
{
    [CreateAssetMenu(fileName = "Zone_", menuName = "Vertigo Demo/Zone Type")]
    public class ZoneTypeData : ScriptableObject, IZoneType
    {
        public const int WHEEL_SLOT_COUNT = 8;
        private const int BOMB_AMOUNT = 1;

        [SerializeField, Min(1), Tooltip("Every Nth zone is this type. 1 is the default type of every other zone.")]
        private int _interval = 1;
        [SerializeField] private bool _hasBomb;
        [SerializeField] private RewardData _bombReward;
        [SerializeField, Range(0, WHEEL_SLOT_COUNT - 1)] private int _bombSlot;
        [SerializeField, Min(1)] private int _bombWeight = 10;
        [SerializeField] private WheelConfig _wheel;
        [SerializeField] private string _displayName;
        [SerializeField] private string _title;
        [SerializeField, Tooltip("Colors the wheel title and this type's zones on the zone bar.")]
        private Color _accentColor = Color.white;
        [SerializeField, Tooltip("Leave empty to show the spins left until the next special zone.")]
        private string _info;

        public int Interval
        {
            get { return _interval; }
        }

        public bool HasBomb
        {
            get { return _hasBomb; }
        }

        public WheelConfig Wheel
        {
            get { return _wheel; }
        }

        public string DisplayName
        {
            get { return _displayName; }
        }

        public string Title
        {
            get { return _title; }
        }

        public Color AccentColor
        {
            get { return _accentColor; }
        }

        public string Info
        {
            get { return _info; }
        }

        public bool HasInfo
        {
            get { return !string.IsNullOrEmpty(_info); }
        }

        #region Public API

        public List<RolledSlice> BuildWheel(int zone, IRandomSource random)
        {
            if (_hasBomb && !_bombReward)
            {
                throw new InvalidOperationException($"{name} has a bomb but no bomb reward is assigned.");
            }

            List<RolledSlice> slices = WheelRoller.Roll(_wheel, zone, random);
            var bomb = new RolledSlice(_bombReward, BOMB_AMOUNT, _bombWeight);
            BombPlacement.Apply(slices, IsBombSlice, _hasBomb, bomb, _bombSlot);
            return slices;
        }

        #endregion

        #region Internals

        private static bool IsBombSlice(RolledSlice slice)
        {
            return slice.Reward && slice.Reward.Effect is BombRewardEffect;
        }

        #endregion

        #region Validation

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (!_wheel)
            {
                Debug.LogError($"{name}: no wheel is assigned.", this);
                return;
            }

            int slots = _wheel.Slices.Count + (_hasBomb ? 1 : 0);
            if (slots != WHEEL_SLOT_COUNT)
            {
                Debug.LogError($"{name}: {_wheel.name} gives {slots} slices, the wheel has {WHEEL_SLOT_COUNT} slots.", this);
            }
            if (_hasBomb && (!_bombReward || !(_bombReward.Effect is BombRewardEffect)))
            {
                Debug.LogError($"{name}: has a bomb, so it needs a bomb reward.", this);
            }
        }
#endif

        #endregion
    }
}
