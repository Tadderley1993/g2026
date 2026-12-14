using System;
using UnityEngine;

namespace Gerald.World
{
    /// <summary>
    /// The Endless street art for every time of day (0 morning, 1 golden hour, 2 night).
    /// Built by Gerald > Build Endless Kit from Assets/_Project/Art/Sprites/Endless/&lt;Time&gt;/ by file
    /// name, so new art drops in without touching code. Heights are in metres; widths follow
    /// each sprite's aspect.
    /// </summary>
    [CreateAssetMenu(menuName = "Gerald/Endless Kit", fileName = "EndlessKit")]
    public sealed class EndlessKit : ScriptableObject
    {
        [Serializable]
        public sealed class TimeSet
        {
            public string name = "";
            public Sprite sky;
            public Sprite skyline;
            public Sprite sidewalk;
            public Sprite[] buildings = new Sprite[0];
            public Sprite alley;
            public Sprite crossing;
            /// <summary>Elevated station, viaduct: pieces Gerald runs under, where time of day can change.</summary>
            public Sprite[] transitions = new Sprite[0];
        }

        public TimeSet[] times = new TimeSet[0];

        [Header("Heights in metres. Gerald is 1.6 m; a 16:9 screen shows about 6.8 m above the ground")]
        public float buildingHeightM = 5f;
        public float alleyHeightM = 5.4f;
        public float crossingHeightM = 4.4f;
        public float transitionHeightM = 4.8f;
        public float skylineHeightM = 4f;
        public float sidewalkHeightM = 2f;
        [Tooltip("How far the sidewalk sprite's walking surface sits below its top edge, as a fraction of its height.")]
        public float sidewalkSurfaceFromTop = 0.4f;
        [Tooltip("Buildings sit this far behind the kerb line (world y of their base).")]
        public float rowBaseY = 0.75f;

        public int TimeCount => times != null ? times.Length : 0;

        public TimeSet Get(int timeIndex)
        {
            if (times == null || times.Length == 0) return null;
            if (timeIndex < 0) timeIndex = 0;
            if (timeIndex >= times.Length) timeIndex = times.Length - 1;
            // Fall back to the nearest earlier time that has art (golden/night may be missing).
            for (int i = timeIndex; i >= 0; i--)
                if (times[i] != null && times[i].buildings != null && times[i].buildings.Length > 0) return times[i];
            return times[timeIndex];
        }
    }
}
