namespace Gerald.Config
{
    /// <summary>What the player must do to clear an obstacle (balance.json "action").</summary>
    public enum ObstacleAction
    {
        Jump,
        Slide,
    }

    /// <summary>Chunk difficulty tier (balance.json "tier").</summary>
    public enum ChunkTier
    {
        Easy,
        Medium,
        Hard,
        Breather,
    }

    public static class ObstacleActions
    {
        /// <summary>Parses "jump" / "slide". Setup-time only.</summary>
        public static bool TryParse(string s, out ObstacleAction action)
        {
            switch (s)
            {
                case "jump": action = ObstacleAction.Jump; return true;
                case "slide": action = ObstacleAction.Slide; return true;
                default: action = ObstacleAction.Jump; return false;
            }
        }
    }

    public static class ChunkTiers
    {
        public const int Count = 4;

        /// <summary>Parses "easy" / "medium" / "hard" / "breather". Setup-time only.</summary>
        public static bool TryParse(string s, out ChunkTier tier)
        {
            switch (s)
            {
                case "easy": tier = ChunkTier.Easy; return true;
                case "medium": tier = ChunkTier.Medium; return true;
                case "hard": tier = ChunkTier.Hard; return true;
                case "breather": tier = ChunkTier.Breather; return true;
                default: tier = ChunkTier.Easy; return false;
            }
        }

        /// <summary>The section's weight for a tier.</summary>
        public static float Weight(SectionDef s, ChunkTier tier)
        {
            switch (tier)
            {
                case ChunkTier.Easy: return s.weightEasy;
                case ChunkTier.Medium: return s.weightMedium;
                case ChunkTier.Hard: return s.weightHard;
                default: return s.weightBreather;
            }
        }
    }
}
