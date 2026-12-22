using System;

// Plain serializable mirror of config/balance.json (owner: algorithm-designer).
// Field names match the JSON keys exactly, because JsonUtility maps by name.
// Keys starting with "_" are documentation and are not mirrored here.
// Blocks we don't read yet (chapters, bosses, economy) are left out on purpose;
// JsonUtility ignores keys it has no field for.
//
// Missing keys: JsonUtility leaves a field at its initial value when the key is
// absent. Keys that are NOT in balance.json yet are initialised from
// BalanceDefaults (flagged placeholders). Keys that ARE in v1 are checked by
// BalanceValidator after parsing.
namespace Gerald.Config
{
    [Serializable]
    public class BalanceData
    {
        public int schemaVersion;
        public string configVersion = "";
        public PlayerConfig player = new PlayerConfig();
        public HealthConfig health = new HealthConfig();
        public HitConfig hit = new HitConfig();
        public MobConfig mob = new MobConfig();
        public PeelsConfig peels = new PeelsConfig();
        public EspressoConfig espresso = new EspressoConfig();
        public InventoryConfig inventory = new InventoryConfig();
        public LidConfig lid = new LidConfig();
        public ObstacleDef[] obstacles = new ObstacleDef[0];
        public PigeonConfig pigeon = new PigeonConfig();
        public FairnessConfig fairness = new FairnessConfig();
        public SpawnConfig spawn = new SpawnConfig();
        public ChunkDef[] chunks = new ChunkDef[0];
        public EndlessConfig endless = new EndlessConfig();
        public PickupsConfig pickups = new PickupsConfig();
        public SecondChanceConfig secondChance = new SecondChanceConfig();
        public ScoreConfig score = new ScoreConfig();
        public SeedConfig seed = new SeedConfig();
        public TutorialConfig tutorial = new TutorialConfig();
        public DebugConfig debug = new DebugConfig();
        public SceneryConfig scenery = new SceneryConfig();

        // Placeholder blocks (not in balance.json v1). See BalanceDefaults.
        public CameraConfig camera = new CameraConfig();
        public ParallaxConfig parallax = new ParallaxConfig();

        /// <summary>Linear search by id. Call at setup time, not per frame.</summary>
        public ObstacleDef FindObstacle(string id)
        {
            for (int i = 0; i < obstacles.Length; i++)
                if (obstacles[i] != null && obstacles[i].id == id) return obstacles[i];
            return null;
        }
    }

    [Serializable]
    public class PlayerConfig
    {
        public float gravity;
        public float jumpHeight;
        public float doubleJumpHeight;
        public float fastDropSpeed;
        public float coyoteTime;
        public float jumpBufferTime;
        public float slideDuration;
        public float slideEnterTime;
        public float colliderWidth;
        public float colliderHeight;
        public float slideColliderHeight;
        public float swipeDownMinPixels;
        public float swipeMaxTime;
        public float screenXFraction;

        // PLACEHOLDER (not in balance.json v1): see BalanceDefaults.PlayerJumpOnPress.
        public bool jumpOnPress = BalanceDefaults.PlayerJumpOnPress;
    }

    [Serializable]
    public class HealthConfig
    {
        public int maxBananas;
        public int startBananas;
        public int obstacleDamage;
        /// <summary>RETIRED: the catch no longer deducts bananas (decisions log, "Mob catch escape"). Not read by code.</summary>
        public int mobCatchDamage;
        /// <summary>RETIRED: replaced by mashEscapeMinBananasAtCatch. Not read by code.</summary>
        public int mashEscapeMinBananas;
        public int bananaPickupHeal;
        public int bananaPickupPeels;
        public int bananaPickupCurrency;

        /// <summary>A catch with at least this many bananas at the moment of the catch gets the button-mash; fewer = game over.</summary>
        public int mashEscapeMinBananasAtCatch = BalanceDefaults.HealthMashEscapeMinBananasAtCatch;
        /// <summary>Bananas Gerald has after a successful mash escape.</summary>
        public int bananasAfterEscape = BalanceDefaults.HealthBananasAfterEscape;
    }

    [Serializable]
    public class HitConfig
    {
        public float speedLossFrac;
        public float slowHoldTime;
        public float speedRecoveryTime;
    }

    [Serializable]
    public class MobConfig
    {
        public float startGap;
        public float maxGap;
        public float hitSurgeFrac;
        public float hitSurgeTime;
        public float catchGap;
        public float closeWarningGap;
        public float visibleOnScreenGap;
        public float escapeGap;
        public MashConfig mash = new MashConfig();
    }

    [Serializable]
    public class MashConfig
    {
        public float timeLimit;
        public float decayPerSecond;
        public float successInvulnTime;
        public int extraTapsPerEscape;
        public float timeScalePerEscape = 1f;
        public float tapGapScalePerEscape = 1f;
        public float minTimeLimit = 1f;
        public float minMaxTapGap = 0.2f;
        public float firstTapGrace = 0.75f;
        public int tutorialTapsRequired;
        public float tutorialTimeLimit;
    }

    [Serializable]
    public class PeelsConfig
    {
        public int startCount;
        public int maxCount;
        public float dropCooldown;
        public float mobSlipGapGain;
        /// <summary>How far the mob's front runs past a peel before it slips (m).</summary>
        public float mobSlipStepInM;
        public float mobSlipDuration;
        public int maxPeelsOnGround;
    }

    [Serializable]
    public class EspressoConfig
    {
        public float pauseTime;
        public float duration;
        public float speedMult;
        public float mobGapOnStart;
        public float dipSpeedMult;
        public float dipHoldTime;
        public float fastRecoveryTime;
        public float postEspressoInvulnTime;
        public float postEspressoGraceTime;
    }

    [Serializable]
    public class InventoryConfig
    {
        public int slotCount;
        public InventoryItemDef[] items = new InventoryItemDef[0];
    }

    [Serializable]
    public class InventoryItemDef
    {
        public string id = "";
        public int maxStack;
        public int overflowScore;
        public bool inFirstPlayable;
        /// <summary>PLACEHOLDER key: "throwable", "consumable" or "weapon". Empty = BalanceDefaults.DefaultItemKind(id).</summary>
        public string kind = "";
    }

    [Serializable]
    public class LidConfig
    {
        public int throwsPerLid;
        public float outSpeed;
        public float returnSpeed;
        public float rangeM;
        public float throwHeight;
        public float hitboxWidth;
        public float hitboxHeight;
        public bool canThrowWhileInFlight;
        public bool clearsProjectiles;
        public bool piercing;
        public bool autoPickup;
        public bool canDiscard;
    }

    [Serializable]
    public class ObstacleDef
    {
        public string id = "";
        /// <summary>"jump" or "slide". Parsed once into ObstacleAction by ObstacleActions.Parse.</summary>
        public string action = "";
        public float widthM;
        public float bottomM;
        public float topM;
        public float ownSpeed;
        public float warningTime;
        public bool lidClears;
        public int damage;
    }

    [Serializable]
    public class PigeonConfig
    {
        public float lockTime;
        public float flightSpeed;
        public float minHeight;
        public float maxHeight;
        public float hitboxWidth;
        public float hitboxHeight;
        public float spawnOffsetM;
        public int damage;
        public bool lidClears;
    }

    [Serializable]
    public class FairnessConfig
    {
        public float visibleAheadM;
        public float clearanceBufferM;
        public float horizontalBufferM;
        public float landingRecoveryTime;
        public float minTimingWindow;
        public float minCheckSpeed;
        public float maxCheckSpeed;
        public float pigeonClearanceTime;
        public int maxPigeonsInFlight;
        public PairGapTable[] minGapTimeTable = new PairGapTable[0];
    }

    [Serializable]
    public class PairGapTable
    {
        public string first = "";
        public string second = "";
        public SpeedPoint[] points = new SpeedPoint[0];
    }

    [Serializable]
    public class SpawnConfig
    {
        public int noRepeatWindow;
        public bool breatherAfterHard;
        public int maxHardInRow;
        public int minChunksBetweenSame;
        public float pickupMinSpacingM;
        public bool pickupsOnJumpArcs;
    }

    [Serializable]
    public class ChunkDef
    {
        public string id = "";
        /// <summary>"easy", "medium", "hard" or "breather". Parsed once into ChunkTier.</summary>
        public string tier = "";
        public float minDistanceM;
        public ChunkObstacle[] obstacles = new ChunkObstacle[0];
    }

    [Serializable]
    public class ChunkObstacle
    {
        public string obstacleId = "";
        /// <summary>Seconds between the previous obstacle's back edge and this one's front edge reaching Gerald (before gapScale).</summary>
        public float gapBefore;
    }

    [Serializable]
    public class EndlessConfig
    {
        public float startDistanceM;
        public float sectionJitterM;
        public float breatherChunkLengthTime;
        public EndlessCurves curves = new EndlessCurves();
        public SectionDef[] sections = new SectionDef[0];
        public MiniBossConfig miniBoss = new MiniBossConfig();

        // PLACEHOLDER (not in balance.json v1): see BalanceDefaults.EndlessMilestoneEveryM.
        public float milestoneEveryM = BalanceDefaults.EndlessMilestoneEveryM;
    }

    [Serializable]
    public class EndlessCurves
    {
        public CurveData speed = new CurveData();
        public CurveData reactionTime = new CurveData();
        public CurveData mobRegrowRate = new CurveData();
        public CurveData postHitInvulnTime = new CurveData();
        public CurveData postHitRecoveryTime = new CurveData();
        public CurveData pigeonTrackingTime = new CurveData();
        public CurveData mashTapsRequired = new CurveData();
        public CurveData mashTimeLimit = new CurveData();
        public CurveData mashMaxTapGap = new CurveData();
    }

    [Serializable]
    public class SectionDef
    {
        public int index;
        public string id = "";
        public float startM;
        public float endM;
        public bool openEnded;
        public float gapScale;
        public float seamGapMin;
        public float seamGapMax;
        public float weightEasy;
        public float weightMedium;
        public float weightHard;
        public float weightBreather;
        public string[] allowedObstacles = new string[0];
        public bool pigeonsEnabled;
        public float pigeonIntervalMin;
        public float pigeonIntervalMax;
        public int maxPigeonsInFlight;
        public float bananaPerKm;
        public float espressoPerKm;
        public float lidCanPerKm;

        /// <summary>True if obstacleId is in allowedObstacles. No allocation.</summary>
        public bool Allows(string obstacleId)
        {
            for (int i = 0; i < allowedObstacles.Length; i++)
                if (allowedObstacles[i] == obstacleId) return true;
            return false;
        }
    }

    [Serializable]
    public class MiniBossConfig
    {
        public bool enabled;
        public float firstAtM;
        public float everyM;
        public float durationS;
    }

    [Serializable]
    public class PickupsConfig
    {
        public PickupDef[] items = new PickupDef[0];
        public float easterEggChancePerRun;

        // PLACEHOLDERS (not in balance.json v1): greybox pickup sizes and heights. See BalanceDefaults.
        public float pickupSizeM = BalanceDefaults.PickupsPickupSizeM;
        public float bananaHeightM = BalanceDefaults.PickupsBananaHeightM;
        public float airHeightM = BalanceDefaults.PickupsAirHeightM;
        public float lidCanWidthM = BalanceDefaults.PickupsLidCanWidthM;
        public float lidCanHeightM = BalanceDefaults.PickupsLidCanHeightM;
    }

    [Serializable]
    public class PickupDef
    {
        public string id = "";
        public string placement = "";
    }

    [Serializable]
    public class SecondChanceConfig
    {
        public bool adEnabled;
        public int adMaxPerRun;
        public bool storeEnabled;
        public int priceBananas;
        public int priceGoldenBananas;
        public bool powerUpEnabled;
        public int bananasAfter;
        public float mobGapAfter;
        public float invulnAfter;
    }

    [Serializable]
    public class ScoreConfig
    {
        public float pointsPerMetre;
        public bool showScoreInFirstPlayable;
    }

    [Serializable]
    public class SeedConfig
    {
        public bool dailyEnabled;
        public string dailySalt = "";
        public string dailyDateFormat = "";
        public string hashAlgorithm = "";
    }

    [Serializable]
    public class TutorialConfig
    {
        public float speed;
        public float obstacleGapTime;
        public string mobAppearsAtStep = "";
        public TutorialStep[] steps = new TutorialStep[0];
    }

    [Serializable]
    public class TutorialStep
    {
        public string id = "";
        public int repeatsToPass;
    }

    [Serializable]
    public class DebugConfig
    {
        public bool showColliders;
        public bool showReadout;
        public bool allowLiveEdit;
        public bool godMode;
        public int forceSeed;
        public float startDistanceM;
        public bool logRuns;
        public int maxRunLogs;
    }

    /// <summary>PLACEHOLDER block (not in balance.json v1). Camera framing helpers.</summary>
    [Serializable]
    public class CameraConfig
    {
        public float groundScreenYFraction = BalanceDefaults.CameraGroundScreenYFraction;
        public float referenceAspect = BalanceDefaults.CameraReferenceAspect;
        public float spawnMarginM = BalanceDefaults.CameraSpawnMarginM;
        public float despawnMarginM = BalanceDefaults.CameraDespawnMarginM;
    }

    /// <summary>PLACEHOLDER block (not in balance.json v1). Background scroll factors, far to near.</summary>
    [Serializable]
    public class ParallaxConfig
    {
        public float[] bandSpeedFactors = BalanceDefaults.NewParallaxBandSpeedFactors();
    }

    /// <summary>
    /// Endless street scenery (2026-12-14). Distances are run metres (where Gerald is when he
    /// passes the piece), not background metres.
    /// </summary>
    [Serializable]
    public class SceneryConfig
    {
        /// <summary>Run distance where each time of day begins: morning, golden hour, night.</summary>
        public float[] timeOfDayStartsM = { 0f, 3000f, 5500f };
        /// <summary>A street crossing roughly this often.</summary>
        public float crossingEveryM = 400f;
        /// <summary>Chance that a gap between two buildings is an alley.</summary>
        public float alleyChance = 0.25f;
        /// <summary>Extra elevated-station/viaduct pieces with no time change, roughly this often (0 = only at changes).</summary>
        public float landmarkEveryM = 1500f;
        /// <summary>Seconds the sky, skyline and sidewalk take to crossfade to the next time of day.</summary>
        public float crossfadeSeconds = 1.5f;
    }
}
