using UnityEngine;

namespace Gerald.Core
{
    /// <summary>
    /// Runs once when the game starts, before any scene loads.
    /// Holds phone-wide settings that should be true in every scene.
    /// </summary>
    public static class GameBootstrap
    {
        public const int TargetFrameRate = 60;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Init()
        {
            // Phones default to 30 fps; a runner needs 60 to feel smooth.
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = TargetFrameRate;

            // Don't let the screen dim mid-run.
            Screen.sleepTimeout = SleepTimeout.NeverSleep;

            // Landscape only, either way round. Mirrors the Player Settings
            // so it also holds when testing through Unity Remote.
            Screen.autorotateToPortrait = false;
            Screen.autorotateToPortraitUpsideDown = false;
            Screen.autorotateToLandscapeLeft = true;
            Screen.autorotateToLandscapeRight = true;
            Screen.orientation = ScreenOrientation.AutoRotation;
        }
    }
}
