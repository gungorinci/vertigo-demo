using System.Collections.Generic;
using NUnit.Framework;
using VertigoDemo.Core;

namespace VertigoDemo.Tests
{
    public class BombPlacementTests
    {
        private const string BOMB = "bomb";

        [Test]
        public void BombZone_GetsExactlyOneBomb_EvenIfTheWheelHadOne()
        {
            var slices = new List<string> { "cash", BOMB, "gold", BOMB };

            BombPlacement.Apply(slices, IsBomb, true, BOMB, 0);

            Assert.AreEqual(1, slices.FindAll(IsBomb).Count);
            Assert.AreEqual(BOMB, slices[0]);
            Assert.AreEqual(3, slices.Count);
        }

        [Test]
        public void SafeZone_HasNoBomb()
        {
            var slices = new List<string> { "cash", BOMB, "gold" };

            BombPlacement.Apply(slices, IsBomb, false, BOMB, 0);

            Assert.IsEmpty(slices.FindAll(IsBomb));
        }

        [Test]
        public void SlotPastTheEnd_PutsTheBombLast()
        {
            var slices = new List<string> { "cash", "gold" };

            BombPlacement.Apply(slices, IsBomb, true, BOMB, 10);

            Assert.AreEqual(BOMB, slices[2]);
        }

        private static bool IsBomb(string slice)
        {
            return slice == BOMB;
        }
    }
}
