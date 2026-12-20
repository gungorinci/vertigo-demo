using System;
using VertigoDemo.Core;

namespace VertigoDemo.UI
{
    public interface IWheelSpinAnimator
    {
        void Spin(int targetIndex, int sliceCount, IRandomSource random, Action onComplete);
    }
}
