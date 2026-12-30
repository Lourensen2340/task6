using System.Security.Cryptography;
using System.Text;

namespace task6.Generation
{
    public static class SeedDerivation
    {
        public static ulong Derive(ulong baseSeed, string locale, int page, int index, string channel)
        {
            var payload = $"{baseSeed}|{locale}|{page}|{index}|{channel}";
            Span<byte> hash = stackalloc byte[32];
            SHA256.HashData(Encoding.UTF8.GetBytes(payload), hash);
            return BitConverter.ToUInt64(hash);
        }

        public static ulong ParseSeed(string? rawSeed)
        {
            if (string.IsNullOrWhiteSpace(rawSeed))
            {
                Span<byte> randomBytes = stackalloc byte[sizeof(ulong)];
                RandomNumberGenerator.Fill(randomBytes);
                return BitConverter.ToUInt64(randomBytes) & ((1UL << 56) - 1);
            }

            if (ulong.TryParse(rawSeed, out var value))
                return value;

            Span<byte> hash = stackalloc byte[32];
            SHA256.HashData(Encoding.UTF8.GetBytes(rawSeed.Trim()), hash);
            return BitConverter.ToUInt64(hash);
        }
    }

    public sealed class SplitMix64(ulong state)
    {
        private ulong _state = state;

        public ulong NextUInt64()
        {
            var z = _state += 0x9E3779B97F4A7C15UL;
            z = (z ^ (z >> 30)) * 0xBF58476D1CE4E5B9UL;
            z = (z ^ (z >> 27)) * 0x94D049BB133111EBUL;
            return z ^ (z >> 31);
        }

        public double NextDouble() => (NextUInt64() >> 11) * (1.0 / (1UL << 53));

        public int NextInt(int minInclusive, int maxExclusive)
        {
            if (maxExclusive <= minInclusive) return minInclusive;
            var span = (ulong)(maxExclusive - minInclusive);
            return minInclusive + (int)(NextUInt64() % span);
        }
    }
}
