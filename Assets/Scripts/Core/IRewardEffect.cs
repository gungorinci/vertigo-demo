namespace VertigoDemo.Core
{
    public interface IRewardEffect<TReward>
    {
        void Apply(IRunRewards<TReward> run, TReward reward, int amount);
    }
}
