using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace VertigoDemo.UI
{
    public class ZoneCellViewMono : MonoBehaviour
    {
        private const string NUMBER_TEXT_NAME = "ui_text_zone_number_value";
        private const string CURRENT_IMAGE_NAME = "ui_image_zone_current";

        [SerializeField, HideInInspector] private TMP_Text _numberText;
        [SerializeField, HideInInspector] private Image _currentImage;
        [SerializeField, Tooltip("The number color on the current zone's highlight.")]
        private Color _currentNumberColor = new Color(0.12f, 0.12f, 0.12f);

        #region Public API

        public void Show(int zone, Color color, bool isCurrent)
        {
            _numberText.text = zone.ToString();
            _numberText.color = isCurrent ? _currentNumberColor : color;
            _currentImage.enabled = isCurrent;
        }

        #endregion

#if UNITY_EDITOR
        private void OnValidate()
        {
            _numberText = transform.FindDeepComponent<TMP_Text>(NUMBER_TEXT_NAME);
            _currentImage = transform.FindDeepComponent<Image>(CURRENT_IMAGE_NAME);
        }
#endif
    }
}
