namespace VertigoDemo.Core
{
    public static class ZoneRules
    {
        public const int FIRST_ZONE = 1;

        #region Public API

        public static bool CanLeave(bool isSpinning, bool zoneHasBomb)
        {
            return !isSpinning && !zoneHasBomb;
        }

        #endregion
    }
}
