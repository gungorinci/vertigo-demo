using UnityEngine;

namespace VertigoDemo.UI
{
    public interface IHudView
    {
        void ShowZone(string title, Color titleColor, string info);
        void ShowCountdown(string title, Color titleColor, string nextZoneName, int spinsLeft);
        void ShowIntro(Color titleColor);
    }
}
