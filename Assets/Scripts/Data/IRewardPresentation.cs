namespace VertigoDemo.Data
{
    public interface IRewardPresentation
    {
        void ShowCollected(RewardData reward);
        void ShowLost();
    }
}
