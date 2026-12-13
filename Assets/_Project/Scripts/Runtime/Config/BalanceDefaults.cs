using System.Collections.Generic;

namespace Gerald.Config
{
    /// <summary>
    /// Named placeholder values for keys the code needs that are NOT in
    /// config/balance.json yet. Every entry here is FLAGGED to the
    /// algorithm-designer (owner of balance.json): add the key to the JSON
    /// and the placeholder stops being used. The loader logs a warning for
    /// each placeholder still in use.
    ///
    /// Keys that already exist in balance.json have no default here: if one
    /// goes missing, BalanceValidator reports it as an error instead.
    /// </summary>
    public static class BalanceDefaults
    {
        // ---- mob ---------------------------------------------------------
        /// <summary>
        /// mob.escapeUsesPreHitBananas. FLAG: open design question (balance-notes 14.1).
        /// true = the mash-escape check uses Gerald's bananas from before the hit that
        /// let the mob catch him, so escapes are reachable. false = bananas at the catch.
        /// </summary>
        public const bool MobEscapeUsesPreHitBananas = true;

        // ---- player ------------------------------------------------------
        /// <summary>
        /// player.jumpOnPress. FLAG: false = a tap jumps on finger-up (or once the touch
        /// is held past swipeMaxTime), so a swipe-down never triggers a jump first.
        /// true = jump on finger-down (snappier, but a swipe starts with a hop).
        /// </summary>
        public const bool PlayerJumpOnPress = false;

        // ---- endless -----------------------------------------------------
        /// <summary>endless.milestoneEveryM. FLAG: distance between DistanceMilestone events (C8 Gerald lines, sound).</summary>
        public const float EndlessMilestoneEveryM = 500f;

        // ---- camera (whole block is a placeholder) ------------------------
        /// <summary>camera.groundScreenYFraction. FLAG: ground line height as a fraction of screen height from the bottom.</summary>
        public const float CameraGroundScreenYFraction = 0.2f;

        /// <summary>camera.referenceAspect. FLAG: the narrowest aspect the fairness maths assumes (16:9). Narrower screens zoom out.</summary>
        public const float CameraReferenceAspect = 16f / 9f;

        /// <summary>camera.spawnMarginM. FLAG: obstacles are placed at least this far past the right screen edge.</summary>
        public const float CameraSpawnMarginM = 3f;

        /// <summary>camera.despawnMarginM. FLAG: obstacles return to the pool this far past the left screen edge.</summary>
        public const float CameraDespawnMarginM = 3f;

        // ---- parallax (whole block is a placeholder) ----------------------
        /// <summary>parallax.bandSpeedFactors. FLAG: background band speed as a fraction of run speed, far to near.</summary>
        public static float[] NewParallaxBandSpeedFactors() => new[] { 0.1f, 0.25f, 0.5f };

        /// <summary>
        /// JSON key names of every placeholder above. The loader searches the raw
        /// JSON text for each one (once, at boot) and warns for any not found.
        /// </summary>
        public static readonly string[] PlaceholderKeys =
        {
            "mob.escapeUsesPreHitBananas",
            "player.jumpOnPress",
            "endless.milestoneEveryM",
            "camera.groundScreenYFraction",
            "camera.referenceAspect",
            "camera.spawnMarginM",
            "camera.despawnMarginM",
            "parallax.bandSpeedFactors",
        };

        /// <summary>
        /// Adds a warning for every placeholder key whose leaf name doesn't appear in
        /// the JSON text. Leaf names are unique in balance.json v1, so a text search
        /// is enough and avoids a second JSON parser.
        /// </summary>
        public static void ReportMissingPlaceholders(string json, List<string> warnings)
        {
            for (int i = 0; i < PlaceholderKeys.Length; i++)
            {
                string path = PlaceholderKeys[i];
                string leaf = path.Substring(path.LastIndexOf('.') + 1);
                if (json == null || json.IndexOf("\"" + leaf + "\"", System.StringComparison.Ordinal) < 0)
                    warnings.Add("balance.json has no '" + path + "'; using placeholder from BalanceDefaults (flag: algorithm-designer).");
            }
        }
    }
}
