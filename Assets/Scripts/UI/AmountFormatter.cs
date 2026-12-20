using System.Globalization;

namespace VertigoDemo.UI
{
    public static class AmountFormatter
    {
        private const string AMOUNT_FORMAT = "x{0}";
        private const string TOTAL_FORMAT = "{0:N0}";

        #region Public API

        public static string Format(int amount)
        {
            return string.Format(AMOUNT_FORMAT, amount);
        }

        // Wallet balances are totals, not counts, so they are grouped (12,500) instead of prefixed with x.
        public static string FormatTotal(int total)
        {
            return string.Format(CultureInfo.InvariantCulture, TOTAL_FORMAT, total);
        }

        #endregion
    }
}
