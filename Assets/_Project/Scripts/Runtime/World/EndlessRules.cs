using Gerald.Config;

namespace Gerald.World
{
    /// <summary>Distance-based lookups for Endless mode. Pure and allocation-free.</summary>
    public static class EndlessRules
    {
        /// <summary>
        /// Index of the section containing distance d. Sections are sorted by startM; the
        /// last one is open-ended. Before the first section, returns 0.
        /// </summary>
        public static int SectionIndexAt(SectionDef[] sections, float d)
        {
            if (sections == null || sections.Length == 0) return -1;
            int idx = 0;
            for (int i = 0; i < sections.Length; i++)
            {
                if (d >= sections[i].startM) idx = i;
                else break;
            }
            return idx;
        }

        /// <summary>Target run speed (m/s) at distance d, from endless.curves.speed.</summary>
        public static float TargetSpeed(BalanceData b, float d) => b.endless.curves.speed.Evaluate(d);
    }
}
