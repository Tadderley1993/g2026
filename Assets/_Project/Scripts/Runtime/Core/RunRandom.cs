using System;

namespace Gerald.Core
{
    /// <summary>
    /// Seeded random numbers for one run. Same seed + same stream = same sequence on
    /// every device and Unity version.
    ///
    /// Why not System.Random: its seeded algorithm is an implementation detail of the
    /// .NET runtime (Mono / IL2CPP / CoreCLR). This is a self-contained xorshift128
    /// (Marsaglia 2003) seeded through SplitMix64, so replays and daily seeds can't
    /// drift with a runtime upgrade. A struct-free class with no allocations per call.
    ///
    /// Streams: systems that draw different amounts of numbers (chunks, pigeons,
    /// pickups) each get their own stream from the run seed, so adding pigeons later
    /// doesn't change the chunk order for a seed.
    /// </summary>
    public sealed class RunRandom
    {
        /// <summary>Stream ids. Never renumber: that changes every seeded run.</summary>
        public const int StreamChunks = 1;
        public const int StreamPigeons = 2;
        public const int StreamPickups = 3;
        /// <summary>First of the far background's cloud rows; each row adds 1.</summary>
        public const int StreamFarClouds = 100;

        private uint _x, _y, _z, _w;

        public int Seed { get; private set; }
        public int Stream { get; private set; }

        public RunRandom(int seed, int stream = StreamChunks)
        {
            Reset(seed, stream);
        }

        /// <summary>Re-seed in place (used by run restart, so no new object is made).</summary>
        public void Reset(int seed, int stream = StreamChunks)
        {
            Seed = seed;
            Stream = stream;
            ulong sm = ((ulong)(uint)seed << 32) ^ (ulong)(uint)stream ^ 0x9E3779B97F4A7C15UL;
            _x = (uint)SplitMix64(ref sm);
            _y = (uint)SplitMix64(ref sm);
            _z = (uint)SplitMix64(ref sm);
            _w = (uint)SplitMix64(ref sm);
            if ((_x | _y | _z | _w) == 0) _w = 1; // xorshift must not be all-zero
        }

        private static ulong SplitMix64(ref ulong state)
        {
            state += 0x9E3779B97F4A7C15UL;
            ulong z = state;
            z = (z ^ (z >> 30)) * 0xBF58476D1CE4E5B9UL;
            z = (z ^ (z >> 27)) * 0x94D049BB133111EBUL;
            return z ^ (z >> 31);
        }

        /// <summary>Next 32 random bits.</summary>
        public uint NextUInt()
        {
            uint t = _x ^ (_x << 11);
            _x = _y; _y = _z; _z = _w;
            _w = _w ^ (_w >> 19) ^ t ^ (t >> 8);
            return _w;
        }

        /// <summary>Uniform float in [0, 1). Uses the top 24 bits so every value is exact.</summary>
        public float NextFloat() => (NextUInt() >> 8) * (1f / 16777216f);

        /// <summary>Uniform float in [min, max). Returns min if max &lt;= min.</summary>
        public float Range(float min, float max) => max <= min ? min : min + (max - min) * NextFloat();

        /// <summary>Uniform int in [minInclusive, maxExclusive). Returns minInclusive if the range is empty.</summary>
        public int Range(int minInclusive, int maxExclusive)
        {
            if (maxExclusive <= minInclusive) return minInclusive;
            uint span = (uint)(maxExclusive - minInclusive);
            // Multiply-shift: unbiased enough for game picks, no modulo bias hot spot.
            return minInclusive + (int)(((ulong)NextUInt() * span) >> 32);
        }

        /// <summary>A fresh random 31-bit seed for a normal run (balance.json seed block).</summary>
        public static int NewSeed()
        {
            ulong s = (ulong)DateTime.UtcNow.Ticks ^ ((ulong)(uint)Environment.TickCount << 21);
            return (int)(SplitMix64(ref s) & 0x7FFFFFFF);
        }

        /// <summary>
        /// Daily-challenge seed: FNV-1a 32-bit of salt + date text, masked to 31 bits
        /// (balance.json seed block). Called once per run, so string use is fine.
        /// </summary>
        public static int DailySeed(string salt, string dateText)
        {
            uint hash = 2166136261u;
            string s = salt + dateText;
            for (int i = 0; i < s.Length; i++)
            {
                // FNV over UTF-16 code units' low byte is not UTF-8; salt and dates are ASCII.
                hash ^= (byte)s[i];
                hash *= 16777619u;
            }
            return (int)(hash & 0x7FFFFFFF);
        }
    }
}
