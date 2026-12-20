namespace VertigoDemo.Core
{
    public interface IRunRewards<TReward>
    {
        void Collect(TReward reward, int amount);
        void LoseAll();
    }
}
