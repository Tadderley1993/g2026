using System;
using Gerald.Rules;
using UnityEngine;

namespace Gerald.World
{
    /// <summary>
    /// Far background art and settings for one area (first: Brooklyn). Made by Gerald > Build
    /// Brooklyn Scene, which fills in the pictures by file name and keeps any numbers changed
    /// here. Distances are run metres; heights are metres above the ground.
    /// </summary>
    [CreateAssetMenu(menuName = "Gerald/Far Background Set", fileName = "FarBackgroundSet")]
    public sealed class FarBackgroundSet : ScriptableObject
    {
        /// <summary>The rooftop pictures are solid wall up to about this height.</summary>
        public const float MaxRaiseM = 1.15f;

        /// <summary>One picture in its three lightings. All three have the same size and outline.</summary>
        [Serializable]
        public sealed class DaySprite
        {
            public Sprite dawn, sunrise, morning;
            public Sprite Get(int time) => time <= 0 ? dawn : time == 1 ? sunrise : morning;
            public bool Complete => dawn != null && sunrise != null && morning != null;
        }

        [Header("Pictures (filled in by the builder)")]
        public DaySprite sky = new DaySprite();
        public Sprite stars;
        public DaySprite[] puffyClouds = new DaySprite[0];
        public DaySprite[] wispyClouds = new DaySprite[0];
        public DaySprite[] skylines = new DaySprite[0];
        public DaySprite bridge = new DaySprite();
        public DaySprite[] rooftops = new DaySprite[0];
        public Material fadeMaterial;

        [Header("Slow light changes (run metres)")]
        public float dawnEndsM = 50f;
        public float sunriseFullM = 300f;
        public float morningFullM = 550f;

        [Header("Speed: fraction of run speed (lower = looks farther away)")]
        public float skylineSpeed = 0.10f;
        public float bridgeSpeed = 0.14f;
        public float rooftopSpeed = 0.25f;
        [Tooltip("One speed for every cloud. Rows with their own speeds slide past each other, and clouds slower " +
                 "than the skyline seem to drift backwards, so keep this at or above the skyline speed.")]
        public float cloudSpeed = 0.12f;

        [Header("Position (metres above the ground)")]
        [Tooltip("Lifts the rooftops, bridge and skyline together, so they show above the street buildings. " +
                 "The rooftops' walls carry on down to fill the space. Can be changed while playing.")]
        [Range(0f, MaxRaiseM)] public float raiseM = 0f;
        public float rooftopBaseY = 0.4f;
        [Tooltip("Skyline and bridge. The rooftops hide the river and the road deck.")]
        public float skylineBaseY = 0.9f;
        [Tooltip("Run distance where the bridge tower is in the middle of the screen. It appears once.")]
        public float bridgeAtM = 330f;

        [Header("Cloud rows, back to front")]
        public CloudLaneSettings[] wispyLanes =
        {
            new CloudLaneSettings { name = "Wisps near the horizon", shapes = new[] { 0, 1, 2, 3, 4, 5, 6 }, minSize = 0.45f, maxSize = 0.7f,
                opacity = 0.7f, minBaseY = 3.4f, maxBaseY = 4.1f, minGap = 2f, maxGap = 8f, noRepeat = 4 },
            new CloudLaneSettings { name = "High wisps", shapes = new[] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9 }, minSize = 0.55f, maxSize = 0.85f,
                opacity = 0.9f, minBaseY = 5.5f, maxBaseY = 6.4f, minGap = 2.5f, maxGap = 8f, noRepeat = 4 },
        };
        public CloudLaneSettings[] puffyLanes =
        {
            new CloudLaneSettings { name = "Small distant clouds", shapes = new[] { 0, 1, 3, 4, 6, 9 }, minSize = 0.35f, maxSize = 0.55f,
                opacity = 0.7f, minBaseY = 3.3f, maxBaseY = 4.1f, minGap = 1.5f, maxGap = 7f, noRepeat = 3 },
            new CloudLaneSettings { name = "Near clouds", shapes = new[] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9 }, minSize = 0.7f, maxSize = 1.05f,
                opacity = 1f, minBaseY = 4.3f, maxBaseY = 5.5f, minGap = 1.2f, maxGap = 6f, noRepeat = 4, lookAlikes = new[] { 2, 8 } },
        };

        public bool HasArt => sky != null && sky.Complete && skylines.Length > 0 && rooftops.Length > 0;
    }
}
