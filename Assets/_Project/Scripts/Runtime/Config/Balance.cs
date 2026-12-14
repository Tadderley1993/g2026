using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace Gerald.Config
{
    /// <summary>
    /// Loads config/balance.json once and hands out the parsed data.
    ///
    /// Where the file comes from:
    /// - config/balance.json (repo root) is the master, owned by the algorithm-designer.
    /// - Gerald.EditorTools.BalanceSync copies it to Assets/_Project/Resources/balance.json
    ///   before entering Play and before every build.
    /// - At runtime it's loaded as a TextAsset with Resources.Load("balance"). That is
    ///   synchronous and works the same in the Editor, iOS, Android and WebGL (browser),
    ///   unlike File.ReadAllText on StreamingAssets, which fails on Android and WebGL.
    /// </summary>
    public static class Balance
    {
        public const string FileName = "balance.json";

        private static BalanceData _data;

        /// <summary>The loaded balance. Loads on first access.</summary>
        public static BalanceData Data
        {
            get
            {
                if (_data == null) Load();
                return _data;
            }
        }

        public static bool IsLoaded => _data != null;

        /// <summary>Resources path (no extension) of the generated copy.</summary>
        public const string ResourceName = "balance";

        public static string RuntimePath => "Resources/" + FileName;

        // Domain reload can be off (Enter Play Mode Options); reset statics each play.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => _data = null;

        /// <summary>Reads and parses the runtime copy, logging warnings and errors once.</summary>
        public static void Load()
        {
            string path = RuntimePath;
            string json = null;
            var asset = Resources.Load<TextAsset>(ResourceName);
            if (asset != null)
            {
                json = asset.text;
                Resources.UnloadAsset(asset);
            }

            if (json == null)
            {
                Debug.LogError("[Balance] " + path + " not found. In the Editor run 'Gerald > Sync Balance Now' " +
                               "(it also runs automatically before Play and builds). Using empty values.");
                json = "{}";
            }

            var warnings = new List<string>();
            var errors = new List<string>();
            _data = Parse(json, warnings, errors);

            for (int i = 0; i < warnings.Count; i++) Debug.LogWarning("[Balance] " + warnings[i]);
            for (int i = 0; i < errors.Count; i++) Debug.LogError("[Balance] " + errors[i]);
            Debug.Log(Summary(_data));
        }

        /// <summary>
        /// Pure parse: JSON text to BalanceData, plus placeholder warnings and
        /// validation errors. Used by Load, by the editor sync check and by tests.
        /// </summary>
        public static BalanceData Parse(string json, List<string> warnings, List<string> errors)
        {
            BalanceData data = null;
            try
            {
                data = JsonUtility.FromJson<BalanceData>(json);
            }
            catch (System.ArgumentException e)
            {
                errors?.Add("balance.json is not valid JSON: " + e.Message);
            }
            if (data == null) data = new BalanceData();

            BalanceValidator.FillNullBlocks(data);
            if (warnings != null) BalanceDefaults.ReportMissingPlaceholders(json, warnings);
            if (errors != null) BalanceValidator.Validate(data, errors);
            return data;
        }

        /// <summary>Replace the loaded data (tests, future live-edit debug panel).</summary>
        public static void Override(BalanceData data) => _data = data;

        /// <summary>One-line summary logged at boot so a Play session shows what was loaded.</summary>
        public static string Summary(BalanceData d)
        {
            var sb = new StringBuilder(256);
            sb.Append("[Balance] Loaded config ").Append(d.configVersion)
              .Append(" (schema ").Append(d.schemaVersion).Append("): gravity ").Append(d.player.gravity)
              .Append(", jump ").Append(d.player.jumpHeight).Append("/").Append(d.player.doubleJumpHeight)
              .Append(" m, speed at 0 m ").Append(d.endless.curves.speed.Evaluate(0f))
              .Append(" m/s, ").Append(d.obstacles.Length).Append(" obstacles, ")
              .Append(d.chunks.Length).Append(" chunks, ")
              .Append(d.endless.sections.Length).Append(" sections, visibleAheadM ")
              .Append(d.fairness.visibleAheadM)
              .Append(", mash escape at >= ").Append(d.health.mashEscapeMinBananasAtCatch)
              .Append(" bananas (leaves ").Append(d.health.bananasAfterEscape).Append(")");
            return sb.ToString();
        }
    }
}
