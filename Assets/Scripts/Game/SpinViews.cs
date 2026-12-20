using VertigoDemo.UI;

namespace VertigoDemo.Game
{
    public class SpinViews
    {
        public SpinViews(IWheelView wheel, IWheelSpinAnimator spinAnimator, IWheelWinEffect winEffect,
            IRewardHudView rewardHud, IRewardFlyEffect rewardFly)
        {
            Wheel = wheel;
            SpinAnimator = spinAnimator;
            WinEffect = winEffect;
            RewardHud = rewardHud;
            RewardFly = rewardFly;
        }

        public IWheelView Wheel { get; }
        public IWheelSpinAnimator SpinAnimator { get; }
        public IWheelWinEffect WinEffect { get; }
        public IRewardHudView RewardHud { get; }
        public IRewardFlyEffect RewardFly { get; }
    }
}
