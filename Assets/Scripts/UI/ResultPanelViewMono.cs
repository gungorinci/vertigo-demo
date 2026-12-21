using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;
using VertigoDemo.Core;

namespace VertigoDemo.UI
{
    public class ResultPanelViewMono : MonoBehaviour, IResultPanelView
    {
        private const string POPUP_NAME = "ui_animator_popup_result";
        private const string CARD_NAME = "ui_image_result_card_value";
        private const string ICON_NAME = "ui_image_result_icon_value";
        private const string TITLE_NAME = "ui_text_result_title_value";
        private const string RESTART_BUTTON_NAME = "ui_button_restart";
        private const string RESTART_TEXT_NAME = "ui_text_restart_value";

        [SerializeField, HideInInspector, FormerlySerializedAs("popup")] private RectTransform _popup;
        [SerializeField, HideInInspector] private Image _card;
        [SerializeField, HideInInspector, FormerlySerializedAs("icon")] private Image _icon;
        [SerializeField, HideInInspector, FormerlySerializedAs("title")] private TMP_Text _title;
        [SerializeField, HideInInspector, FormerlySerializedAs("restartButton")] private Button _restartButton;
        [SerializeField, HideInInspector, FormerlySerializedAs("restartText")] private TMP_Text _restartText;

        [SerializeField] private Sprite _loseIcon;
        [SerializeField] private Sprite _winIcon;
        [SerializeField] private Color _loseCardColor = Color.red;
        [SerializeField] private Color _winCardColor = Color.green;
        [SerializeField, Min(0f), FormerlySerializedAs("popDuration")] private float _popDuration = 0.3f;

        private IEventBus _bus;

        #region Public API

        // The panel only publishes the restart request. ResultPresenter decides when it is shown,
        // so the panel does not need to listen while it is hidden.
        public void Bind(IEventBus bus)
        {
            _bus = bus;
        }

        public void ShowLost()
        {
            Show(_loseIcon, _loseCardColor, UiTexts.LOSE_TITLE, UiTexts.LOSE_BUTTON);
        }

        public void ShowWon()
        {
            Show(_winIcon, _winCardColor, UiTexts.WIN_TITLE, UiTexts.WIN_BUTTON);
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }

        #endregion

        #region Unity

        private void OnEnable()
        {
            _restartButton.onClick.AddListener(OnRestartClicked);
        }

        private void OnDisable()
        {
            _restartButton.onClick.RemoveListener(OnRestartClicked);
        }

        #endregion

        #region Handlers

        private void OnRestartClicked()
        {
            _bus.Publish(new RestartRequestedEvent());
        }

        #endregion

        #region Popup

        private void Show(Sprite iconSprite, Color cardColor, string titleText, string buttonText)
        {
            _card.color = cardColor;
            _icon.sprite = iconSprite;
            _title.text = titleText;
            _restartText.text = buttonText;

            gameObject.SetActive(true);
            _popup.localScale = Vector3.zero;
            _popup.DOScale(UiEffects.FULL_SCALE, _popDuration).SetEase(Ease.OutBack).SetLink(gameObject);
        }

        #endregion

#if UNITY_EDITOR
        private void OnValidate()
        {
            _popup = transform.FindDeepComponent<RectTransform>(POPUP_NAME);
            _card = transform.FindDeepComponent<Image>(CARD_NAME);
            _icon = transform.FindDeepComponent<Image>(ICON_NAME);
            _title = transform.FindDeepComponent<TMP_Text>(TITLE_NAME);
            _restartButton = transform.FindDeepComponent<Button>(RESTART_BUTTON_NAME);
            _restartText = transform.FindDeepComponent<TMP_Text>(RESTART_TEXT_NAME);
        }
#endif
    }
}