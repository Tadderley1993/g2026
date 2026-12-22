using Gerald.Core;
using Gerald.Player;
using Gerald.World;
using NUnit.Framework;

namespace Gerald.Tests
{
    public class PoolTests
    {
        private class Item : IPoolable
        {
            public int Taken, Returned;
            public void OnTakenFromPool() => Taken++;
            public void OnReturnedToPool() => Returned++;
        }

        [Test]
        public void PrewarmCreatesUpFrontAndReuses()
        {
            int created = 0;
            var pool = new Pool<Item>(() => { created++; return new Item(); }, prewarm: 4);
            Assert.AreEqual(4, created);
            Item a = pool.Get();
            pool.Release(a);
            Item b = pool.Get();
            Assert.AreSame(a, b);
            Assert.AreEqual(4, created);
            Assert.AreEqual(2, a.Taken);
            Assert.AreEqual(1, a.Returned);
            Assert.IsFalse(pool.HasGrown);
        }

        [Test]
        public void GrowsWhenDryAndReportsIt()
        {
            var pool = new Pool<Item>(() => new Item(), prewarm: 1);
            pool.Get();
            pool.Get();
            Assert.IsTrue(pool.HasGrown);
            Assert.AreEqual(2, pool.CountActive);
        }
    }

    public class FramingTests
    {
        [Test]
        public void ReferenceAspectShowsExactlyVisibleAhead()
        {
            var r = FramingMath.Compute(12.5f, 0.8f, 0.15f, 16f / 9f, 16f / 9f, 0.2f);
            Assert.AreEqual(12.5f, r.VisibleAhead, 1e-3f);
            Assert.AreEqual(r.Width * 0.15f, r.BehindCentre, 1e-3f);
        }

        [Test]
        public void WiderScreenKeepsHeightAndSeesMore()
        {
            var a = FramingMath.Compute(12.5f, 0.8f, 0.15f, 16f / 9f, 16f / 9f, 0.2f);
            var b = FramingMath.Compute(12.5f, 0.8f, 0.15f, 16f / 9f, 19.5f / 9f, 0.2f);
            Assert.AreEqual(a.OrthoSize, b.OrthoSize, 1e-4f);
            Assert.Greater(b.VisibleAhead, a.VisibleAhead);
        }

        [Test]
        public void NarrowerScreenZoomsOutToKeepFairness()
        {
            var r = FramingMath.Compute(12.5f, 0.8f, 0.15f, 16f / 9f, 4f / 3f, 0.2f);
            Assert.AreEqual(12.5f, r.VisibleAhead, 1e-3f);
        }

        [Test]
        public void Framing_WideView_ShowsMoreRoadAndKeepsGeraldAndGroundInPlace()
        {
            var a = FramingMath.Compute(12.5f, 0.8f, 0.15f, 16f / 9f, 19.5f / 9f, 0.2f);
            var b = FramingMath.Compute(12.5f, 0.8f, 0.15f, 16f / 9f, 19.5f / 9f, 0.2f, 1.25f);
            Assert.AreEqual(a.Width * 1.25f, b.Width, 0.001f);
            Assert.AreEqual(a.OrthoSize * 1.25f, b.OrthoSize, 0.001f);
            Assert.AreEqual(0.15f, b.BehindCentre / b.Width, 0.0001f);
            Assert.AreEqual(0.2f, (b.OrthoSize - b.CameraPos.y) / (2f * b.OrthoSize), 0.0001f);
        }

        [Test]
        public void GroundLineSitsAtConfiguredFraction()
        {
            var r = FramingMath.Compute(12.5f, 0.8f, 0.15f, 16f / 9f, 16f / 9f, 0.2f);
            float bottom = r.CameraPos.y - r.OrthoSize;
            Assert.AreEqual(0.2f, (0f - bottom) / (2f * r.OrthoSize), 1e-4f);
        }
    }

    public class JumpMathTests
    {
        [Test]
        public void MatchesBalanceNotes()
        {
            // balance-notes section 2: g 36, jump 2.2 m -> v0 12.59 m/s, airtime 0.699 s.
            Assert.AreEqual(12.59f, JumpMath.TakeOffSpeed(36f, 2.2f), 0.01f);
            Assert.AreEqual(0.699f, JumpMath.AirTime(36f, 2.2f), 0.002f);
        }
    }
}
