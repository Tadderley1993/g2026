using System.Collections.Generic;
using Gerald.Rules;
using NUnit.Framework;

namespace Gerald.Tests
{
    /// <summary>2026-12-21: Brooklyn far background, slow light fades and random clouds.</summary>
    public class FarBackgroundTests
    {
        private static DayFade At(double d) => DayFade.At(d, 50f, 300f, 550f);

        [TestCase(0, 0, 0f)]
        [TestCase(50, 0, 0f)]
        [TestCase(175, 0, 0.5f)]
        [TestCase(300, 1, 0f)]
        [TestCase(425, 1, 0.5f)]
        [TestCase(550, 1, 1f)]
        [TestCase(5000, 1, 1f)]
        public void Fade_FollowsTheDistanceTable(double distance, int from, float blend)
        {
            DayFade f = At(distance);
            Assert.AreEqual(from, f.From);
            Assert.AreEqual(blend, f.Blend, 0.0001f);
        }

        [Test]
        public void Fade_NeverJumpsOrRunsBackwards()
        {
            float last = 0f;
            for (double d = 0; d <= 700; d += 0.25)
            {
                DayFade f = At(d);
                float total = f.From + f.Blend; // 0 dawn, 1 sunrise, 2 morning
                Assert.GreaterOrEqual(total, last - 0.0001f, "backwards at " + d);
                Assert.Less(total - last, 0.005f, "jump at " + d);
                last = total;
            }
            Assert.AreEqual(2f, last, 0.0001f);
        }

        private static CloudLaneSettings Lane() => new CloudLaneSettings
        {
            shapes = new[] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9 }, minSize = 0.7f, maxSize = 1.05f,
            minBaseY = 4.3f, maxBaseY = 5.5f, minGap = 1.2f, maxGap = 6f, noRepeat = 4, lookAlikes = new[] { 2, 8 },
        };

        private static List<CloudPick> Take(CloudLaneSettings s, int seed, int count)
        {
            var lane = new CloudLane(s, 100);
            lane.Reset(seed);
            var list = new List<CloudPick>();
            for (int i = 0; i < count; i++) list.Add(lane.Next());
            return list;
        }

        [Test]
        public void Clouds_DontRepeatRecentShapesOrPairLookAlikes()
        {
            List<CloudPick> c = Take(Lane(), 7, 5000);
            var used = new HashSet<int>();
            for (int i = 0; i < c.Count; i++)
            {
                used.Add(c[i].Shape);
                for (int back = 1; back <= 4 && i - back >= 0; back++) Assert.AreNotEqual(c[i - back].Shape, c[i].Shape);
                if (i > 0) Assert.IsFalse((c[i - 1].Shape == 2 && c[i].Shape == 8) || (c[i - 1].Shape == 8 && c[i].Shape == 2));
                Assert.That(c[i].Size, Is.InRange(0.7f, 1.05f));
                Assert.That(c[i].BaseY, Is.InRange(4.3f, 5.5f));
                Assert.That(c[i].GapAfter, Is.InRange(1.2f, 6f));
            }
            Assert.AreEqual(10, used.Count);
        }

        [Test]
        public void Clouds_SameSeedSameSky_AndResetReplays()
        {
            List<CloudPick> a = Take(Lane(), 42, 50), b = Take(Lane(), 42, 50), other = Take(Lane(), 43, 50);
            CollectionAssert.AreEqual(a, b);
            CollectionAssert.AreNotEqual(a, other);
        }

        [Test]
        public void Clouds_ShortShapeListsStillWork()
        {
            CloudLaneSettings s = Lane();
            s.shapes = new[] { 5 };
            foreach (CloudPick p in Take(s, 1, 20)) Assert.AreEqual(5, p.Shape);
            s.shapes = new[] { 2, 8 }; // only look-alikes left
            Assert.AreEqual(20, Take(s, 1, 20).Count);
        }
    }
}
