using System.Collections.Generic;
using Gerald.Config;
using Gerald.Core;
using Gerald.World;
using NUnit.Framework;

namespace Gerald.Tests
{
    public class ChunkPickerTests
    {
        private static ChunkDef Chunk(string id, string tier, float minD, params string[] obstacles)
        {
            var obs = new ChunkObstacle[obstacles.Length];
            for (int i = 0; i < obstacles.Length; i++) obs[i] = new ChunkObstacle { obstacleId = obstacles[i], gapBefore = i == 0 ? 0f : 1f };
            return new ChunkDef { id = id, tier = tier, minDistanceM = minD, obstacles = obs };
        }

        private static ChunkDef[] Library() => new[]
        {
            Chunk("E1", "easy", 0, "can"),
            Chunk("E2", "easy", 0, "pile"),
            Chunk("E3", "easy", 0, "can", "can"),
            Chunk("E4", "easy", 0, "pile", "can"),
            Chunk("E5_line", "easy", 0, "line"),
            Chunk("M1", "medium", 0, "can", "pile"),
            Chunk("M2", "medium", 0, "pile", "pile"),
            Chunk("H1", "hard", 0, "can", "pile", "can"),
            Chunk("H2", "hard", 0, "pile", "can", "pile"),
            Chunk("H_late", "hard", 5000, "can"),
            Chunk("B1", "breather", 0),
        };

        private static SpawnConfig Rules() => new SpawnConfig
        {
            noRepeatWindow = 3, breatherAfterHard = true, maxHardInRow = 1, minChunksBetweenSame = 3,
        };

        private static SectionDef Section(float e, float m, float h, float b) => new SectionDef
        {
            id = "test", gapScale = 1f, seamGapMin = 1f, seamGapMax = 2f,
            weightEasy = e, weightMedium = m, weightHard = h, weightBreather = b,
            allowedObstacles = new[] { "can", "pile" },
        };

        [Test]
        public void SameSeedGivesSameChunkOrder()
        {
            var lib = Library();
            var s = Section(0.3f, 0.3f, 0.3f, 0.1f);
            var a = new ChunkPicker(lib, Rules());
            var b = new ChunkPicker(lib, Rules());
            var ra = new RunRandom(2026);
            var rb = new RunRandom(2026);
            for (int i = 0; i < 500; i++)
                Assert.AreEqual(a.Pick(s, 100f, ra).id, b.Pick(s, 100f, rb).id, "pick " + i);
        }

        [Test]
        public void HardIsAlwaysFollowedByEasyOrBreather()
        {
            var p = new ChunkPicker(Library(), Rules());
            var r = new RunRandom(7);
            var s = Section(0.1f, 0.2f, 0.6f, 0.1f);
            ChunkTier prev = ChunkTier.Easy;
            int hards = 0;
            for (int i = 0; i < 2000; i++)
            {
                p.Pick(s, 100f, r);
                if (prev == ChunkTier.Hard)
                    Assert.IsTrue(p.LastTier == ChunkTier.Easy || p.LastTier == ChunkTier.Breather, "after hard got " + p.LastTier);
                if (p.LastTier == ChunkTier.Hard) hards++;
                prev = p.LastTier;
            }
            Assert.Greater(hards, 100, "hard chunks should still appear often with weight 0.6");
        }

        [Test]
        public void NoRepeatWithinWindow()
        {
            var p = new ChunkPicker(Library(), Rules());
            var r = new RunRandom(11);
            // Easy only: 4 eligible chunks, so the window of 3 never empties the tier.
            // (A tier with fewer chunks than the window may repeat: balance.json spawn rule.)
            var s = Section(1f, 0f, 0f, 0f);
            var recent = new List<string>();
            for (int i = 0; i < 1000; i++)
            {
                string id = p.Pick(s, 100f, r).id;
                Assert.IsFalse(recent.Contains(id), id + " repeated within 3");
                recent.Add(id);
                if (recent.Count > 3) recent.RemoveAt(0);
            }
        }

        [Test]
        public void RespectsAllowedObstaclesAndMinDistance()
        {
            var p = new ChunkPicker(Library(), Rules());
            var r = new RunRandom(3);
            var s = Section(0.25f, 0.25f, 0.25f, 0.25f);
            for (int i = 0; i < 1000; i++)
            {
                ChunkDef c = p.Pick(s, 100f, r);
                Assert.AreNotEqual("E5_line", c.id, "line not allowed in section");
                Assert.AreNotEqual("H_late", c.id, "minDistanceM not reached");
            }
        }

        [Test]
        public void ZeroWeightTierNeverPicked()
        {
            var p = new ChunkPicker(Library(), Rules());
            var r = new RunRandom(9);
            var s = Section(1f, 0f, 0f, 0f);
            for (int i = 0; i < 500; i++)
                Assert.AreEqual(ChunkTier.Easy, Tier(p.Pick(s, 100f, r)));
        }

        [Test]
        public void SmallPoolIgnoresNoRepeatInsteadOfStalling()
        {
            var lib = new[] { Chunk("only", "easy", 0, "can") };
            var p = new ChunkPicker(lib, Rules());
            var r = new RunRandom(1);
            var s = Section(1f, 0f, 0f, 0f);
            for (int i = 0; i < 10; i++) Assert.AreEqual("only", p.Pick(s, 0f, r).id);
        }

        [Test]
        public void RealConfigPicksForEverySection()
        {
            string path = System.IO.Path.GetFullPath(System.IO.Path.Combine(UnityEngine.Application.dataPath, "..", "config", "balance.json"));
            BalanceData d = Balance.Parse(System.IO.File.ReadAllText(path), null, null);
            var p = new ChunkPicker(d.chunks, d.spawn);
            var r = new RunRandom(123);
            foreach (SectionDef s in d.endless.sections)
                for (int i = 0; i < 200; i++)
                {
                    ChunkDef c = p.Pick(s, s.startM, r);
                    Assert.IsNotNull(c, "no chunk for section " + s.id);
                    foreach (ChunkObstacle o in c.obstacles) Assert.IsTrue(s.Allows(o.obstacleId), c.id + " in " + s.id);
                    Assert.GreaterOrEqual(s.startM, c.minDistanceM);
                }
        }

        private static ChunkTier Tier(ChunkDef c)
        {
            ChunkTiers.TryParse(c.tier, out ChunkTier t);
            return t;
        }
    }
}
