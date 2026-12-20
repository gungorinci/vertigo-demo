using DG.Tweening;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace VertigoDemo.UI
{
    public class WheelWinEffectMono : MonoBehaviour, IWheelWinEffect
    {
        private const string GLOW_NAME = "ui_image_win_glow";
        private const string FLASH_NAME = "ui_image_win_flash";

        [SerializeField, HideInInspector, FormerlySerializedAs("glow")] private Image _glow;
        [SerializeField, HideInInspector, FormerlySerializedAs("flash")] private Image _flash;
        [SerializeField, HideInInspector, FormerlySerializedAs("slices")] private WheelSliceViewMono[] _slices;

        [SerializeField, Min(0.05f), FormerlySerializedAs("pulseDuration")] private float _pulseDuration = 0.4f;
        [SerializeField, Min(0.05f), FormerlySerializedAs("flashDuration")] private float _flashDuration = 0.5f;

        #region Unity

        private void Awake()
        {
            Hide();
        }

        #endregion

        #region Public API

        public void Play(int sliceIndex)
        {
            Hide();
            RectTransform icon = _slices[sliceIndex].IconTransform;
            PlaceAt(_glow.rectTransform, icon, isBehindIcon: true);
            PlaceAt(_flash.rectTransform, icon, isBehindIcon: false);

            // Glow: pops in, then pulses until hidden.
            _glow.gameObject.SetActive(true);
            _glow.rectTransform.localScale = Vector3.zero;
            _glow.rectTransform.DOScale(UiEffects.FULL_SCALE, UiEffects.GLOW_POP_DURATION).SetEase(Ease.OutBack).SetLink(_glow.gameObject)
                .OnComplete(StartGlowPulse);

            // Flash: grows and fades out once.
            _flash.gameObject.SetActive(true);
            _flash.rectTransform.localScale = Vector3.one * UiEffects.FLASH_START_SCALE;
            Color flashColor = _flash.color;
            flashColor.a = UiEffects.OPAQUE;
            _flash.color = flashColor;
            _flash.rectTransform.DOScale(UiEffects.FLASH_END_SCALE, _flashDuration).SetEase(Ease.OutQuad).SetLink(_flash.gameObject);
            _flash.DOFade(UiEffects.TRANSPARENT, _flashDuration).SetLink(_flash.gameObject);
        }

        public void Hide()
        {
            _glow.rectTransform.DOKill();
            _flash.rectTransform.DOKill();
            _flash.DOKill();
            _glow.gameObject.SetActive(false);
            _flash.gameObject.SetActive(false);
        }

        #endregion

        #region Effects

        private void StartGlowPulse()
        {
            _glow.rectTransform.DOScale(UiEffects.GLOW_PULSE_SCALE, _pulseDuration).SetEase(Ease.InOutSine)
                .SetLoops(UiEffects.INFINITE_LOOPS, LoopType.Yoyo).SetLink(_glow.gameObject);
        }

        private static void PlaceAt(RectTransform effect, RectTransform icon, bool isBehindIcon)
        {
            effect.SetParent(icon.parent, false);
            effect.anchoredPosition = icon.anchoredPosition;
            effect.localRotation = Quaternion.identity;

            if (isBehindIcon)
            {
                effect.SetSiblingIndex(icon.GetSiblingIndex());
            }
            else
            {
                effect.SetAsLastSibling();
            }
        }

        #endregion

#if UNITY_EDITOR
        private void OnValidate()
        {
            _glow = transform.FindDeepComponent<Image>(GLOW_NAME);
            _flash = transform.FindDeepComponent<Image>(FLASH_NAME);
            _slices = GetComponentsInChildren<WheelSliceViewMono>(true);
        }
#endif
    }
}
