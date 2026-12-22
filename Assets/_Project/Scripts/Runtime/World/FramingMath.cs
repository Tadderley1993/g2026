using UnityEngine;

namespace Gerald.World
{
    /// <summary>
    /// Camera framing maths (pure, testable). World convention: Gerald's feet are at
    /// (0, 0) and the ground top is y = 0.
    ///
    /// Fairness needs at least visibleAheadM of road between Gerald's front edge and
    /// the right screen edge, on the narrowest supported aspect (referenceAspect, 16:9).
    /// Gerald's centre sits at screenXFraction of the screen width from the left.
    ///   width W:  W (1 - f) - colliderWidth / 2 = visibleAheadM
    ///   ortho half-height = W / aspect / 2
    /// Wider screens keep that height and simply see more road. Narrower screens
    /// (iPad 4:3) zoom out so they still see visibleAheadM.
    /// zoomOut above 1 shows that much more in every direction (1.25 = 25% more road).
    /// </summary>
    public static class FramingMath
    {
        public struct Result
        {
            public float OrthoSize;      // half-height, metres
            public float Width;          // full visible width, metres
            public Vector2 CameraPos;    // x, y of the camera
            public float AheadOfCentre;  // Gerald centre to right edge
            public float BehindCentre;   // Gerald centre to left edge
            public float VisibleAhead;   // Gerald front edge to right edge
        }

        public static Result Compute(float visibleAheadM, float colliderWidth, float screenXFraction,
                                     float referenceAspect, float aspect, float groundScreenYFraction,
                                     float zoomOut = 1f)
        {
            float f = Mathf.Clamp(screenXFraction, 0.01f, 0.99f);
            float a = aspect > 0f ? aspect : referenceAspect;
            float designAspect = Mathf.Min(a, referenceAspect);

            float neededWidth = (visibleAheadM + colliderWidth * 0.5f) / (1f - f) * Mathf.Max(1f, zoomOut);
            float ortho = neededWidth / designAspect * 0.5f;

            float width = 2f * ortho * a;
            float g = Mathf.Clamp01(groundScreenYFraction);

            Result r;
            r.OrthoSize = ortho;
            r.Width = width;
            // Gerald centre (x = 0) at fraction f from the left edge.
            r.CameraPos = new Vector2(width * (0.5f - f), ortho * (1f - 2f * g));
            r.AheadOfCentre = width * (1f - f);
            r.BehindCentre = width * f;
            r.VisibleAhead = r.AheadOfCentre - colliderWidth * 0.5f;
            return r;
        }
    }
}
