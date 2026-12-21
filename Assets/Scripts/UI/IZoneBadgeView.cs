using VertigoDemo.Data;

namespace VertigoDemo.UI
{
    public interface IZoneBadgeView
    {
        ZoneTypeData ZoneType { get; }
        void Show(int zone);
    }
}
