using System;
using System.Collections.Generic;
using VertigoDemo.Core;
using VertigoDemo.Data;
using VertigoDemo.UI;

namespace VertigoDemo.Game
{
    public class ZonePresenter : IDisposable
    {
        private const int FIRST_ZONE = 1;

        private readonly IEventBus _bus;
        private readonly GameSession<RewardData> _session;
        private readonly ZoneSchedule<ZoneTypeData> _schedule;
        private readonly IRandomSource _random;
        private readonly SpinFlow _spinFlow;
        private readonly ZoneViews _views;

        private bool _isIntroVisible;

        public ZonePresenter(
            IEventBus bus,
            GameSession<RewardData> session,
            ZoneSchedule<ZoneTypeData> schedule,
            IRandomSource random,
            SpinFlow spinFlow,
            ZoneViews views)
        {
            _bus = bus;
            _session = session;
            _schedule = schedule;
            _random = random;
            _spinFlow = spinFlow;
            _views = views;

            _bus.Subscribe<ZoneChangedEvent>(OnZoneChanged);
            _bus.Subscribe<SpinStartedEvent>(OnSpinStarted);
        }

        #region Public API

        public void ShowZone()
        {
            _views.WinEffect.Hide();

            ZoneTypeData type = _schedule.For(_session.Zone);
            List<RolledSlice> slices = type.BuildWheel(_session.Zone, _random);
            _views.Wheel.Show(type.Wheel, slices);
            _spinFlow.SetSlices(slices, type.Wheel.name);

            // The rules are shown until the first spin of a run, and every run starts at zone 1.
            _isIntroVisible = _session.Zone == FIRST_ZONE;
            if (_isIntroVisible)
            {
                _views.Hud.ShowIntro(_session.Zone);
            }
            else
            {
                ShowHud();
            }
        }

        public void Dispose()
        {
            _bus.Unsubscribe<ZoneChangedEvent>(OnZoneChanged);
            _bus.Unsubscribe<SpinStartedEvent>(OnSpinStarted);
        }

        #endregion

        #region Handlers

        private void OnZoneChanged(ZoneChangedEvent evt)
        {
            ShowZone();
        }

        private void OnSpinStarted(SpinStartedEvent evt)
        {
            if (!_isIntroVisible)
            {
                return;
            }
            _isIntroVisible = false;
            ShowHud();
        }

        #endregion

        #region Hud

        private void ShowHud()
        {
            int zone = _session.Zone;
            ZoneTypeData type = _schedule.For(zone);
            int nextZone;
            if (type.HasInfo || !_schedule.TryFindNextSpecialZone(zone, out nextZone))
            {
                _views.Hud.ShowZone(zone, type.Title, type.Info);
                return;
            }

            _views.Hud.ShowCountdown(zone, type.Title, _schedule.For(nextZone).DisplayName, nextZone - zone);
        }

        #endregion
    }
}
