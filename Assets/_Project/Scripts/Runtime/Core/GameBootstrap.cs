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
#if UNITY_EDITOR
            // In the editor, sync to the monitor so the Game view and Device
            // Simulator don't tear (a laptop screen may run at 59 Hz, not 60).
            QualitySettings.vSyncCount = 1;
            Application.targetFrameRate = -1;
#elif UNITY_WEBGL
            // In a browser, let the page's own refresh timing set the pace.
            // Forcing a frame rate here fights the browser and stutters.
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = -1;
#else
            // Phones default to 30 fps; a runner needs 60 to feel smooth.
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = TargetFrameRate;
#endif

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
