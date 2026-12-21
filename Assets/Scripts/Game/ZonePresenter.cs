using System;
using System.Collections.Generic;
using VertigoDemo.Core;
using VertigoDemo.Data;
using VertigoDemo.UI;

namespace VertigoDemo.Game
{
    public class ZonePresenter : IDisposable
    {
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
            _views.ZoneBar.Show(_session.Zone, _schedule);
            ShowBadges();

            // The rules are shown until the first spin of a run, and every run starts at zone 1.
            _isIntroVisible = _session.Zone == ZoneRules.FIRST_ZONE;
            if (_isIntroVisible)
            {
                _views.Hud.ShowIntro(type.AccentColor);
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

        private void OnZoneChanged(ZoneChangedEvent zoneChanged)
        {
            ShowZone();
        }

        private void OnSpinStarted(SpinStartedEvent spinStarted)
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
                _views.Hud.ShowZone(type.Title, type.AccentColor, type.Info);
                return;
            }

            _views.Hud.ShowCountdown(type.Title, type.AccentColor, _schedule.For(nextZone).DisplayName, nextZone - zone);
        }

        private void ShowBadges()
        {
            foreach (IZoneBadgeView badge in _views.Badges)
            {
                int nextZone;
                if (_schedule.TryFindNextZoneOf(badge.ZoneType, _session.Zone, out nextZone))
                {
                    badge.Show(nextZone);
                }
            }
        }

        #endregion
    }
}
