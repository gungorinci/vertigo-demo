using System;
using UnityEngine;

namespace VertigoDemo.UI
{
    public interface IRewardFlyEffect
    {
        void Fly(Sprite sprite, RectTransform from, Vector3 to, Action onArrived);
    }
}
