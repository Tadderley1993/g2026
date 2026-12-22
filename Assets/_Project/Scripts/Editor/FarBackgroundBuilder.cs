using System.Collections.Generic;
using Gerald.UI;
using Gerald.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Gerald.EditorTools
{
    /// <summary>
    /// Fills Assets/_Project/Art/BrooklynFar.asset from the art folder by file name, and adds the far
    /// background to a scene. Safe to run again: numbers changed on the asset are kept.
    /// Gerald > Build Brooklyn Background Preview makes a scene with only the background, which
    /// scrolls by itself through one whole level of light changes.
    /// </summary>
    public static class FarBackgroundBuilder
    {
        public const string SetPath = "Assets/_Project/Art/BrooklynFar.asset";
        public const string MaterialPath = "Assets/_Project/Art/Materials/sprite_day_fade.mat";
        public const string ShaderPath = "Assets/_Project/Art/Shaders/SpriteDayFade.shader";
        public const string PreviewScenePath = "Assets/_Project/Scenes/BrooklynBackgroundPreview.unity";
        private const int CloudCount = 10;

        [MenuItem("Gerald/Build Brooklyn Background Preview", priority = 12)]
        public static void BuildPreview()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            BalanceSync.Sync(false);
            GreyboxSceneBuilder.EnsureFolder("Assets/_Project/Scenes");
            FarBackgroundSet set = BuildSet();
            Sprite white = GreyboxSceneBuilder.EnsureWhiteSprite();

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var camGo = new GameObject("Main Camera") { tag = "MainCamera" };
            camGo.transform.position = new Vector3(0f, 0f, -10f);
            var cam = camGo.AddComponent<Camera>();
            cam.orthographic = true;
            cam.clearFlags = CameraClearFlags.SolidColor;
            var rig = camGo.AddComponent<CameraRig>();
            GreyboxSceneBuilder.Set(rig, "cam", cam);
            GreyboxSceneBuilder.Set(camGo.AddComponent<ViewToggle>(), "cameraRig", rig); // V key

            AddTo(null, null, rig, set);
            // Plain road below the rooftops, where the street will go.
            GreyboxSceneBuilder.AddSprite(null, "Road", white, new Color(0.33f, 0.34f, 0.4f), -10, new Vector2(80f, 10f), new Vector2(0f, -4.5f));

            EditorSceneManager.SaveScene(scene, PreviewScenePath);
            Debug.Log("[Gerald] Built " + PreviewScenePath + ". Press Play: one level of light changes takes about 70 seconds, then it starts again. V switches between the normal and the wide view.");
        }

        public static FarBackground AddTo(Transform parent, RunController run, CameraRig rig, FarBackgroundSet set)
        {
            var go = new GameObject("FarBackground");
            go.transform.SetParent(parent, false);
            var far = go.AddComponent<FarBackground>();
            if (run != null) GreyboxSceneBuilder.Set(far, "run", run);
            GreyboxSceneBuilder.Set(far, "cameraRig", rig);
            GreyboxSceneBuilder.Set(far, "set", set);
            return far;
        }

        public static FarBackgroundSet BuildSet()
        {
            ReimportIfNeeded();
            var set = AssetDatabase.LoadAssetAtPath<FarBackgroundSet>(SetPath);
            bool isNew = set == null;
            if (isNew) set = ScriptableObject.CreateInstance<FarBackgroundSet>();

            var missing = new List<string>();
            set.sky = Day("Sky/bg_bkn_sky", missing);
            set.stars = Load("Sky/bg_bkn_sky_stars_dawn", missing);
            set.puffyClouds = Clouds("puffy", missing);
            set.wispyClouds = Clouds("wispy", missing);
            set.skylines = new[] { Day("Skyline/bg_bkn_far_skyline_a", missing), Day("Skyline/bg_bkn_far_skyline_b2", missing) };
            set.bridge = Day("Bridge/bg_bkn_far_bridge", missing);
            set.rooftops = new[]
            {
                Day("Rooftops/bg_bkn_far_rooftops_a", missing),
                Day("Rooftops/bg_bkn_far_rooftops_b", missing),
                Day("Rooftops/bg_bkn_far_rooftops_a2", missing),
            };
            set.fadeMaterial = EnsureMaterial();
            if (missing.Count > 0)
                Debug.LogError("[Gerald] Far background pictures missing (is Git LFS pulled?): " + string.Join(", ", missing));

            if (isNew) AssetDatabase.CreateAsset(set, SetPath);
            EditorUtility.SetDirty(set);
            AssetDatabase.SaveAssets();
            return set;
        }

        private static FarBackgroundSet.DaySprite[] Clouds(string kind, List<string> missing)
        {
            var list = new FarBackgroundSet.DaySprite[CloudCount];
            for (int i = 0; i < CloudCount; i++) list[i] = Day("Clouds/bg_bkn_cloud_" + kind + "_" + (i + 1).ToString("00"), missing);
            return list;
        }

        private static FarBackgroundSet.DaySprite Day(string name, List<string> missing)
        {
            return new FarBackgroundSet.DaySprite
            {
                dawn = Load(name + "_dawn", missing),
                sunrise = Load(name + "_sunrise", missing),
                morning = Load(name + "_morning", missing),
            };
        }

        private static Sprite Load(string name, List<string> missing)
        {
            var s = AssetDatabase.LoadAssetAtPath<Sprite>(FarBackgroundImporter.Folder + name + ".png");
            if (s == null) missing.Add(name);
            return s;
        }

        private static Material EnsureMaterial()
        {
            var mat = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
            if (mat != null) return mat;
            var shader = AssetDatabase.LoadAssetAtPath<Shader>(ShaderPath);
            if (shader == null)
            {
                Debug.LogError("[Gerald] Missing shader " + ShaderPath);
                return null;
            }
            GreyboxSceneBuilder.EnsureFolder("Assets/_Project/Art/Materials");
            mat = new Material(shader) { name = "sprite_day_fade" };
            AssetDatabase.CreateAsset(mat, MaterialPath);
            return mat;
        }

        /// <summary>Art pulled before the importer script compiled comes in with default settings; fix it.</summary>
        private static void ReimportIfNeeded()
        {
            string root = FarBackgroundImporter.Folder.TrimEnd('/');
            if (!AssetDatabase.IsValidFolder(root)) return;
            foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", new[] { root }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                var ti = AssetImporter.GetAtPath(path) as TextureImporter;
                if (ti != null && (ti.textureType != TextureImporterType.Sprite || ti.spritePixelsPerUnit != FarBackgroundImporter.PixelsPerUnit))
                    AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            }
        }
    }
}
