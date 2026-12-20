namespace VertigoDemo.Game
{
    public readonly struct SpinTimings
    {
        public readonly float ResultDelay;
        public readonly float FlyDelay;

        public SpinTimings(float resultDelay, float flyDelay)
        {
            ResultDelay = resultDelay;
            FlyDelay = flyDelay;
        }
    }
}
