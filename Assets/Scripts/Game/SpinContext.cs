using VertigoDemo.Data;

namespace VertigoDemo.Game
{
    // Everything that belongs to one spin, from the pick to the result.
    public readonly struct SpinContext
    {
        public readonly int WinnerIndex;
        public readonly RolledSlice Winner;

        public SpinContext(int winnerIndex, RolledSlice winner)
        {
            WinnerIndex = winnerIndex;
            Winner = winner;
        }

        public RewardData Reward
        {
            get { return Winner.Reward; }
        }
    }
}
