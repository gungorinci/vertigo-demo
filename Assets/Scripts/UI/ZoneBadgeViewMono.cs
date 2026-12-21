using TMPro;
using UnityEngine;
using VertigoDemo.Data;

namespace VertigoDemo.UI
{
    // Shows the next zone of one zone type, like "SAFE ZONE 15". Which type it follows is set
    // in the inspector, so a new badge is a copy of this object with another zone type.
    public class ZoneBadgeViewMono : MonoBehaviour, IZoneBadgeView
    {
        private const string ZONE_TEXT_NAME = "ui_text_badge_zone_value";

        [SerializeField] private ZoneTypeData _zoneType;
        [SerializeField, HideInInspector] private TMP_Text _zoneText;

        public ZoneTypeData ZoneType
        {
            get { return _zoneType; }
        }

        #region Public API

        public void Show(int zone)
        {
            _zoneText.text = zone.ToString();
        }

        #endregion

#if UNITY_EDITOR
        private void OnValidate()
        {
            _zoneText = transform.FindDeepComponent<TMP_Text>(ZONE_TEXT_NAME);
            // The prefab itself has no zone type; each badge in the scene picks its own.
            if (!_zoneType && gameObject.scene.IsValid())
            {
                Debug.LogWarning($"{name}: no zone type is assigned.", this);
            }
        }
#endif
    }
}
