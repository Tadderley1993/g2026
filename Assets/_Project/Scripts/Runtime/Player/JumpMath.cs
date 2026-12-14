using UnityEngine;

namespace Gerald.Player
{
    /// <summary>Jump formulas shared with the algorithm-designer's fairness maths (balance-notes section 2).</summary>
    public static class JumpMath
    {
        /// <summary>Take-off speed to reach a height: v0 = sqrt(2 g h).</summary>
        public static float TakeOffSpeed(float gravity, float height) =>
            gravity > 0f && height > 0f ? Mathf.Sqrt(2f * gravity * height) : 0f;

        /// <summary>Time in the air for a flat jump: 2 v0 / g.</summary>
        public static float AirTime(float gravity, float height) =>
            gravity > 0f ? 2f * TakeOffSpeed(gravity, height) / gravity : 0f;
    }
}
