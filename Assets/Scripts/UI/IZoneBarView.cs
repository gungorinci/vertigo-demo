using VertigoDemo.Core;
using VertigoDemo.Data;

namespace VertigoDemo.UI
{
    public interface IZoneBarView
    {
        void Show(int zone, ZoneSchedule<ZoneTypeData> schedule);
    }
}
