using System.Collections.Generic;
using Gerald.Config;
using Gerald.Rules;
using NUnit.Framework;

namespace Gerald.Tests
{
    /// <summary>2026-12-14: street order for the Endless art (alleys, crossings, time-of-day transitions).</summary>
    public class StreetSequencerTests
    {
        private const float Factor = 0.5f;
        private const float Width = 4f; // row units per piece

        private static List<StreetPiece> Walk(SceneryConfig cfg, int seed, double toRunMetres)
        {
            var seq = new StreetSequencer(cfg, Factor);
            seq.Reset(seed, 0f);
            var list = new List<StreetPiece>();
            while (seq.PassDistance(seq.Cursor) < toRunMetres)
            {
                list.Add(seq.Next(4, 2));
                seq.Advance(Width);
            }
            return list;
        }

        [Test]
        public void TimeIndex_FollowsStarts()
        {
            var cfg = new SceneryConfig();
            Assert.AreEqual(0, StreetSequencer.TimeIndexFor(cfg, 0));
            Assert.AreEqual(0, StreetSequencer.TimeIndexFor(cfg, 2999));
            Assert.AreEqual(1, StreetSequencer.TimeIndexFor(cfg, 3000));
            Assert.AreEqual(2, StreetSequencer.TimeIndexFor(cfg, 9000));
        }

        [Test]
        public void TimeOnlyChangesAtATransition_AndInOrder()
        {
            List<StreetPiece> s = Walk(new SceneryConfig(), 7, 7000);
            int time = 0, changes = 0;
            foreach (StreetPiece p in s)
            {
                Assert.AreEqual(time, p.TimeIndex, "a piece is drawn in the time of day that is showing");
                if (p.TimeAfter != time)
                {
                    Assert.AreEqual(StreetPieceKind.Transition, p.Kind);
                    Assert.AreEqual(time + 1, p.TimeAfter);
                    time = p.TimeAfter;
                    changes++;
                }
            }
            Assert.AreEqual(2, changes, "morning -> golden hour -> night");
        }

        [Test]
        public void CrossingsCome_RoughlyEveryCrossingEveryM()
        {
            var cfg = new SceneryConfig { crossingEveryM = 400f, landmarkEveryM = 0f };
            List<StreetPiece> s = Walk(cfg, 3, 4000);
            int crossings = 0;
            foreach (StreetPiece p in s) if (p.Kind == StreetPieceKind.Crossing) crossings++;
            Assert.That(crossings, Is.InRange(7, 13));
        }

        [Test]
        public void NoTwoAlleys_NoAlleyNextToCrossing_NoTwinBuildings()
        {
            List<StreetPiece> s = Walk(new SceneryConfig { alleyChance = 0.9f }, 11, 3000);
            for (int i = 1; i < s.Count; i++)
            {
                StreetPiece a = s[i - 1], b = s[i];
                if (b.Kind == StreetPieceKind.Alley)
                    Assert.AreEqual(StreetPieceKind.Building, a.Kind, "an alley always sits next to a building");
                if (a.Kind == StreetPieceKind.Building && b.Kind == StreetPieceKind.Building)
                    Assert.AreNotEqual(a.Variant, b.Variant, "same building twice in a row");
            }
        }

        [Test]
        public void SameSeed_SameStreet()
        {
            List<StreetPiece> a = Walk(new SceneryConfig(), 42, 2000);
            List<StreetPiece> b = Walk(new SceneryConfig(), 42, 2000);
            Assert.AreEqual(a.Count, b.Count);
            for (int i = 0; i < a.Count; i++)
            {
                Assert.AreEqual(a[i].Kind, b[i].Kind);
                Assert.AreEqual(a[i].Variant, b[i].Variant);
            }
        }

        [Test]
        public void StartingDeep_StartsInThatTimeOfDay()
        {
            var seq = new StreetSequencer(new SceneryConfig(), Factor);
            seq.Reset(1, 6000f * Factor);
            Assert.AreEqual(2, seq.CurrentTime);
        }
    }
}
