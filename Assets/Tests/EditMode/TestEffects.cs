using VertigoDemo.Core;

namespace VertigoDemo.Tests
{
    public static class TestEffects
    {
        public static readonly IRewardEffect<string> Collect = new CollectEffect();
        public static readonly IRewardEffect<string> Bomb = new BombEffect();

        private class CollectEffect : IRewardEffect<string>
        {
            public void Apply(IRunRewards<string> run, string reward, int amount)
            {
                run.Collect(reward, amount);
            }
        }

        private class BombEffect : IRewardEffect<string>
        {
            public void Apply(IRunRewards<string> run, string reward, int amount)
            {
                run.LoseAll();
            }
        }
    }
}
