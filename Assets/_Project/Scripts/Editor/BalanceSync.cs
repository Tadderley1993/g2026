using System.Collections.Generic;
using System.IO;
using Gerald.Config;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Gerald.EditorTools
{
    /// <summary>
    /// Keeps Assets/_Project/Resources/balance.json (loaded as a TextAsset) in step with the master
    /// config/balance.json (repo root, owned by the algorithm-designer).
    /// Runs automatically before entering Play and before every build; also
    /// available as Gerald > Sync Balance Now. Copies only when the bytes differ.
    /// The Resources copy is generated (and gitignored): edit config/balance.json, never the copy.
    /// </summary>
    [InitializeOnLoad]
    public static class BalanceSync
    {
        public const string DestAssetPath = "Assets/_Project/Resources/" + Balance.FileName;

        public static string SourcePath =>
            Path.GetFullPath(Path.Combine(Application.dataPath, "..", "config", Balance.FileName));

        static BalanceSync()
        {
            EditorApplication.playModeStateChanged += state =>
            {
                if (state == PlayModeStateChange.ExitingEditMode) Sync(false);
            };
        }

        [MenuItem("Gerald/Sync Balance Now", priority = 20)]
        private static void SyncMenu()
        {
            if (Sync(false)) Debug.Log("[BalanceSync] " + DestAssetPath + " is up to date.");
        }

        /// <summary>Copies the master if it changed and checks it parses. Returns false on failure.</summary>
        public static bool Sync(bool forBuild)
        {
            string src = SourcePath;
            if (!File.Exists(src))
            {
                string msg = "[BalanceSync] Master config not found at " + src;
                if (forBuild) throw new BuildFailedException(msg);
                Debug.LogError(msg);
                return false;
            }

            byte[] bytes = File.ReadAllBytes(src);
            string destFull = Path.GetFullPath(Path.Combine(Application.dataPath, "..", DestAssetPath));
            bool same = File.Exists(destFull) && BytesEqual(bytes, File.ReadAllBytes(destFull));
            if (!same)
            {
                Directory.CreateDirectory(Path.GetDirectoryName(destFull));
                File.WriteAllBytes(destFull, bytes);
                AssetDatabase.ImportAsset(DestAssetPath);
                Debug.Log("[BalanceSync] Copied config/balance.json to " + DestAssetPath);
            }

            // Parse check, so a broken JSON fails the build instead of the phone.
            var warnings = new List<string>();
            var errors = new List<string>();
            Balance.Parse(File.ReadAllText(src), warnings, errors);
            if (!same) for (int i = 0; i < warnings.Count; i++) Debug.LogWarning("[BalanceSync] " + warnings[i]);
            if (errors.Count > 0)
            {
                string msg = "[BalanceSync] balance.json has " + errors.Count + " problem(s):\n" + string.Join("\n", errors);
                if (forBuild) throw new BuildFailedException(msg);
                Debug.LogError(msg);
                return false;
            }
            return true;
        }

        private static bool BytesEqual(byte[] a, byte[] b)
        {
            if (a.Length != b.Length) return false;
            for (int i = 0; i < a.Length; i++) if (a[i] != b[i]) return false;
            return true;
        }
    }

    /// <summary>Build hook: sync and validate balance.json before every player build.</summary>
    public sealed class BalanceSyncBuildStep : IPreprocessBuildWithReport
    {
        public int callbackOrder => -100;
        public void OnPreprocessBuild(BuildReport report) => BalanceSync.Sync(true);
    }
}
