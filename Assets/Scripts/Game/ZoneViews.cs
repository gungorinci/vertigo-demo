using VertigoDemo.UI;

namespace VertigoDemo.Game
{
    public class ZoneViews
    {
        public ZoneViews(IWheelView wheel, IWheelWinEffect winEffect, IHudView hud)
        {
            Wheel = wheel;
            WinEffect = winEffect;
            Hud = hud;
        }

        public IWheelView Wheel { get; }
        public IWheelWinEffect WinEffect { get; }
        public IHudView Hud { get; }
    }
}
