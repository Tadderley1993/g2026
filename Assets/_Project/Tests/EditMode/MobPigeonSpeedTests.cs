using System.Collections.Generic;
using Gerald.Config;
using Gerald.Core;
using Gerald.Rules;
using NUnit.Framework;

namespace Gerald.Tests
{
    /// <summary>Mob gap maths (A3), pigeon tracking (A8), speed timeline (hits, espresso) and pickup placement.</summary>
    public class MobPigeonSpeedTests
    {
        private static MobConfig Mob() => new MobConfig
        {
            startGap = 12f, maxGap = 18f, hitSurgeFrac = 0.6f, hitSurgeTime = 1f, catchGap = 0f,
            closeWarningGap = 5f, escapeGap = 12f,
        };

        private static PeelsConfig Peels() => new PeelsConfig
        {
            maxCount = 5, maxPeelsOnGround = 2, mobSlipGapGain = 4f, mobSlipDuration = 0.8f,
        };

        private static CurveData RegrowCurve() => new CurveData
        {
            points = new[]
            {
                new CurvePoint(0, 1.0f), new CurvePoint(1500, 0.7f), new CurvePoint(3500, 0.45f),
                new CurvePoint(6000, 0.3f), new CurvePoint(10000, 0.2f),
            },
        };

        // ---- mob gap ----------------------------------------------------

        [Test] public void GapRate_Formula()
        {
            Assert.AreEqual(1f, MobModel.GapRate(9f, 9f, true, 1f, 0f), 1e-5f);
            Assert.AreEqual(0f, MobModel.GapRate(9f, 9f, false, 1f, 0f), 1e-5f, "no regrow unless clean");
            Assert.AreEqual(-3f, MobModel.GapRate(6f, 9f, false, 1f, 0f), 1e-5f);
            Assert.AreEqual(5f, MobModel.GapRate(9f, 9f, false, 1f, 5f), 1e-5f, "slip adds");
        }

        [Test] public void CleanRunning_RegrowsAtTheCurveRate_AndClampsAtMax()
        {
            var m = new MobModel(Mob(), Peels());
            m.Step(2f, 9f, 9f, true, 1f, 100);
            Assert.AreEqual(14f, m.Gap, 1e-4f);
            m.Step(100f, 9f, 9f, true, 1f, 100);
            Assert.AreEqual(18f, m.Gap, 1e-4f);
        }

        [Test] public void RegrowRate_SlowsWithDistance()
        {
            CurveData c = RegrowCurve();
            Assert.Greater(c.Evaluate(0), c.Evaluate(1500));
            Assert.Greater(c.Evaluate(1500), c.Evaluate(3500));
            Assert.Greater(c.Evaluate(3500), c.Evaluate(10000));
            Assert.AreEqual(0.2f, c.Evaluate(50000), 1e-5f);
        }

        [Test] public void Hit_SurgeAndSlowdown_CloseTheGap()
        {
            var m = new MobModel(Mob(), Peels());
            m.OnGeraldHit();
            Assert.IsTrue(m.IsSurging);
            // Gerald slowed to 65 % of 9 m/s, mob at 160 %: closes at 9 * 0.95 = 8.55 m/s.
            m.Step(0.5f, 9f * 0.65f, 9f, false, 1f, 100);
            Assert.AreEqual(12f - 8.55f * 0.5f, m.Gap, 1e-3f);
        }

        [Test] public void SurgeBlocksRegrow_EvenWhenSpeedRecovered()
        {
            var m = new MobModel(Mob(), Peels());
            m.OnGeraldHit();
            m.Step(0.1f, 9f, 9f, true, 1f, 100); // surge: mob at 14.4, no regrow
            Assert.AreEqual(12f - 0.54f, m.Gap, 1e-3f);
        }

        [Test] public void GapReachesZero_IsAtCatchGap()
        {
            var m = new MobModel(Mob(), Peels());
            MobStepResult r = m.Step(10f, 5f, 9f, false, 1f, 100);
            Assert.AreEqual(0f, m.Gap);
            Assert.IsTrue(r.AtCatchGap);
        }

        [Test] public void Peel_MobSlipsWhenItReachesIt_AndGainsGap()
        {
            var m = new MobModel(Mob(), Peels());
            m.SetGap(2f);
            Assert.IsTrue(m.TryDropPeel(99.2)); // just behind Gerald at 100
            // Mob front at 100 - 2 = 98: not there yet.
            Assert.IsFalse(m.Step(0.01f, 9f, 9f, false, 0f, 100).Slipped);
            // Gerald at 101.3, gap still ~2: mob front 99.3 passes the peel.
            MobStepResult r = m.Step(0.01f, 9f, 9f, false, 0f, 101.3);
            Assert.IsTrue(r.Slipped);
            Assert.AreEqual(0, m.PeelsOnGround);
            float before = m.Gap;
            m.Step(0.8f, 9f, 9f, false, 0f, 110);
            Assert.AreEqual(before + 4f, m.Gap, 0.05f, "mobSlipGapGain over mobSlipDuration");
        }

        /// <summary>
        /// Runs at a steady 9 m/s, drops a peel 0.4 m behind Gerald's back edge and returns the seconds
        /// until the slip. The gap must not change at all before that.
        /// </summary>
        private static float SecondsUntilSlip(float gap)
        {
            var p = Peels();
            p.mobSlipStepInM = 0.5f;
            var m = new MobModel(Mob(), p);
            m.SetGap(gap);
            const float dt = 1f / 60f;
            double back = 100;
            Assert.IsTrue(m.TryDropPeel(back - 0.4));
            for (int i = 1; i <= 600; i++)
            {
                back += 9.0 * dt;
                bool slipped = m.Step(dt, 9f, 9f, false, 0f, back).Slipped;
                Assert.AreEqual(gap, m.Gap, 1e-3f, "keeps its speed until it reaches the peel");
                Assert.AreEqual(slipped, m.IsSlipping);
                if (!slipped) continue;
                m.Step(dt, 9f, 9f, false, 0f, back + 9.0 * dt);
                Assert.Greater(m.Gap, gap, "slows once it is on the peel");
                return i * dt;
            }
            Assert.Fail("never slipped");
            return 0f;
        }

        // Distance to cover = gap - 0.4 (peel behind Gerald) + 0.5 (step in), at 9 m/s.
        [TestCase(2f)]  // on screen
        [TestCase(5f)]  // off screen
        [TestCase(15f)] // far off screen
        public void Peel_MobOnlySlowsAfterRunningToThePeel(float gap)
            => Assert.AreEqual((gap + 0.1f) / 9f, SecondsUntilSlip(gap), 0.04f);

        [Test] public void Peels_LimitedOnGround()
        {
            var m = new MobModel(Mob(), Peels());
            Assert.IsTrue(m.TryDropPeel(1));
            Assert.IsTrue(m.TryDropPeel(2));
            Assert.IsFalse(m.CanDropPeel);
            Assert.IsFalse(m.TryDropPeel(3));
        }

        [Test] public void PushBack_OnlyIncreasesGap()
        {
            var m = new MobModel(Mob(), Peels());
            m.PushBackTo(18f);
            Assert.AreEqual(18f, m.Gap);
            m.PushBackTo(5f);
            Assert.AreEqual(18f, m.Gap);
        }

        // ---- pigeon tracking --------------------------------------------

        private static CurveData TrackingCurve() => new CurveData
        {
            points = new[]
            {
                new CurvePoint(0, 3f), new CurvePoint(1800, 3f), new CurvePoint(4000, 2.25f), new CurvePoint(6500, 1.5f),
            },
        };

        private static PigeonConfig Pigeon() => new PigeonConfig
        {
            lockTime = 0.5f, flightSpeed = 9f, minHeight = 0.6f, maxHeight = 3.4f, hitboxWidth = 0.7f,
            hitboxHeight = 0.45f, spawnOffsetM = 1f,
        };

        [Test] public void TrackingTime_3sEarly_To1point5sLate()
        {
            CurveData c = TrackingCurve();
            Assert.AreEqual(3f, PigeonTracker.TrackingTimeAt(c, 0), 1e-5f);
            Assert.AreEqual(3f, PigeonTracker.TrackingTimeAt(c, 1800), 1e-5f);
            Assert.AreEqual(2.625f, PigeonTracker.TrackingTimeAt(c, 2900), 1e-4f);
            Assert.AreEqual(2.25f, PigeonTracker.TrackingTimeAt(c, 4000), 1e-5f);
            Assert.AreEqual(1.5f, PigeonTracker.TrackingTimeAt(c, 6500), 1e-5f);
            Assert.AreEqual(1.5f, PigeonTracker.TrackingTimeAt(c, 20000), 1e-5f);
        }

        [Test] public void Pigeon_TracksHeight_ThenLocks_ThenFlies()
        {
            PigeonConfig c = Pigeon();
            var p = new PigeonTracker();
            p.Begin(2f, 0.8f, c);
            p.Tick(1f, 2.5f, 9f, 16f, c);
            Assert.AreEqual(PigeonState.Tracking, p.State);
            Assert.AreEqual(2.5f, p.Height, 1e-5f, "follows Gerald");
            Assert.IsTrue(p.Tick(1.01f, 1.2f, 9f, 16f, c));
            Assert.AreEqual(PigeonState.Locked, p.State);
            float locked = p.Height;
            p.Tick(0.3f, 3f, 9f, 16f, c);
            Assert.AreEqual(locked, p.Height, 1e-5f, "locked height ignores Gerald");
            Assert.IsTrue(p.Tick(0.25f, 3f, 9f, 16f, c));
            Assert.AreEqual(PigeonState.Flying, p.State);
            Assert.Less(p.X, 16f);
            float x = p.X;
            p.Tick(0.1f, 3f, 9f, 16f, c);
            Assert.AreEqual(x - (9f + 9f) * 0.1f, p.X, 1e-4f, "closes at run speed + flight speed");
            Assert.AreEqual(locked, p.Height, 1e-5f, "flies straight");
        }

        [Test] public void Pigeon_HeightIsClamped()
        {
            PigeonConfig c = Pigeon();
            var p = new PigeonTracker();
            p.Begin(3f, 0.1f, c);
            Assert.AreEqual(0.6f, p.Height, 1e-5f);
            p.Tick(0.1f, 9f, 9f, 16f, c);
            Assert.AreEqual(3.4f, p.Height, 1e-5f);
        }

        // ---- speed timeline ---------------------------------------------

        private static SpeedModel Speed() => new SpeedModel(
            new HitConfig { speedLossFrac = 0.35f, slowHoldTime = 0.3f, speedRecoveryTime = 1.5f },
            new EspressoConfig { duration = 5f, speedMult = 1.5f, dipSpeedMult = 0.85f, dipHoldTime = 0.4f, fastRecoveryTime = 0.6f });

        [Test] public void Hit_HoldsThenRampsBack()
        {
            SpeedModel s = Speed();
            s.ApplyHit();
            Assert.AreEqual(0.65f, s.Multiplier, 1e-5f);
            Assert.IsFalse(s.IsRecovered);
            s.Tick(0.3f + 0.75f);
            Assert.AreEqual(SpeedPhase.HitRamp, s.Phase);
            Assert.AreEqual(0.825f, s.Multiplier, 1e-3f);
            s.Tick(0.8f);
            Assert.AreEqual(SpeedPhase.Normal, s.Phase);
            Assert.AreEqual(1f, s.Multiplier);
            Assert.IsTrue(s.IsRecovered);
        }

        [Test] public void Espresso_Boost_Dip_FastRamp()
        {
            SpeedModel s = Speed();
            s.StartBoost();
            Assert.AreEqual(1.5f, s.Multiplier, 1e-5f);
            Assert.IsFalse(s.ApplyHit(), "invincible while boosting");
            s.Tick(5.1f);
            Assert.AreEqual(SpeedPhase.DipHold, s.Phase);
            Assert.AreEqual(0.85f, s.Multiplier, 1e-5f);
            s.Tick(0.6f); // 0.1 carried from the boost + 0.6 = 0.3 s into the 0.6 s ramp
            Assert.AreEqual(SpeedPhase.DipRamp, s.Phase);
            Assert.AreEqual(0.925f, s.Multiplier, 0.01f);
            s.Tick(0.4f);
            Assert.AreEqual(SpeedPhase.Normal, s.Phase);
        }

        // ---- pickup placement -------------------------------------------

        [Test] public void Pickups_SameSeed_SamePlacement_AndRespectSpacing()
        {
            var section = new SectionDef { bananaPerKm = 50f, espressoPerKm = 5f, lidCanPerKm = 20f, openEnded = true };
            var spawn = new SpawnConfig { pickupMinSpacingM = 20f };
            List<double> a = Run(section, spawn, 42), b = Run(section, spawn, 42);
            Assert.AreEqual(a, b);
            Assert.Greater(a.Count, 5);
            for (int i = 1; i < a.Count; i++) Assert.GreaterOrEqual(a[i] - a[i - 1], 20.0 - 1e-6);
        }

        private static List<double> Run(SectionDef s, SpawnConfig spawn, int seed)
        {
            var sched = new PickupScheduler(spawn);
            sched.Reset(new RunRandom(seed, RunRandom.StreamPickups), 0, s);
            var outList = new List<PlannedPickup>();
            var all = new List<double>();
            for (int k = 0; k < 100; k++)
            {
                double start = k * 40.0;
                sched.PlanSeam(start, start + 25.0, s, 0.1f, 0.6f, outList);
                foreach (PlannedPickup p in outList)
                {
                    Assert.GreaterOrEqual(p.TrackPosition, start);
                    Assert.LessOrEqual(p.TrackPosition, start + 25.0);
                    all.Add(p.TrackPosition);
                }
            }
            return all;
        }

        [Test] public void Pickups_NoneInASectionWithZeroRate()
        {
            var empty = new SectionDef { endM = 400, openEnded = false };
            var sched = new PickupScheduler(new SpawnConfig { pickupMinSpacingM = 20f });
            sched.Reset(new RunRandom(1, RunRandom.StreamPickups), 0, empty);
            var outList = new List<PlannedPickup>();
            sched.PlanSeam(10, 390, empty, 0.1f, 0.6f, outList);
            Assert.AreEqual(0, outList.Count);
        }
    }
}
