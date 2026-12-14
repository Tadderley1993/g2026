using System.Collections.Generic;
using Gerald.World;
using UnityEditor;
using UnityEngine;

namespace Gerald.EditorTools
{
    /// <summary>
    /// Gerald > Build Endless Kit: fills Assets/_Project/Art/EndlessKit.asset from the sprites in
    /// Art/Sprites/Endless/&lt;Morning|Golden|Night&gt;/ by file name (see docs/art/endless-kit-side-on.md).
    /// Safe to run again after adding art; heights you changed on the asset are kept.
    /// </summary>
    public static class EndlessKitBuilder
    {
        public const string KitPath = "Assets/_Project/Art/EndlessKit.asset";
        private static readonly string[] TimeFolders = { "Morning", "Golden", "Night" };
        private static readonly string[] BuildingNames = { "brick", "ochre", "rowhouse", "cornershop" };

        [MenuItem("Gerald/Build Endless Kit", priority = 20)]
        public static void BuildMenu()
        {
            EndlessKit kit = Build();
            Selection.activeObject = kit;
            Debug.Log("[Gerald] Endless kit built: " + Describe(kit));
        }

        public static EndlessKit Build()
        {
            ReimportIfNeeded();
            var kit = AssetDatabase.LoadAssetAtPath<EndlessKit>(KitPath);
            bool isNew = kit == null;
            if (isNew) kit = ScriptableObject.CreateInstance<EndlessKit>();

            var sets = new List<EndlessKit.TimeSet>();
            foreach (string folder in TimeFolders)
            {
                string dir = EndlessArtImporter.Folder + folder;
                string t = folder.ToLowerInvariant();
                var set = new EndlessKit.TimeSet { name = folder };
                set.sky = Load(dir, "bg_endless_sky_" + t);
                set.skyline = Load(dir, "bg_endless_skyline_" + t);
                set.sidewalk = Load(dir, "fg_endless_sidewalk_" + t);
                set.alley = Load(dir, "bg_endless_alley_" + t);
                set.crossing = Load(dir, "bg_endless_crossing_" + t);
                var b = new List<Sprite>();
                foreach (string n in BuildingNames)
                {
                    Sprite s = Load(dir, "bldg_endless_mid_" + n + "_a_" + t);
                    if (s != null) b.Add(s);
                }
                set.buildings = b.ToArray();
                var tr = new List<Sprite>();
                Sprite station = Load(dir, "bg_endless_underpass_" + t);
                Sprite viaduct = Load(dir, "bldg_endless_mid_viaduct_a_" + t);
                if (station != null) tr.Add(station);
                if (viaduct != null) tr.Add(viaduct);
                set.transitions = tr.ToArray();
                sets.Add(set);
            }
            kit.times = sets.ToArray();

            if (isNew) AssetDatabase.CreateAsset(kit, KitPath);
            EditorUtility.SetDirty(kit);
            AssetDatabase.SaveAssets();
            return kit;
        }

        /// <summary>Art pulled before the importer script compiled comes in as plain textures; fix those.</summary>
        private static void ReimportIfNeeded()
        {
            string root = EndlessArtImporter.Folder.TrimEnd('/');
            if (!AssetDatabase.IsValidFolder(root)) return;
            foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", new[] { root }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                var ti = AssetImporter.GetAtPath(path) as TextureImporter;
                if (ti == null) continue;
                var st = new TextureImporterSettings();
                ti.ReadTextureSettings(st);
                if (ti.textureType != TextureImporterType.Sprite || st.spriteAlignment != (int)SpriteAlignment.BottomCenter)
                    AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            }
        }

        private static Sprite Load(string dir, string name)
        {
            return AssetDatabase.LoadAssetAtPath<Sprite>(dir + "/" + name + ".png");
        }

        private static string Describe(EndlessKit kit)
        {
            var parts = new List<string>();
            foreach (EndlessKit.TimeSet s in kit.times)
            {
                int n = (s.sky ? 1 : 0) + (s.skyline ? 1 : 0) + (s.sidewalk ? 1 : 0) + (s.alley ? 1 : 0) +
                        (s.crossing ? 1 : 0) + s.buildings.Length + s.transitions.Length;
                parts.Add(s.name + " " + n + "/11");
            }
            return string.Join(", ", parts);
        }
    }
}
