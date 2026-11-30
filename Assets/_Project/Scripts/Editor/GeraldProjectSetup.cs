using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.PackageManager;
using UnityEditor.PackageManager.Requests;
using UnityEngine;

namespace Gerald.EditorTools
{
    /// <summary>
    /// One-click project settings for Gerald: landscape iPhone game, 60 fps,
    /// iOS first with Android ready later. Safe to run more than once.
    /// Menu: Gerald > Apply Project Settings
    /// </summary>
    [InitializeOnLoad]
    public static class GeraldProjectSetup
    {
        public const string ProductName = "Gerald";
        public const string CompanyName = "Tadderley";

        // Placeholder. When the Apple Developer account exists, the App ID
        // registered there must match this exactly (change it here first).
        public const string BundleId = "com.tadderley.gerald";

        public const string MinIOSVersion = "15.0";

        private static readonly string[] RequiredPackages =
        {
            "com.unity.inputsystem",
        };

        private static ListRequest _listRequest;
        private static AddAndRemoveRequest _addRequest;

        static GeraldProjectSetup()
        {
            // Offer to apply settings the first time the project opens.
            EditorApplication.delayCall += () =>
            {
                if (Application.isBatchMode || IsApplied()) return;
                if (EditorUtility.DisplayDialog(
                        "Gerald setup",
                        "Apply Gerald's project settings now?\n\n" +
                        "Landscape only, iOS bundle id, 60 fps, Unity Remote set to iPhone, Input System package.\n\n" +
                        "You can run it again any time from the Gerald menu.",
                        "Apply", "Later"))
                {
                    Apply();
                }
            };
        }

        private static bool IsApplied()
        {
            return PlayerSettings.productName == ProductName
                   && PlayerSettings.GetApplicationIdentifier(NamedBuildTarget.iOS) == BundleId
                   && !PlayerSettings.allowedAutorotateToPortrait;
        }

        [MenuItem("Gerald/Apply Project Settings", priority = 0)]
        public static void Apply()
        {
            // Identity
            PlayerSettings.productName = ProductName;
            PlayerSettings.companyName = CompanyName;
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.iOS, BundleId);
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, BundleId);
            PlayerSettings.bundleVersion = "0.1.0";
            PlayerSettings.iOS.buildNumber = "1";
            PlayerSettings.Android.bundleVersionCode = 1;

            // Landscape only, both directions
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;
            PlayerSettings.useAnimatedAutorotation = true;

            // iOS
            PlayerSettings.iOS.targetDevice = iOSTargetDevice.iPhoneAndiPad;
            PlayerSettings.iOS.targetOSVersionString = MinIOSVersion;
            PlayerSettings.iOS.requiresFullScreen = true;
            PlayerSettings.iOS.hideHomeButton = false;
            PlayerSettings.statusBarHidden = true;

            // Android (for later): IL2CPP + ARM64 is what Google Play requires
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;

            // Version-control friendly assets
            EditorSettings.serializationMode = SerializationMode.ForceText;
            VersionControlSettings.mode = "Visible Meta Files";

            // Unity Remote 5 on the iPhone 15
            EditorSettings.unityRemoteDevice = "Any iOS Device";
            EditorSettings.unityRemoteResolution = "Normal";

            AssetDatabase.SaveAssets();
            Debug.Log("[Gerald] Project settings applied.");

            EnsurePackages();
        }

        private static void EnsurePackages()
        {
            _listRequest = Client.List(offlineMode: true);
            EditorApplication.update += WaitForList;
        }

        private static void WaitForList()
        {
            if (!_listRequest.IsCompleted) return;
            EditorApplication.update -= WaitForList;

            if (_listRequest.Status != StatusCode.Success)
            {
                Debug.LogWarning("[Gerald] Could not list packages: " + _listRequest.Error?.message);
                return;
            }

            var installed = _listRequest.Result.Select(p => p.name).ToHashSet();
            var missing = RequiredPackages.Where(p => !installed.Contains(p)).ToArray();
            if (missing.Length == 0)
            {
                Debug.Log("[Gerald] Required packages already installed.");
                return;
            }

            Debug.Log("[Gerald] Installing packages: " + string.Join(", ", missing));
            _addRequest = Client.AddAndRemove(missing, null);
            EditorApplication.update += WaitForAdd;
        }

        private static void WaitForAdd()
        {
            if (!_addRequest.IsCompleted) return;
            EditorApplication.update -= WaitForAdd;

            if (_addRequest.Status == StatusCode.Success)
                Debug.Log("[Gerald] Packages installed. If Unity asks to restart for the new Input System, say Yes.");
            else
                Debug.LogWarning("[Gerald] Package install failed: " + _addRequest.Error?.message);
        }
    }
}
