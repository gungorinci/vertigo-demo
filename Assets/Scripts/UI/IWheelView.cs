using System.Collections.Generic;
using UnityEngine;
using VertigoDemo.Data;

namespace VertigoDemo.UI
{
    public interface IWheelView
    {
        void Show(WheelConfig config, IReadOnlyList<RolledSlice> slices);
        RectTransform GetSliceIcon(int index);
    }
}
