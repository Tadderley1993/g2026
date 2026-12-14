using System.Collections.Generic;

namespace Gerald.Config
{
    /// <summary>
    /// Sanity checks on parsed balance data. JsonUtility silently leaves a missing
    /// key at 0, so this catches the values the game can't run without. Runs once
    /// at load; allocations here don't matter.
    /// </summary>
    public static class BalanceValidator
    {
        /// <summary>JsonUtility can leave nested blocks null in some cases; replace with empty blocks.</summary>
        public static void FillNullBlocks(BalanceData d)
        {
            if (d.configVersion == null) d.configVersion = "";
            if (d.player == null) d.player = new PlayerConfig();
            if (d.health == null) d.health = new HealthConfig();
            if (d.hit == null) d.hit = new HitConfig();
            if (d.mob == null) d.mob = new MobConfig();
            if (d.mob.mash == null) d.mob.mash = new MashConfig();
            if (d.peels == null) d.peels = new PeelsConfig();
            if (d.espresso == null) d.espresso = new EspressoConfig();
            if (d.inventory == null) d.inventory = new InventoryConfig();
            if (d.inventory.items == null) d.inventory.items = new InventoryItemDef[0];
            if (d.lid == null) d.lid = new LidConfig();
            if (d.obstacles == null) d.obstacles = new ObstacleDef[0];
            if (d.pigeon == null) d.pigeon = new PigeonConfig();
            if (d.fairness == null) d.fairness = new FairnessConfig();
            if (d.fairness.minGapTimeTable == null) d.fairness.minGapTimeTable = new PairGapTable[0];
            if (d.spawn == null) d.spawn = new SpawnConfig();
            if (d.chunks == null) d.chunks = new ChunkDef[0];
            if (d.endless == null) d.endless = new EndlessConfig();
            if (d.endless.curves == null) d.endless.curves = new EndlessCurves();
            if (d.endless.sections == null) d.endless.sections = new SectionDef[0];
            if (d.endless.miniBoss == null) d.endless.miniBoss = new MiniBossConfig();
            var c = d.endless.curves;
            if (c.speed == null) c.speed = new CurveData();
            if (c.reactionTime == null) c.reactionTime = new CurveData();
            if (c.mobRegrowRate == null) c.mobRegrowRate = new CurveData();
            if (c.postHitInvulnTime == null) c.postHitInvulnTime = new CurveData();
            if (c.postHitRecoveryTime == null) c.postHitRecoveryTime = new CurveData();
            if (c.pigeonTrackingTime == null) c.pigeonTrackingTime = new CurveData();
            if (c.mashTapsRequired == null) c.mashTapsRequired = new CurveData();
            if (c.mashTimeLimit == null) c.mashTimeLimit = new CurveData();
            if (c.mashMaxTapGap == null) c.mashMaxTapGap = new CurveData();
            if (d.pickups == null) d.pickups = new PickupsConfig();
            if (d.pickups.items == null) d.pickups.items = new PickupDef[0];
            for (int i = 0; i < d.inventory.items.Length; i++)
                if (d.inventory.items[i] != null && string.IsNullOrEmpty(d.inventory.items[i].kind))
                    d.inventory.items[i].kind = BalanceDefaults.DefaultItemKind(d.inventory.items[i].id);
            if (d.secondChance == null) d.secondChance = new SecondChanceConfig();
            if (d.score == null) d.score = new ScoreConfig();
            if (d.seed == null) d.seed = new SeedConfig();
            if (d.tutorial == null) d.tutorial = new TutorialConfig();
            if (d.debug == null) d.debug = new DebugConfig();
            if (d.scenery == null) d.scenery = new SceneryConfig();
            if (d.scenery.timeOfDayStartsM == null || d.scenery.timeOfDayStartsM.Length == 0)
                d.scenery.timeOfDayStartsM = new[] { 0f, 3000f, 5500f };
            if (d.camera == null) d.camera = new CameraConfig();
            if (d.parallax == null) d.parallax = new ParallaxConfig();
            if (d.parallax.bandSpeedFactors == null || d.parallax.bandSpeedFactors.Length == 0)
                d.parallax.bandSpeedFactors = BalanceDefaults.NewParallaxBandSpeedFactors();
        }

        public static void Validate(BalanceData d, List<string> errors)
        {
            var p = d.player;
            Positive(p.gravity, "player.gravity", errors);
            Positive(p.jumpHeight, "player.jumpHeight", errors);
            Positive(p.doubleJumpHeight, "player.doubleJumpHeight", errors);
            Positive(p.fastDropSpeed, "player.fastDropSpeed", errors);
            Positive(p.slideDuration, "player.slideDuration", errors);
            Positive(p.colliderWidth, "player.colliderWidth", errors);
            Positive(p.colliderHeight, "player.colliderHeight", errors);
            Positive(p.slideColliderHeight, "player.slideColliderHeight", errors);
            Positive(p.swipeDownMinPixels, "player.swipeDownMinPixels", errors);
            Positive(p.swipeMaxTime, "player.swipeMaxTime", errors);
            if (p.screenXFraction <= 0f || p.screenXFraction >= 1f)
                errors.Add("player.screenXFraction must be between 0 and 1 (is " + p.screenXFraction + ").");

            Positive(d.fairness.visibleAheadM, "fairness.visibleAheadM", errors);

            // Step 3-5 values the run loop can't work without.
            Positive(d.health.maxBananas, "health.maxBananas", errors);
            Positive(d.health.startBananas, "health.startBananas", errors);
            if (d.health.mashEscapeMinBananasAtCatch < 1)
                errors.Add("health.mashEscapeMinBananasAtCatch must be at least 1 (is " + d.health.mashEscapeMinBananasAtCatch + ").");
            if (d.health.bananasAfterEscape < 1 || d.health.bananasAfterEscape > d.health.maxBananas)
                errors.Add("health.bananasAfterEscape must be 1..maxBananas (is " + d.health.bananasAfterEscape + ").");
            Positive(d.mob.maxGap, "mob.maxGap", errors);
            Positive(d.mob.mash.timeLimit, "mob.mash.timeLimit", errors);
            Positive(d.espresso.duration, "espresso.duration", errors);
            Positive(d.inventory.slotCount, "inventory.slotCount", errors);
            Positive(d.lid.throwsPerLid, "lid.throwsPerLid", errors);
            Positive(d.lid.outSpeed, "lid.outSpeed", errors);
            Positive(d.lid.returnSpeed, "lid.returnSpeed", errors);
            Positive(d.lid.rangeM, "lid.rangeM", errors);
            Positive(d.pigeon.flightSpeed, "pigeon.flightSpeed", errors);
            if (d.pigeon.maxHeight < d.pigeon.minHeight) errors.Add("pigeon.maxHeight must be >= pigeon.minHeight.");

            var curves = d.endless.curves;
            CurveOk(curves.speed, "endless.curves.speed", true, errors);
            CurveOk(curves.reactionTime, "endless.curves.reactionTime", false, errors);
            CurveOk(curves.mobRegrowRate, "endless.curves.mobRegrowRate", false, errors);
            CurveOk(curves.postHitInvulnTime, "endless.curves.postHitInvulnTime", false, errors);
            CurveOk(curves.postHitRecoveryTime, "endless.curves.postHitRecoveryTime", false, errors);
            CurveOk(curves.pigeonTrackingTime, "endless.curves.pigeonTrackingTime", false, errors);
            CurveOk(curves.mashTapsRequired, "endless.curves.mashTapsRequired", false, errors);

            if (d.obstacles.Length == 0) errors.Add("balance.json has no obstacles.");
            for (int i = 0; i < d.obstacles.Length; i++)
            {
                var o = d.obstacles[i];
                if (o == null) { errors.Add("obstacles[" + i + "] is null."); continue; }
                if (string.IsNullOrEmpty(o.id)) errors.Add("obstacles[" + i + "] has no id.");
                if (!ObstacleActions.TryParse(o.action, out _))
                    errors.Add("obstacle '" + o.id + "' has unknown action '" + o.action + "'.");
                Positive(o.widthM, "obstacle '" + o.id + "'.widthM", errors);
                if (o.topM <= o.bottomM) errors.Add("obstacle '" + o.id + "' topM must be above bottomM.");
            }

            if (d.chunks.Length == 0) errors.Add("balance.json has no chunks.");
            for (int i = 0; i < d.chunks.Length; i++)
            {
                var c = d.chunks[i];
                if (c == null) { errors.Add("chunks[" + i + "] is null."); continue; }
                if (!ChunkTiers.TryParse(c.tier, out _))
                    errors.Add("chunk '" + c.id + "' has unknown tier '" + c.tier + "'.");
                if (c.obstacles == null) { c.obstacles = new ChunkObstacle[0]; continue; }
                for (int j = 0; j < c.obstacles.Length; j++)
                    if (d.FindObstacle(c.obstacles[j].obstacleId) == null)
                        errors.Add("chunk '" + c.id + "' uses unknown obstacle '" + c.obstacles[j].obstacleId + "'.");
            }

            var sections = d.endless.sections;
            if (sections.Length == 0) errors.Add("endless.sections is empty.");
            for (int i = 0; i < sections.Length; i++)
            {
                var s = sections[i];
                if (s.allowedObstacles == null) s.allowedObstacles = new string[0];
                if (i > 0 && s.startM < sections[i - 1].startM)
                    errors.Add("endless.sections must be sorted by startM ('" + s.id + "').");
                if (s.seamGapMax < s.seamGapMin)
                    errors.Add("section '" + s.id + "' seamGapMax < seamGapMin.");
                Positive(s.gapScale, "section '" + s.id + "'.gapScale", errors);
            }
            if (sections.Length > 0 && !sections[sections.Length - 1].openEnded)
                errors.Add("the last endless section should be openEnded.");

            for (int i = 0; i < d.fairness.minGapTimeTable.Length; i++)
                if (!Curve.IsSorted(d.fairness.minGapTimeTable[i].points))
                    errors.Add("fairness.minGapTimeTable[" + i + "] points must be sorted by speed.");
        }

        private static void Positive(float v, string key, List<string> errors)
        {
            if (!(v > 0f)) errors.Add(key + " is missing or not positive (is " + v + ").");
        }

        private static void CurveOk(CurveData c, string key, bool required, List<string> errors)
        {
            if (c.points == null) c.points = new CurvePoint[0];
            if (c.points.Length == 0)
            {
                if (required) errors.Add(key + " has no points.");
                return;
            }
            if (!Curve.IsSorted(c.points)) errors.Add(key + " points must be sorted by distance.");
        }
    }
}
