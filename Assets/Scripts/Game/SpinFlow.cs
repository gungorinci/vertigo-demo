using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using VertigoDemo.Core;
using VertigoDemo.Data;

namespace VertigoDemo.Game
{
    public class SpinFlow : IDisposable, IRewardPresentation
    {
        private readonly IEventBus _bus;
        private readonly GameSession<RewardData> _session;
        private readonly IRandomSource _random;
        private readonly SpinViews _views;
        private readonly SpinTimings _timings;
        private readonly List<int> _weights = new List<int>(ZoneTypeData.WHEEL_SLOT_COUNT);

        private IReadOnlyList<RolledSlice> _slices;
        private string _wheelName;
        private int _totalWeight;
        private SpinContext _spin;
        private Tween _pendingStep;

        public SpinFlow(IEventBus bus, GameSession<RewardData> session, IRandomSource random, SpinViews views, SpinTimings timings)
        {
            _bus = bus;
            _session = session;
            _random = random;
            _views = views;
            _timings = timings;

            _bus.Subscribe<SpinRequestedEvent>(OnSpinRequested);
        }

        #region Public API

        public void SetSlices(IReadOnlyList<RolledSlice> slices, string wheelName)
        {
            _slices = slices;
            _wheelName = wheelName;

            _weights.Clear();
            _totalWeight = 0;
            for (int i = 0; i < slices.Count; i++)
            {
                _weights.Add(slices[i].Weight);
                _totalWeight += slices[i].Weight;
            }
        }

        public void Dispose()
        {
            _bus.Unsubscribe<SpinRequestedEvent>(OnSpinRequested);
            if (_pendingStep != null)
            {
                _pendingStep.Kill();
            }
        }

        #endregion

        #region Flow

        private void OnSpinRequested(SpinRequestedEvent spinRequested)
        {
            // The spin button is off outside Idle, so a request here is only a late tap.
            if (!_session.CanSpin)
            {
                return;
            }

            if (_totalWeight == 0)
            {
                Debug.LogError($"No slice can be picked on '{_wheelName}'.");
                return;
            }

            int winnerIndex = WeightedPicker.Pick(_weights, _random);
            _spin = new SpinContext(winnerIndex, _slices[winnerIndex]);

            _session.BeginSpin();
            _bus.Publish(new SpinStartedEvent());
            _views.SpinAnimator.Spin(winnerIndex, _slices.Count, _random, OnWheelStopped);
        }

        private void OnWheelStopped()
        {
            _views.WinEffect.Play(_spin.WinnerIndex);
            _spin.Reward.Effect.Present(this, _spin.Reward);
        }

        private void FlyReward()
        {
            RectTransform from = _views.Wheel.GetSliceIcon(_spin.WinnerIndex);
            Vector3 to = _views.RewardHud.GetTargetPosition(_spin.Reward);
            _views.RewardFly.Fly(_spin.Reward.Icon, from, to, CompleteSpin);
        }

        private void CompleteSpin()
        {
            _session.CompleteSpin(_spin.Reward, _spin.Winner.Amount, _spin.Reward.Effect);
        }

        #endregion

        #region Presentation

        void IRewardPresentation.ShowCollected(RewardData reward)
        {
            _views.RewardHud.Reveal(reward);
            _pendingStep = DOVirtual.DelayedCall(_timings.FlyDelay, FlyReward);
        }

        void IRewardPresentation.ShowLost()
        {
            _pendingStep = DOVirtual.DelayedCall(_timings.ResultDelay, CompleteSpin);
        }

        #endregion
    }
}
