using UnityEngine;

namespace VertigoDemo.Data
{
    [CreateAssetMenu(fileName = "Effect_Currency", menuName = "Vertigo Demo/Effects/Currency")]
    public class CurrencyRewardEffect : CollectRewardEffect
    {
        public override bool ShowsInWallet
        {
            get { return true; }
        }
    }
}
