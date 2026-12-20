using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace VertigoDemo.UI
{
    public class RewardFlyEffectMono : MonoBehaviour, IRewardFlyEffect
    {
        private const string FLY_IMAGE_NAME = "ui_image_reward_fly_value";
        private const string FLY_ANIMATOR_NAME = "ui_animator_reward_fly";

        [SerializeField, HideInInspector, FormerlySerializedAs("flyImage")] private Image _flyImage;
        [SerializeField, HideInInspector, FormerlySerializedAs("flyAnimator")] private RectTransform _flyAnimator;
        [SerializeField, Min(0.1f), FormerlySerializedAs("duration")] private float _duration = 0.6f;
        [SerializeField, FormerlySerializedAs("arcHeight")] private float _arcHeight = 200f;

        private Action _onArrived;

        #region Public API

        public void Fly(Sprite sprite, RectTransform from, Vector3 to, Action onArrived)
        {
            RectTransform flyTransform = _flyAnimator;
            flyTransform.DOKill();
            _onArrived = onArrived;

            _flyImage.sprite = sprite;
            flyTransform.position = from.position;
            flyTransform.sizeDelta = from.rect.size;
            flyTransform.localScale = Vector3.one;
            flyTransform.gameObject.SetActive(true);

            Vector3 middle = Vector3.Lerp(flyTransform.position, to, UiEffects.HALF) + flyTransform.parent.TransformVector(Vector3.up * _arcHeight);

            DOTween.Sequence()
                .Join(flyTransform.DOPath(new[] { middle, to }, _duration, PathType.CatmullRom).SetEase(Ease.InOutQuad))
                .Join(flyTransform.DOScale(UiEffects.FLY_END_SCALE, _duration))
                .OnComplete(OnFlyComplete)
                .SetLink(gameObject);
        }

        #endregion

        #region Tween callbacks

        private void OnFlyComplete()
        {
            _flyAnimator.gameObject.SetActive(false);
            if (_onArrived != null)
            {
                _onArrived();
            }
        }

        #endregion

#if UNITY_EDITOR
        private void OnValidate()
        {
            _flyImage = transform.FindDeepComponent<Image>(FLY_IMAGE_NAME);
            _flyAnimator = transform.FindDeepComponent<RectTransform>(FLY_ANIMATOR_NAME);
        }
#endif
    }
}
