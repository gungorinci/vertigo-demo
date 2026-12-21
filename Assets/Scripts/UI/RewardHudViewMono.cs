using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.Serialization;
using UnityEngine.UI;
using VertigoDemo.Core;
using VertigoDemo.Data;

namespace VertigoDemo.UI
{
    public class RewardHudViewMono : MonoBehaviour, IRewardHudView
    {
        private const string CONTAINER_NAME = "ui_container_rewards";
        private const string SCROLL_NAME = "ui_scroll_rewards";
        private const float SCROLL_BOTTOM_END = 0f;
        private const float SCROLL_TOP_END = 1f;

        [SerializeField, FormerlySerializedAs("boxPrefab")] private RewardBoxViewMono _boxPrefab;
        [SerializeField, HideInInspector, FormerlySerializedAs("container")] private RectTransform _container;
        [SerializeField, HideInInspector, FormerlySerializedAs("scroll")] private ScrollRect _scroll;
        [SerializeField, Min(0f), FormerlySerializedAs("revealDuration")] private float _revealDuration = 0.3f;

        private readonly Dictionary<RewardData, RewardBoxViewMono> _boxes = new Dictionary<RewardData, RewardBoxViewMono>();
        private IEventBus _bus;
        private ObjectPool<RewardBoxViewMono> _boxPool;
        private VerticalLayoutGroup _layout;

        #region Unity

        private void Awake()
        {
            _boxPool = new ObjectPool<RewardBoxViewMono>(CreateBox, OnGetBox, OnReleaseBox);
            _layout = _container.GetComponent<VerticalLayoutGroup>();
        }

        private void OnEnable()
        {
            if (_bus != null)
            {
                Subscribe();
            }
        }

        private void OnDisable()
        {
            if (_bus != null)
            {
                Unsubscribe();
            }
        }

        #endregion

        #region Public API

        public void Bind(IEventBus bus)
        {
            Unbind();
            _bus = bus;
            if (isActiveAndEnabled)
            {
                Subscribe();
            }
        }

        public void Unbind()
        {
            if (_bus == null)
            {
                return;
            }
            Unsubscribe();
            _bus = null;
        }

        public void Reveal(RewardData reward)
        {
            // A new reward is added at the bottom, so scroll there unless its box already exists.
            float target = SCROLL_BOTTOM_END;
            RewardBoxViewMono box;
            if (_boxes.TryGetValue(reward, out box))
            {
                target = NormalizedPositionOf((RectTransform)box.transform);
            }

            _scroll.DOKill();
            _scroll.DOVerticalNormalizedPos(target, _revealDuration).SetLink(gameObject);
        }

        public Vector3 GetTargetPosition(RewardData reward)
        {
            if (_boxes.TryGetValue(reward, out RewardBoxViewMono box))
            {
                return box.transform.position;
            }

            // A new box is appended below the last one.
            float spacing = _layout && _boxes.Count > 0 ? _layout.spacing : 0f;
            float halfBox = ((RectTransform)_boxPrefab.transform).rect.height * UiEffects.HALF;
            float bottomPadding = _layout ? _layout.padding.bottom : 0f;
            float lastBoxBottom = _container.rect.yMin + bottomPadding;
            var local = new Vector3(_container.rect.center.x, lastBoxBottom - spacing - halfBox);
            return _container.TransformPoint(local);
        }

        #endregion

        #region Subscription

        private void Subscribe()
        {
            _bus.Subscribe<RewardChangedEvent<RewardData>>(OnRewardChanged);
            _bus.Subscribe<RewardsClearedEvent>(OnRewardsCleared);
        }

        private void Unsubscribe()
        {
            _bus.Unsubscribe<RewardChangedEvent<RewardData>>(OnRewardChanged);
            _bus.Unsubscribe<RewardsClearedEvent>(OnRewardsCleared);
        }

        #endregion

        #region Handlers

        private void OnRewardChanged(RewardChangedEvent<RewardData> rewardChanged)
        {
            SetReward(rewardChanged.Reward, rewardChanged.Total);
        }

        private void OnRewardsCleared(RewardsClearedEvent rewardsCleared)
        {
            Clear();
        }

        #endregion

        #region Boxes

        private void SetReward(RewardData reward, int total)
        {
            if (!_boxes.TryGetValue(reward, out RewardBoxViewMono box))
            {
                box = _boxPool.Get();
                _boxes.Add(reward, box);
            }
            box.Show(reward.Icon, total);
        }

        private void Clear()
        {
            foreach (RewardBoxViewMono box in _boxes.Values)
            {
                _boxPool.Release(box);
            }
            _boxes.Clear();
        }

        // The container is anchored at the top and grows down, so a box's y is negative.
        private float NormalizedPositionOf(RectTransform box)
        {
            float viewportHeight = _scroll.viewport.rect.height;
            float hiddenHeight = _container.rect.height - viewportHeight;
            if (hiddenHeight <= 0f)
            {
                return SCROLL_TOP_END;
            }
            float topEdge = -box.anchoredPosition.y - viewportHeight * UiEffects.HALF;
            return SCROLL_TOP_END - Mathf.Clamp01(topEdge / hiddenHeight);
        }

        #endregion

        #region Pool

        private RewardBoxViewMono CreateBox()
        {
            RewardBoxViewMono box = Instantiate(_boxPrefab, _container);
            box.name = _boxPrefab.name;
            return box;
        }

        private void OnGetBox(RewardBoxViewMono box)
        {
            box.gameObject.SetActive(true);
            box.transform.SetAsLastSibling();
        }

        private void OnReleaseBox(RewardBoxViewMono box)
        {
            box.gameObject.SetActive(false);
        }

        #endregion

#if UNITY_EDITOR
        private void OnValidate()
        {
            _container = transform.FindDeepComponent<RectTransform>(CONTAINER_NAME);
            _scroll = transform.FindDeepComponent<ScrollRect>(SCROLL_NAME);
        }
#endif
    }
}