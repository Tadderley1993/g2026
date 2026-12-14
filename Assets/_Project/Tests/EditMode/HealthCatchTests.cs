using Gerald.Config;
using Gerald.Rules;
using NUnit.Framework;

namespace Gerald.Tests
{
    /// <summary>
    /// The health / catch / escape table (Lean GDD + decisions log "Mob catch escape"),
    /// one test per row. Values match config/balance.json v1.
    /// </summary>
    public class HealthCatchTests
    {
        private static HealthConfig Health() => new HealthConfig
        {
            maxBananas = 3,
            startBananas = 3,
            obstacleDamage = 1,
            bananaPickupHeal = 1,
            bananaPickupPeels = 1,
            bananaPickupCurrency = 1,
            mashEscapeMinBananasAtCatch = 2,
            bananasAfterEscape = 1,
        };

        private static PeelsConfig Peels() => new PeelsConfig { startCount = 0, maxCount = 5, maxPeelsOnGround = 2 };

        private static HealthModel At(int bananas)
        {
            var h = new HealthModel(Health(), Peels());
            h.SetBananas(bananas);
            return h;
        }

        // ---- obstacle hits ----------------------------------------------

        [Test] public void Hit_At3_Leaves2()
        {
            var h = At(3);
            Assert.AreEqual(HitResult.Damaged, h.ApplyObstacleHit(1));
            Assert.AreEqual(2, h.Bananas);
        }

        [Test] public void Hit_At2_Leaves1()
        {
            var h = At(2);
            Assert.AreEqual(HitResult.Damaged, h.ApplyObstacleHit(1));
            Assert.AreEqual(1, h.Bananas);
        }

        [Test] public void Hit_At1_IsGameOver()
        {
            var h = At(1);
            Assert.AreEqual(HitResult.GameOver, h.ApplyObstacleHit(1));
            Assert.AreEqual(0, h.Bananas);
        }

        [Test] public void Hit_WithZeroDamage_UsesHealthObstacleDamage()
        {
            var h = At(3);
            Assert.AreEqual(HitResult.Damaged, h.ApplyObstacleHit(0));
            Assert.AreEqual(2, h.Bananas);
        }

        [Test] public void Hit_WhenObstacleDamageIsZero_CostsNoBananas()
        {
            // 2026-12-14 revamp: obstacles only slow Gerald; the mob is the only thing that costs bananas.
            var cfg = new HealthConfig { maxBananas = 3, startBananas = 3, obstacleDamage = 0,
                mashEscapeMinBananasAtCatch = 2, bananasAfterEscape = 1, bananaPickupHeal = 1, bananaPickupPeels = 1, bananaPickupCurrency = 1 };
            var h = new HealthModel(cfg, new PeelsConfig { maxCount = 5, startCount = 0 });
            Assert.AreEqual(HitResult.Ignored, h.ApplyObstacleHit(0));
            Assert.AreEqual(3, h.Bananas);
        }

        // ---- catches (judged on bananas at the moment of the catch) -------

        [Test] public void Catch_At3_IsMash() => Assert.AreEqual(CatchOutcome.MashEscape, At(3).ResolveCatch());
        [Test] public void Catch_At2_IsMash() => Assert.AreEqual(CatchOutcome.MashEscape, At(2).ResolveCatch());
        [Test] public void Catch_At1_IsGameOver() => Assert.AreEqual(CatchOutcome.GameOver, At(1).ResolveCatch());

        [Test] public void CatchRules_RespectConfiguredMinimum()
        {
            Assert.AreEqual(CatchOutcome.GameOver, CatchRules.Resolve(2, 3));
            Assert.AreEqual(CatchOutcome.MashEscape, CatchRules.Resolve(3, 3));
            Assert.AreEqual(CatchOutcome.MashEscape, CatchRules.Resolve(1, 0), "min is at least 1");
        }

        [Test] public void Catch_DoesNotChangeBananas()
        {
            var h = At(2);
            h.ResolveCatch();
            Assert.AreEqual(2, h.Bananas);
        }

        // ---- escape results ---------------------------------------------

        [Test] public void EscapeSuccess_From3_Leaves1()
        {
            var h = At(3);
            h.ApplyEscapeSuccess();
            Assert.AreEqual(1, h.Bananas);
        }

        [Test] public void EscapeSuccess_From2_Leaves1()
        {
            var h = At(2);
            h.ApplyEscapeSuccess();
            Assert.AreEqual(1, h.Bananas);
        }

        [Test] public void TerrencesExample_3_HitPile_CaughtWith2_Escapes_With1()
        {
            var h = At(3);
            h.ApplyObstacleHit(1);
            Assert.AreEqual(2, h.Bananas);
            Assert.AreEqual(CatchOutcome.MashEscape, h.ResolveCatch());
            h.ApplyEscapeSuccess();
            Assert.AreEqual(1, h.Bananas);
            // Caught again before a banana: game over.
            Assert.AreEqual(CatchOutcome.GameOver, h.ResolveCatch());
        }

        [Test] public void MashFail_OnTimeout()
        {
            var m = new MashModel();
            m.Begin(12, 3f, 0f);
            for (int i = 0; i < 11; i++) m.Tap();
            Assert.AreEqual(MashState.Running, m.Tick(2.9f));
            Assert.AreEqual(MashState.Fail, m.Tick(0.2f));
            Assert.AreEqual(MashState.Fail, m.Tap(), "taps after the end change nothing");
        }

        [Test] public void MashSuccess_OnLastTap()
        {
            var m = new MashModel();
            m.Begin(12, 3f, 0f);
            for (int i = 0; i < 11; i++) Assert.AreEqual(MashState.Running, m.Tap());
            Assert.AreEqual(MashState.Success, m.Tap());
        }

        [Test] public void MashDecay_RemovesProgress()
        {
            var m = new MashModel();
            m.Begin(5, 3f, 2f);
            m.Tap(); m.Tap(); m.Tap();
            m.Tick(1f);
            Assert.AreEqual(1, m.Taps);
        }

        [Test] public void MashTapsRequired_RoundsUp()
        {
            var curve = new CurveData { points = new[] { new CurvePoint(0, 12), new CurvePoint(3000, 13) } };
            Assert.AreEqual(12, MashModel.TapsRequiredAt(curve, 0));
            Assert.AreEqual(13, MashModel.TapsRequiredAt(curve, 1500), "12.5 rounds up");
            Assert.AreEqual(13, MashModel.TapsRequiredAt(curve, 99999));
            Assert.AreEqual(1, MashModel.TapsRequiredAt(new CurveData(), 0), "empty curve: at least 1");
        }

        // ---- banana pickups ---------------------------------------------

        [Test] public void Banana_At1_Heals_AddsPeel_AndCurrency()
        {
            var h = At(1);
            BananaPickupResult r = h.ApplyBananaPickup();
            Assert.AreEqual(2, h.Bananas);
            Assert.AreEqual(1, h.Peels);
            Assert.AreEqual(1, h.BananasCollected);
            Assert.AreEqual(1, r.Healed);
        }

        [Test] public void Banana_AtFull_StillAddsPeelAndCurrency()
        {
            var h = At(3);
            BananaPickupResult r = h.ApplyBananaPickup();
            Assert.AreEqual(3, h.Bananas);
            Assert.AreEqual(0, r.Healed);
            Assert.AreEqual(1, h.Peels);
            Assert.AreEqual(1, h.BananasCollected);
        }

        [Test] public void Peels_CapAtMax()
        {
            var h = At(3);
            for (int i = 0; i < 9; i++) h.ApplyBananaPickup();
            Assert.AreEqual(5, h.Peels);
            Assert.AreEqual(9, h.BananasCollected, "currency has no cap");
        }

        [Test] public void Peel_UseNeedsAPeel()
        {
            var h = At(3);
            Assert.IsFalse(h.TryUsePeel());
            h.ApplyBananaPickup();
            Assert.IsTrue(h.TryUsePeel());
            Assert.AreEqual(0, h.Peels);
        }

        [Test] public void Reset_RestoresStartValues()
        {
            var h = At(1);
            h.ApplyBananaPickup();
            h.Reset();
            Assert.AreEqual(3, h.Bananas);
            Assert.AreEqual(0, h.Peels);
            Assert.AreEqual(0, h.BananasCollected);
        }
    }
}
