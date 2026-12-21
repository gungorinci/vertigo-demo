using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using VertigoDemo.Core;
using VertigoDemo.Data;
using VertigoDemo.UI;

namespace VertigoDemo.Game
{
    public class GameControllerMono : MonoBehaviour
    {
        [SerializeField] private List<ZoneTypeData> _zoneTypes = new List<ZoneTypeData>();
        [SerializeField] private RandomSettings _randomSettings;

        [SerializeField, Min(0f), FormerlySerializedAs("resultDelay")] private float _resultDelay = 1f;
        [SerializeField, Min(0f), FormerlySerializedAs("flyDelay")] private float _flyDelay = 0.4f;
        [SerializeField, Tooltip("Android runs at 30 fps unless asked for more.")] private int _targetFrameRate = 60;

        [SerializeField, HideInInspector, FormerlySerializedAs("controls")] private ControlsViewMono _controls;
        [SerializeField, HideInInspector, FormerlySerializedAs("wheelView")] private WheelViewMono _wheelView;
        [SerializeField, HideInInspector, FormerlySerializedAs("spinAnimator")] private WheelSpinAnimatorMono _spinAnimator;
        [SerializeField, HideInInspector, FormerlySerializedAs("resultPanel")] private ResultPanelViewMono _resultPanel;
        [SerializeField, HideInInspector, FormerlySerializedAs("hud")] private HudViewMono _hud;
        [SerializeField, HideInInspector, FormerlySerializedAs("rewardHud")] private RewardHudViewMono _rewardHud;
        [SerializeField, HideInInspector, FormerlySerializedAs("winEffect")] private WheelWinEffectMono _winEffect;
        [SerializeField, HideInInspector, FormerlySerializedAs("rewardFly")] private RewardFlyEffectMono _rewardFly;
        [SerializeField, HideInInspector, FormerlySerializedAs("walletView")] private WalletViewMono _walletView;
        [SerializeField, HideInInspector] private ZoneBarViewMono _zoneBar;
        [SerializeField, HideInInspector] private ZoneBadgeViewMono[] _zoneBadges;

        private IRandomSource _random;
        private readonly IEventBus _bus = new EventBus();
        private GameSession<RewardData> _session;
        private SpinFlow _spinFlow;
        private EconomyPresenter _economy;
        private ZonePresenter _zones;
        private ResultPresenter _result;

        #region Unity

        private void Awake()
        {
            Application.targetFrameRate = _targetFrameRate;
        }

        private void Start()
        {
            List<ZoneTypeData> zoneTypes = CollectZoneTypes();
            var schedule = new ZoneSchedule<ZoneTypeData>(zoneTypes);
            _random = _randomSettings.CreateSource();
            _session = new GameSession<RewardData>(_bus, schedule);
            _resultPanel.Bind(_bus);
            _result = new ResultPresenter(_bus, _resultPanel);
            _controls.Bind(_bus);
            _rewardHud.Bind(_bus);
            var spinViews = new SpinViews(_wheelView, _spinAnimator, _winEffect, _rewardHud, _rewardFly);
            _spinFlow = new SpinFlow(_bus, _session, _random, spinViews, new SpinTimings(_resultDelay, _flyDelay));
            _economy = new EconomyPresenter(_bus, _session, new FileSaveStore(), _walletView, CollectRewards(zoneTypes));
            _zones = new ZonePresenter(_bus, _session, schedule, _random, _spinFlow,
                new ZoneViews(_wheelView, _winEffect, _hud, _zoneBar, _zoneBadges));
            Subscribe();
            _zones.ShowZone();
            _session.AnnounceState();
        }

        private void OnDestroy()
        {
            _bus.Unsubscribe<RestartRequestedEvent>(OnRestartRequested);
            _bus.Unsubscribe<LeaveRequestedEvent>(OnLeaveRequested);
            if (_spinFlow != null)
            {
                _spinFlow.Dispose();
            }
            if (_economy != null)
            {
                _economy.Dispose();
            }
            if (_zones != null)
            {
                _zones.Dispose();
            }
            if (_result != null)
            {
                _result.Dispose();
            }
        }

        #endregion

        #region Setup

        // ZoneSchedule lives in Core and cannot see Unity's fake null, so empty or missing slots are dropped here.
        private List<ZoneTypeData> CollectZoneTypes()
        {
            var zoneTypes = new List<ZoneTypeData>();
            foreach (ZoneTypeData zoneType in _zoneTypes)
            {
                if (zoneType)
                {
                    zoneTypes.Add(zoneType);
                }
            }
            return zoneTypes;
        }

        private List<RewardData> CollectRewards(List<ZoneTypeData> zoneTypes)
        {
            var rewards = new List<RewardData>();
            foreach (ZoneTypeData zoneType in zoneTypes)
            {
                foreach (WheelSlice slice in zoneType.Wheel.Slices)
                {
                    AddNew(rewards, slice.RewardPool);
                    // Rewards from later tiers are saved too, so they must be known when the save is read.
                    foreach (RewardTier tier in slice.Tiers)
                    {
                        AddNew(rewards, tier.RewardPool);
                    }
                }
            }
            return rewards;
        }

        private static void AddNew(List<RewardData> rewards, IReadOnlyList<RewardData> pool)
        {
            foreach (RewardData reward in pool)
            {
                if (reward && !rewards.Contains(reward))
                {
                    rewards.Add(reward);
                }
            }
        }

        private void Subscribe()
        {
            _bus.Subscribe<RestartRequestedEvent>(OnRestartRequested);
            _bus.Subscribe<LeaveRequestedEvent>(OnLeaveRequested);
        }

        #endregion

        #region Handlers

        private void OnLeaveRequested(LeaveRequestedEvent leaveRequested)
        {
            // The leave button is off when leaving is not allowed, so a request here is only a late tap.
            if (!_session.CanLeave)
            {
                return;
            }

            _session.Leave();
        }

        private void OnRestartRequested(RestartRequestedEvent restartRequested)
        {
            _session.Restart();
        }

        #endregion

#if UNITY_EDITOR
        private void OnValidate()
        {
            _controls = GetComponentInChildren<ControlsViewMono>(true);
            _wheelView = GetComponentInChildren<WheelViewMono>(true);
            _spinAnimator = GetComponentInChildren<WheelSpinAnimatorMono>(true);

            _resultPanel = GetComponentInChildren<ResultPanelViewMono>(true);
            _hud = GetComponentInChildren<HudViewMono>(true);
            _rewardHud = GetComponentInChildren<RewardHudViewMono>(true);
            _winEffect = GetComponentInChildren<WheelWinEffectMono>(true);
            _rewardFly = GetComponentInChildren<RewardFlyEffectMono>(true);
            _walletView = GetComponentInChildren<WalletViewMono>(true);
            _zoneBar = GetComponentInChildren<ZoneBarViewMono>(true);
            _zoneBadges = GetComponentsInChildren<ZoneBadgeViewMono>(true);

            if (!_controls || !_wheelView || !_spinAnimator
                || !_resultPanel || !_hud || !_rewardHud || !_winEffect || !_rewardFly
                || !_walletView || !_zoneBar)
            {
                Debug.LogWarning($"{name}: a button or view was not found.", this);
            }
        }
#endif
    }
}