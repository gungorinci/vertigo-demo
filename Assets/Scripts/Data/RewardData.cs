using UnityEngine;
using UnityEngine.Serialization;

namespace VertigoDemo.Data
{
    [CreateAssetMenu(fileName = "Reward_", menuName = "Vertigo Demo/Reward Data")]
    public class RewardData : ScriptableObject
    {
        [SerializeField, FormerlySerializedAs("displayName")] private string _displayName;
        [SerializeField, FormerlySerializedAs("icon")] private Sprite _icon;
        [SerializeField] private RewardEffect _effect;

        public string DisplayName
        {
            get { return _displayName; }
        }

        public Sprite Icon
        {
            get { return _icon; }
        }

        public RewardEffect Effect
        {
            get { return _effect; }
        }

        #region Validation

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (!_effect)
            {
                Debug.LogError($"{name}: no effect is assigned.", this);
            }
        }
#endif

        #endregion
    }
}
