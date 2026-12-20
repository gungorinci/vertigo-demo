using NUnit.Framework;
using VertigoDemo.Core;

namespace VertigoDemo.Tests
{
    public class RewardTiersTests
    {
        private class TestTier : IRewardTier
        {
            public TestTier(int fromZone, string best)
            {
                FromZone = fromZone;
                Best = best;
            }

            public int FromZone { get; }
            public string Best { get; }
        }

        private readonly TestTier[] _tiers =
        {
            new TestTier(21, "T3"),
            new TestTier(11, "T2")
        };

        [TestCase(1)]
        [TestCase(10)]
        public void EarlyZones_UseTheBasePool(int zone)
        {
            Assert.IsNull(RewardTiers.Select(_tiers, zone));
        }

        [TestCase(11, "T2")]
        [TestCase(20, "T2")]
        [TestCase(21, "T3")]
        [TestCase(90, "T3")]
        public void LaterZones_UnlockBetterTiers(int zone, string expected)
        {
            Assert.AreEqual(expected, RewardTiers.Select(_tiers, zone).Best);
        }

        [Test]
        public void NoTiers_MeansTheBasePoolForever()
        {
            Assert.IsNull(RewardTiers.Select(new TestTier[0], 100));
        }
    }
}
