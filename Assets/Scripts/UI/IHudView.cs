namespace VertigoDemo.UI
{
    public interface IHudView
    {
        void ShowZone(int zone, string title, string info);
        void ShowCountdown(int zone, string title, string nextZoneName, int spinsLeft);
        void ShowIntro(int zone);
    }
}
