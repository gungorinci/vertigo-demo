using TMPro;
using UnityEngine;
using UnityEngine.Serialization;

namespace VertigoDemo.UI
{
    public class HudViewMono : MonoBehaviour, IHudView
    {
        private const string TITLE_TEXT_NAME = "ui_text_wheel_title_value";
        private const string INFO_TEXT_NAME = "ui_text_wheel_info_value";
        private const int LAST_SPIN = 1;

        [SerializeField, HideInInspector, FormerlySerializedAs("titleText")] private TMP_Text _titleText;
        [SerializeField, HideInInspector, FormerlySerializedAs("infoText")] private TMP_Text _infoText;

        #region Public API

        public void ShowZone(string title, Color titleColor, string info)
        {
            _titleText.text = title;
            _titleText.color = titleColor;
            _infoText.text = info;
        }

        public void ShowCountdown(string title, Color titleColor, string nextZoneName, int spinsLeft)
        {
            string info = string.Format(UiTexts.COUNTDOWN_FORMAT, nextZoneName, spinsLeft);
            if (spinsLeft == LAST_SPIN)
            {
                info = string.Format(UiTexts.COUNTDOWN_NEXT_FORMAT, nextZoneName);
            }
            ShowZone(title, titleColor, info);
        }

        // Shown before the first spin of a run: the rules in one line.
        public void ShowIntro(Color titleColor)
        {
            ShowZone(UiTexts.INTRO_TITLE, titleColor, UiTexts.INTRO_INFO);
        }

        #endregion

#if UNITY_EDITOR
        private void OnValidate()
        {
            _titleText = transform.FindDeepComponent<TMP_Text>(TITLE_TEXT_NAME);
            _infoText = transform.FindDeepComponent<TMP_Text>(INFO_TEXT_NAME);
        }
#endif
    }
}