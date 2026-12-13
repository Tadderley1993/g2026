using System.Collections.Generic;
using System.IO;
using Gerald.Config;
using NUnit.Framework;
using UnityEngine;

namespace Gerald.Tests
{
    /// <summary>Parses the real config/balance.json (repo root) exactly as the game does.</summary>
    public class BalanceParsingTests
    {
        private static string ConfigPath =>
            Path.GetFullPath(Path.Combine(Application.dataPath, "..", "config", "balance.json"));

        private BalanceData _data;
        private List<string> _warnings;
        private List<string> _errors;

        [OneTimeSetUp]
        public void LoadRealConfig()
        {
            Assert.IsTrue(File.Exists(ConfigPath), "Missing " + ConfigPath);
            _warnings = new List<string>();
            _errors = new List<string>();
            _data = Balance.Parse(File.ReadAllText(ConfigPath), _warnings, _errors);
        }

        [Test]
        public void RealConfigHasNoValidationErrors()
        {
            Assert.IsEmpty(_errors, string.Join("\n", _errors));
        }

        [Test]
        public void TopLevelValuesParse()
        {
            Assert.AreEqual(1, _data.schemaVersion);
            Assert.IsNotEmpty(_data.configVersion);
            Assert.Greater(_data.player.gravity, 0f);
            Assert.Greater(_data.player.jumpHeight, 0f);
            Assert.Greater(_data.fairness.visibleAheadM, 0f);
            Assert.Greater(_data.mob.mash.timeLimit, 0f);
        }

        [Test]
        public void ArraysAndNestedBlocksParse()
        {
            Assert.Greater(_data.obstacles.Length, 0);
            Assert.Greater(_data.chunks.Length, 0);
            Assert.Greater(_data.endless.sections.Length, 0);
            Assert.Greater(_data.endless.curves.speed.points.Length, 1);
            Assert.Greater(_data.fairness.minGapTimeTable.Length, 0);
            Assert.Greater(_data.fairness.minGapTimeTable[0].points.Length, 0);
            Assert.Greater(_data.endless.sections[0].allowedObstacles.Length, 0);
        }

        [Test]
        public void EveryChunkUsesKnownObstaclesAndTiers()
        {
            foreach (ChunkDef c in _data.chunks)
            {
                Assert.IsTrue(ChunkTiers.TryParse(c.tier, out _), c.id + " tier " + c.tier);
                foreach (ChunkObstacle o in c.obstacles)
                    Assert.IsNotNull(_data.FindObstacle(o.obstacleId), c.id + " uses " + o.obstacleId);
            }
        }

        [Test]
        public void EveryObstacleHasAKnownAction()
        {
            foreach (ObstacleDef o in _data.obstacles)
                Assert.IsTrue(ObstacleActions.TryParse(o.action, out _), o.id + " action " + o.action);
        }

        [Test]
        public void SpeedCurveStartsAtConfiguredValue()
        {
            CurvePoint first = _data.endless.curves.speed.points[0];
            Assert.AreEqual(first.value, _data.endless.curves.speed.Evaluate(first.distance), 1e-5f);
        }

        [Test]
        public void LastSectionIsOpenEnded()
        {
            SectionDef[] s = _data.endless.sections;
            Assert.IsTrue(s[s.Length - 1].openEnded);
        }

        [Test]
        public void MissingPlaceholderKeysUseDefaultsAndWarn()
        {
            var warnings = new List<string>();
            var errors = new List<string>();
            BalanceData d = Balance.Parse("{ \"mob\": { \"startGap\": 12.0 } }", warnings, errors);
            Assert.AreEqual(BalanceDefaults.HealthMashEscapeMinBananasAtCatch, d.health.mashEscapeMinBananasAtCatch);
            Assert.AreEqual(BalanceDefaults.HealthBananasAfterEscape, d.health.bananasAfterEscape);
            Assert.AreEqual(BalanceDefaults.PickupsAirHeightM, d.pickups.airHeightM);
            Assert.AreEqual(12f, d.mob.startGap);
            Assert.AreEqual(BalanceDefaults.CameraGroundScreenYFraction, d.camera.groundScreenYFraction);
            Assert.AreEqual(BalanceDefaults.NewParallaxBandSpeedFactors().Length, d.parallax.bandSpeedFactors.Length);
            Assert.IsTrue(warnings.Exists(w => w.Contains("health.mashEscapeMinBananasAtCatch")));
            Assert.IsNotEmpty(errors, "An almost-empty config must fail validation.");
        }

        [Test]
        public void RealConfigHasTheCatchEscapeKeys()
        {
            // Decisions log "Mob catch escape": >= 2 bananas at the catch = mash; success leaves 1.
            Assert.AreEqual(2, _data.health.mashEscapeMinBananasAtCatch);
            Assert.AreEqual(1, _data.health.bananasAfterEscape);
            Assert.IsFalse(_warnings.Exists(w => w.Contains("health.mashEscapeMinBananasAtCatch")));
            Assert.IsFalse(_warnings.Exists(w => w.Contains("health.bananasAfterEscape")));
        }

        [Test]
        public void CatchEscapeKeysCanBeSetFromJson()
        {
            var warnings = new List<string>();
            BalanceData d = Balance.Parse("{ \"health\": { \"mashEscapeMinBananasAtCatch\": 3, \"bananasAfterEscape\": 2 } }", warnings, null);
            Assert.AreEqual(3, d.health.mashEscapeMinBananasAtCatch);
            Assert.AreEqual(2, d.health.bananasAfterEscape);
        }

        [Test]
        public void InventoryItemsGetAKind()
        {
            foreach (InventoryItemDef item in _data.inventory.items)
                Assert.IsNotEmpty(item.kind, item.id);
        }

        [Test]
        public void BrokenJsonReportsAnError()
        {
            var errors = new List<string>();
            BalanceData d = Balance.Parse("{ not json", null, errors);
            Assert.IsNotNull(d);
            Assert.IsNotEmpty(errors);
        }
    }
}
