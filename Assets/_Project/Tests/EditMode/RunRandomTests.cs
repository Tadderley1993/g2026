using Gerald.Core;
using NUnit.Framework;

namespace Gerald.Tests
{
    public class RunRandomTests
    {
        [Test]
        public void SameSeedGivesSameSequence()
        {
            var a = new RunRandom(12345);
            var b = new RunRandom(12345);
            for (int i = 0; i < 1000; i++) Assert.AreEqual(a.NextUInt(), b.NextUInt());
        }

        [Test]
        public void DifferentSeedsDiffer()
        {
            var a = new RunRandom(1);
            var b = new RunRandom(2);
            int same = 0;
            for (int i = 0; i < 100; i++) if (a.NextUInt() == b.NextUInt()) same++;
            Assert.Less(same, 3);
        }

        [Test]
        public void StreamsAreIndependent()
        {
            var chunks = new RunRandom(77, RunRandom.StreamChunks);
            var pigeons = new RunRandom(77, RunRandom.StreamPigeons);
            Assert.AreNotEqual(chunks.NextUInt(), pigeons.NextUInt());
        }

        [Test]
        public void ResetRestartsTheSequence()
        {
            var r = new RunRandom(99);
            uint first = r.NextUInt();
            r.NextUInt();
            r.Reset(99);
            Assert.AreEqual(first, r.NextUInt());
        }

        /// <summary>
        /// Golden values: if this fails, the generator changed and every saved seed
        /// (daily challenge, bug repro) now gives a different run. Don't just update the
        /// numbers; that's a deliberate breaking change.
        /// </summary>
        [Test]
        public void GoldenSequenceIsStable()
        {
            var r = new RunRandom(42);
            uint[] expected = GoldenValues.Seed42;
            for (int i = 0; i < expected.Length; i++) Assert.AreEqual(expected[i], r.NextUInt(), "index " + i);
        }

        [Test]
        public void RangesStayInBounds()
        {
            var r = new RunRandom(5);
            for (int i = 0; i < 10000; i++)
            {
                float f = r.NextFloat();
                Assert.GreaterOrEqual(f, 0f);
                Assert.Less(f, 1f);
                int n = r.Range(3, 7);
                Assert.GreaterOrEqual(n, 3);
                Assert.Less(n, 7);
                float g = r.Range(1.2f, 1.6f);
                Assert.GreaterOrEqual(g, 1.2f);
                Assert.Less(g, 1.6f);
            }
            Assert.AreEqual(4, r.Range(4, 4));
        }

        [Test]
        public void DailySeedIsDeterministicAnd31Bit()
        {
            int a = RunRandom.DailySeed("gerald-daily-", "20261213");
            int b = RunRandom.DailySeed("gerald-daily-", "20261213");
            int c = RunRandom.DailySeed("gerald-daily-", "20261214");
            Assert.AreEqual(a, b);
            Assert.AreNotEqual(a, c);
            Assert.GreaterOrEqual(a, 0);
        }

        [Test]
        public void FnvMatchesReference()
        {
            // FNV-1a 32 of "a" is 0xE40C292C; masked to 31 bits.
            Assert.AreEqual((int)(0xE40C292Cu & 0x7FFFFFFF), RunRandom.DailySeed("", "a"));
        }
    }
}

namespace Gerald.Tests
{
    internal static class GoldenValues
    {
        /// <summary>First five NextUInt() values for new RunRandom(42) (stream 1).</summary>
        public static readonly uint[] Seed42 = { 2284279734u, 702996303u, 2768615890u, 3742100031u, 1831046287u };
    }
}
