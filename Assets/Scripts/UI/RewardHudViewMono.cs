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
        private const float SCROLL_RIGHT_END = 1f;

        [SerializeField, FormerlySerializedAs("boxPrefab")] private RewardBoxViewMono _boxPrefab;
        [SerializeField, HideInInspector, FormerlySerializedAs("container")] private RectTransform _container;
        [SerializeField, HideInInspector, FormerlySerializedAs("scroll")] private ScrollRect _scroll;
        [SerializeField, Min(0f), FormerlySerializedAs("revealDuration")] private float _revealDuration = 0.3f;

        private readonly Dictionary<RewardData, RewardBoxViewMono> _boxes = new Dictionary<RewardData, RewardBoxViewMono>();
        private IEventBus _bus;
        private ObjectPool<RewardBoxViewMono> _boxPool;
        private HorizontalLayoutGroup _layout;

        #region Unity

        private void Awake()
        {
            _boxPool = new ObjectPool<RewardBoxViewMono>(CreateBox, OnGetBox, OnReleaseBox);
            _layout = _container.GetComponent<HorizontalLayoutGroup>();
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
            // A new reward is added at the right end, so scroll there unless its box already exists.
            float target = SCROLL_RIGHT_END;
            RewardBoxViewMono box;
            if (_boxes.TryGetValue(reward, out box))
            {
                target = NormalizedPositionOf((RectTransform)box.transform);
            }

            _scroll.DOKill();
            _scroll.DOHorizontalNormalizedPos(target, _revealDuration).SetLink(gameObject);
        }

        public Vector3 GetTargetPosition(RewardData reward)
        {
            if (_boxes.TryGetValue(reward, out RewardBoxViewMono box))
            {
                return box.transform.position;
            }

            // A new box is appended at the right end of the container.
            float spacing = _layout && _boxes.Count > 0 ? _layout.spacing : 0f;
            float halfBox = ((RectTransform)_boxPrefab.transform).rect.width * UiEffects.HALF;
            float rightPadding = _layout ? _layout.padding.right : 0f;
            float lastBoxRight = _container.rect.xMax - rightPadding;
            var local = new Vector3(lastBoxRight + spacing + halfBox, _container.rect.center.y);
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

        private float NormalizedPositionOf(RectTransform box)
        {
            float viewportWidth = _scroll.viewport.rect.width;
            float hiddenWidth = _container.rect.width - viewportWidth;
            if (hiddenWidth <= 0f)
            {
                return 0f;
            }
            float leftEdge = box.anchoredPosition.x - viewportWidth * UiEffects.HALF;
            return Mathf.Clamp01(leftEdge / hiddenWidth);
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