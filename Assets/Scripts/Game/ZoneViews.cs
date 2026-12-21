using System.Collections.Generic;
using VertigoDemo.UI;

namespace VertigoDemo.Game
{
    public class ZoneViews
    {
        public ZoneViews(
            IWheelView wheel,
            IWheelWinEffect winEffect,
            IHudView hud,
            IZoneBarView zoneBar,
            IReadOnlyList<IZoneBadgeView> badges)
        {
            Wheel = wheel;
            WinEffect = winEffect;
            Hud = hud;
            ZoneBar = zoneBar;
            Badges = badges;
        }

        public IWheelView Wheel { get; }
        public IWheelWinEffect WinEffect { get; }
        public IHudView Hud { get; }
        public IZoneBarView ZoneBar { get; }
        public IReadOnlyList<IZoneBadgeView> Badges { get; }
    }
}
