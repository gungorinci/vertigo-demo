using VertigoDemo.Core;

namespace VertigoDemo.Tests
{
    public class FixedZoneLookup : IZoneLookup
    {
        private readonly bool _hasBomb;

        public FixedZoneLookup(bool hasBomb)
        {
            _hasBomb = hasBomb;
        }

        public bool HasBomb(int zone)
        {
            return _hasBomb;
        }
    }
}
