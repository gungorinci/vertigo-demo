using VertigoDemo.Data;

namespace VertigoDemo.UI
{
    public interface IWalletView
    {
        void Show(RewardData currency, int amount);
    }
}
