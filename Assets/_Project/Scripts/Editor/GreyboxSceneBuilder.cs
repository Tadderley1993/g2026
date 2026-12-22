using System.Collections.Generic;
using System.IO;
using Gerald.Config;
using Gerald.Controls;
using Gerald.Core;
using Gerald.DebugTools;
using Gerald.Player;
using Gerald.RunLoop;
using Gerald.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Gerald.EditorTools
{
    /// <summary>
    /// Gerald > Build Greybox Scene: creates Assets/_Project/Scenes/Endless.unity from
    /// scratch (camera, Gerald, ground, parallax bands, obstacle / pickup / pigeon spawners,
    /// lids, mob, run director, uGUI screens, input, debug tools) and puts it first in
    /// Build Settings. Idempotent: running it again overwrites the scene
    /// and reuses the generated assets, so there are never duplicates.
    ///
    /// Don't hand-edit Endless.unity: changes are lost on the next rebuild. Change this
    /// builder (or balance.json) instead.
    /// </summary>
    public static class GreyboxSceneBuilder
    {
        public const string ScenePath = "Assets/_Project/Scenes/Endless.unity";
        public const string BrooklynScenePath = "Assets/_Project/Scenes/Brooklyn.unity";
        public const string WhiteSpritePath = "Assets/_Project/Art/Sprites/greybox_white.png";
        public const string DebugMaterialPath = "Assets/_Project/Art/Materials/debug_lines.mat";

        // Sorting orders, back to front.
        private const int SortFar = -40, SortMid = -30, SortNear = -20, SortGround = -10, SortObstacle = 0,
                          SortPickup = 5, SortGerald = 10, SortMob = 12, SortProjectile = 15, SortMarker = 20;

        [MenuItem("Gerald/Build Greybox Scene", priority = 10)]
        public static void Build() => BuildScene(ScenePath, false);

        /// <summary>The same playable game in front of the Brooklyn far background (no street buildings yet).</summary>
        [MenuItem("Gerald/Build Brooklyn Scene", priority = 11)]
        public static void BuildBrooklyn() => BuildScene(BrooklynScenePath, true);

        private static void BuildScene(string scenePath, bool brooklyn)
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            BalanceSync.Sync(false);
            BalanceData b = LoadBalance();

            EnsureFolder("Assets/_Project/Scenes");
            EnsureFolder("Assets/_Project/Art/Sprites");
            EnsureFolder("Assets/_Project/Art/Materials");
            Sprite white = EnsureWhiteSprite();
            Material lineMat = EnsureDebugMaterial();

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // Framing at the 16:9 reference aspect (CameraRig re-frames at runtime for the real screen).
            FramingMath.Result frame = FramingMath.Compute(b.fairness.visibleAheadM, b.player.colliderWidth,
                b.player.screenXFraction, b.camera.referenceAspect, b.camera.referenceAspect, b.camera.groundScreenYFraction);

            // ---- Camera ----
            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            var cam = camGo.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = frame.OrthoSize;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.55f, 0.72f, 0.86f);
            cam.nearClipPlane = 0.1f;
            cam.farClipPlane = 50f;
            camGo.transform.position = new Vector3(frame.CameraPos.x, frame.CameraPos.y, -10f);
            camGo.AddComponent<AudioListener>();
            var rig = camGo.AddComponent<CameraRig>();
            Set(rig, "cam", cam);

            // ---- Ground (solid, static) ----
            var groundGo = new GameObject("Ground");
            groundGo.transform.position = new Vector3(0f, -5f, 0f);
            var groundBox = groundGo.AddComponent<BoxCollider2D>();
            groundBox.size = new Vector2(400f, 10f); // top edge at y = 0
            var ground = groundGo.AddComponent<GroundStrip>();
            Set(ground, "box", groundBox);

            // ---- Gerald ----
            var geraldGo = new GameObject("Gerald");
            geraldGo.transform.position = Vector3.zero;
            var gBox = geraldGo.AddComponent<BoxCollider2D>();
            gBox.isTrigger = true;
            gBox.size = new Vector2(b.player.colliderWidth, b.player.colliderHeight);
            gBox.offset = new Vector2(0f, b.player.colliderHeight * 0.5f);
            AddKinematicBody(geraldGo);
            var mover = geraldGo.AddComponent<KinematicMover2D>();
            Set(mover, "box", gBox);
            VisualSlot gVisual = AddVisual(geraldGo.transform, white, new Color(0.45f, 0.3f, 0.2f), SortGerald,
                gBox.size, gBox.offset);
            SetColors(gVisual, "stateTints", GeraldStateTints());
            var controller = geraldGo.AddComponent<GeraldController>();
            Set(controller, "mover", mover);
            Set(controller, "visual", gVisual);

            // ---- Input ----
            var inputGo = new GameObject("Input");
            var reader = inputGo.AddComponent<GestureReader>();
            Set(reader, "sink", controller);

            // ---- Spawner ----
            var spawnerGo = new GameObject("Spawner");
            var activeRoot = new GameObject("Active").transform;
            activeRoot.SetParent(spawnerGo.transform, false);
            var templateGo = new GameObject("ObstacleTemplate");
            templateGo.transform.SetParent(spawnerGo.transform, false);
            var tBox = templateGo.AddComponent<BoxCollider2D>();
            tBox.isTrigger = true;
            AddKinematicBody(templateGo);
            var obstacle = templateGo.AddComponent<Obstacle>();
            VisualSlot tVisual = AddVisual(templateGo.transform, white, Color.white, SortObstacle, Vector2.one, new Vector2(0.5f, 0.5f));
            Set(obstacle, "box", tBox);
            Set(obstacle, "visual", tVisual);
            templateGo.SetActive(false);

            // Delivery rider: Obstacle subclass with a bell marker for its edge warning.
            var riderGo = new GameObject("RiderTemplate");
            riderGo.transform.SetParent(spawnerGo.transform, false);
            var rBox = riderGo.AddComponent<BoxCollider2D>();
            rBox.isTrigger = true;
            AddKinematicBody(riderGo);
            var rider = riderGo.AddComponent<DeliveryRider>();
            VisualSlot rVisual = AddVisual(riderGo.transform, white, Color.white, SortObstacle, Vector2.one, new Vector2(0.5f, 0.5f));
            SpriteRenderer bell = AddSprite(riderGo.transform, "BellMarker", white, new Color(1f, 0.85f, 0.1f), SortMarker,
                new Vector2(0.5f, 0.5f), new Vector2(0f, 1.6f));
            bell.enabled = false;
            Set(rider, "box", rBox);
            Set(rider, "visual", rVisual);
            Set(rider, "bellMarker", bell);
            riderGo.SetActive(false);

            var spawner = spawnerGo.AddComponent<ChunkSpawner>();
            Set(spawner, "cameraRig", rig);
            Set(spawner, "genericTemplate", obstacle);
            Set(spawner, "activeRoot", activeRoot);
            SetTemplateOverride(spawner, "deliveryRider", rider);
            // Greybox colours that stand out from the sidewalk at every time of day: it is orange in
            // the morning and golden hour, dark maroon at night, so no orange, red, brown or near-black.
            SetTintOverrides(spawner, new[]
            {
                ("trashCanSpilled", new Color(0.1f, 0.8f, 0.9f)),
                ("trashPile", new Color(0.25f, 0.85f, 0.35f)),
                ("chalkboardSign", new Color(0.96f, 0.96f, 0.96f)),
                ("manhole", new Color(0.15f, 0.3f, 1f)),
                ("deliveryRider", new Color(1f, 0.25f, 0.7f)),
            });

            // ---- Pickups ----
            var pickupsGo = new GameObject("Pickups");
            var pickupTemplateGo = new GameObject("PickupTemplate");
            pickupTemplateGo.transform.SetParent(pickupsGo.transform, false);
            var pickup = pickupTemplateGo.AddComponent<Pickup>();
            VisualSlot pVisual = AddVisual(pickupTemplateGo.transform, white, Color.white, SortPickup, Vector2.one, Vector2.zero);
            Set(pickup, "visual", pVisual);
            pickupTemplateGo.SetActive(false);
            var pickupSpawner = pickupsGo.AddComponent<PickupSpawner>();
            Set(pickupSpawner, "cameraRig", rig);
            Set(pickupSpawner, "template", pickup);

            // ---- Pigeons ----
            var pigeonsGo = new GameObject("Pigeons");
            var pigeonTemplateGo = new GameObject("PigeonTemplate");
            pigeonTemplateGo.transform.SetParent(pigeonsGo.transform, false);
            var pigeon = pigeonTemplateGo.AddComponent<Pigeon>();
            VisualSlot birdVisual = AddVisual(pigeonTemplateGo.transform, white, new Color(0.55f, 0.55f, 0.6f), SortProjectile,
                Vector2.one, Vector2.zero);
            SpriteRenderer pigeonMarker = AddSprite(pigeonTemplateGo.transform, "WarningMarker", white, new Color(1f, 0.2f, 0.2f),
                SortMarker, new Vector2(0.45f, 0.45f), Vector2.zero);
            Set(pigeon, "bird", birdVisual);
            Set(pigeon, "marker", pigeonMarker);
            pigeonTemplateGo.SetActive(false);
            var pigeonSpawner = pigeonsGo.AddComponent<PigeonSpawner>();
            Set(pigeonSpawner, "cameraRig", rig);
            Set(pigeonSpawner, "template", pigeon);

            // ---- Thrown lids ----
            var lidsGo = new GameObject("Lids");
            var lidTemplateGo = new GameObject("LidTemplate");
            lidTemplateGo.transform.SetParent(lidsGo.transform, false);
            VisualSlot lidVisual = AddVisual(lidTemplateGo.transform, white, new Color(0.7f, 0.75f, 0.78f), SortProjectile,
                Vector2.one, Vector2.zero);
            lidTemplateGo.SetActive(false);
            var lids = lidsGo.AddComponent<LidThrower>();
            Set(lids, "template", lidVisual);

            // ---- Mob ----
            var mobRoot = new GameObject("MobRoot").transform;
            var mobGo = new GameObject("Mob");
            mobGo.transform.SetParent(mobRoot, false);
            var mobView = mobGo.AddComponent<MobView>();
            VisualSlot mobVisual = AddVisual(mobGo.transform, white, new Color(0.2f, 0.2f, 0.25f), SortMob, Vector2.one, Vector2.zero);
            SpriteRenderer peelTemplate = AddSprite(mobRoot, "PeelTemplate", white, new Color(0.95f, 0.85f, 0.2f), SortPickup,
                Vector2.one, Vector2.zero);
            peelTemplate.gameObject.SetActive(false);
            Set(mobView, "mobVisual", mobVisual);
            Set(mobView, "peelTemplate", peelTemplate);

            // ---- Run ----
            var runGo = new GameObject("Run");
            var run = runGo.AddComponent<RunController>();
            Set(run, "spawner", spawner);
            Set(run, "gerald", controller);
            SetBool(run, "startOnPlay", false);
            SetBool(run, "drivenExternally", true);

            var director = runGo.AddComponent<RunDirector>();
            Set(director, "run", run);
            Set(director, "gerald", controller);
            Set(director, "spawner", spawner);
            Set(director, "pickups", pickupSpawner);
            Set(director, "pigeons", pigeonSpawner);
            Set(director, "lids", lids);
            Set(director, "mobView", mobView);
            Set(reader, "sink", director);

            // ---- UI (uGUI + TextMeshPro) ----
            GreyboxUiBuilder.Build(director, white, brooklyn ? rig : null);

            // ---- Parallax ----
            var parallaxRoot = new GameObject("Parallax").transform;
            float screenBottom = frame.CameraPos.y - frame.OrthoSize;
            EndlessKit kit = EndlessKitBuilder.Build();
            FarBackgroundSet far = brooklyn ? FarBackgroundBuilder.BuildSet() : null;
            if (far != null && far.HasArt)
            {
                FarBackgroundBuilder.AddTo(parallaxRoot, run, rig, far);
                cam.backgroundColor = new Color(0.33f, 0.34f, 0.4f);
                float swH = kit.sidewalkHeightM;
                AddLoopBand(parallaxRoot, "Sidewalk", run, rig, kit, SpriteLoopBand.Layer.Sidewalk, 1f,
                    swH * kit.sidewalkSurfaceFromTop - swH, swH, SortGround);
            }
            else if (KitHasArt(kit))
            {
                // Street art (2026-12-14): sky, skyline, the building row and the sidewalk.
                var sky = AddLoopBand(parallaxRoot, "Sky", run, rig, kit, SpriteLoopBand.Layer.Sky, 0.02f,
                    0f, 0f, SortFar - 10);
                var skyline = AddLoopBand(parallaxRoot, "Skyline", run, rig, kit, SpriteLoopBand.Layer.Skyline, 0.15f,
                    kit.rowBaseY + 0.6f, 0f, SortFar);
                // Below the sidewalk strip the camera colour reads as the road in front.
                cam.backgroundColor = new Color(0.33f, 0.34f, 0.4f);
                float swH = kit.sidewalkHeightM;
                var sidewalk = AddLoopBand(parallaxRoot, "Sidewalk", run, rig, kit, SpriteLoopBand.Layer.Sidewalk, 1f,
                    swH * kit.sidewalkSurfaceFromTop - swH, swH, SortGround);

                var rowGo = new GameObject("Street_Row");
                rowGo.transform.SetParent(parallaxRoot, false);
                var row = rowGo.AddComponent<StreetRow>();
                var rso = new SerializedObject(row);
                Prop(rso, "run").objectReferenceValue = run;
                Prop(rso, "cameraRig").objectReferenceValue = rig;
                Prop(rso, "kit").objectReferenceValue = kit;
                Prop(rso, "speedFactor").floatValue = 0.5f;
                Prop(rso, "sortingOrder").intValue = SortMid;
                SerializedProperty bands = Prop(rso, "timeBands");
                bands.arraySize = 3;
                bands.GetArrayElementAtIndex(0).objectReferenceValue = sky;
                bands.GetArrayElementAtIndex(1).objectReferenceValue = skyline;
                bands.GetArrayElementAtIndex(2).objectReferenceValue = sidewalk;
                rso.ApplyModifiedPropertiesWithoutUndo();
            }
            else
            {
                AddBand(parallaxRoot, "Far_Skyline", run, rig, white, 0, 8f, 0f, 6.5f,
                    new Color(0.62f, 0.68f, 0.78f), new Color(0.58f, 0.64f, 0.74f), SortFar);
                AddBand(parallaxRoot, "Mid_Buildings", run, rig, white, 1, 5f, 0f, 4.5f,
                    new Color(0.55f, 0.5f, 0.5f), new Color(0.48f, 0.44f, 0.45f), SortMid);
                AddBand(parallaxRoot, "Near_Fence", run, rig, white, 2, 3f, 0f, 1.0f,
                    new Color(0.4f, 0.42f, 0.38f), new Color(0.34f, 0.36f, 0.33f), SortNear);
                AddBand(parallaxRoot, "Ground_Stripes", run, rig, white, -1, 2f, screenBottom - 4f, -screenBottom + 4f,
                    new Color(0.3f, 0.3f, 0.32f), new Color(0.36f, 0.36f, 0.38f), SortGround);
            }

            // ---- Debug ----
            var debugGo = new GameObject("Debug");
            var overlay = debugGo.AddComponent<DebugColliderOverlay>();
            Set(overlay, "lineMaterial", lineMat);
            Set(overlay, "playerBox", gBox);
            var readout = debugGo.AddComponent<DebugReadout>();
            Set(readout, "run", run);

            EditorSceneManager.SaveScene(scene, scenePath);
            PutSceneFirstInBuildSettings(scenePath);
            AssetDatabase.SaveAssets();
            Debug.Log("[Gerald] Built " + scenePath + " (ortho size " + frame.OrthoSize.ToString("0.00") +
                      " at 16:9, " + frame.VisibleAhead.ToString("0.0") + " m visible ahead). Press Play.");
        }

        [MenuItem("Gerald/Rebuild All", priority = 1)]
        public static void RebuildAll()
        {
            BalanceSync.Sync(false);
            Build();
        }

        // ------------------------------------------------------------------

        private static BalanceData LoadBalance()
        {
            var warnings = new List<string>();
            var errors = new List<string>();
            string path = BalanceSync.SourcePath;
            string json = File.Exists(path) ? File.ReadAllText(path) : "{}";
            BalanceData b = Balance.Parse(json, warnings, errors);
            for (int i = 0; i < errors.Count; i++) Debug.LogError("[Gerald] " + errors[i]);
            return b;
        }

        private static void AddKinematicBody(GameObject go)
        {
            var rb = go.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.gravityScale = 0f;
            rb.interpolation = RigidbodyInterpolation2D.None;
        }

        /// <summary>Adds "Visual" (VisualSlot) with a "GreyboxSprite" child using the white sprite.</summary>
        private static VisualSlot AddVisual(Transform parent, Sprite white, Color tint, int sortingOrder, Vector2 size, Vector2 centre)
        {
            var visualGo = new GameObject("Visual");
            visualGo.transform.SetParent(parent, false);
            var spriteGo = new GameObject("GreyboxSprite");
            spriteGo.transform.SetParent(visualGo.transform, false);
            spriteGo.transform.localScale = new Vector3(size.x, size.y, 1f);
            spriteGo.transform.localPosition = new Vector3(centre.x, centre.y, 0f);
            var sr = spriteGo.AddComponent<SpriteRenderer>();
            sr.sprite = white;
            sr.color = tint;
            sr.sortingOrder = sortingOrder;
            var slot = visualGo.AddComponent<VisualSlot>();
            Set(slot, "spriteRenderer", sr);
            var so = new SerializedObject(slot);
            so.FindProperty("baseTint").colorValue = tint;
            so.ApplyModifiedPropertiesWithoutUndo();
            return slot;
        }

        private static bool KitHasArt(EndlessKit kit)
        {
            if (kit == null || kit.times == null || kit.times.Length == 0) return false;
            EndlessKit.TimeSet m = kit.times[0];
            return m != null && m.sky != null && m.skyline != null && m.sidewalk != null && m.buildings.Length > 0;
        }

        private static SpriteLoopBand AddLoopBand(Transform root, string name, RunController run, CameraRig rig, EndlessKit kit,
                                                  SpriteLoopBand.Layer layer, float factor, float bottomY, float height, int sortingOrder)
        {
            var go = new GameObject(name);
            go.transform.SetParent(root, false);
            var band = go.AddComponent<SpriteLoopBand>();
            var so = new SerializedObject(band);
            Prop(so, "run").objectReferenceValue = run;
            Prop(so, "cameraRig").objectReferenceValue = rig;
            Prop(so, "kit").objectReferenceValue = kit;
            Prop(so, "layer").enumValueIndex = (int)layer;
            Prop(so, "speedFactor").floatValue = factor;
            Prop(so, "bottomY").floatValue = bottomY;
            Prop(so, "height").floatValue = height;
            Prop(so, "sortingOrder").intValue = sortingOrder;
            so.ApplyModifiedPropertiesWithoutUndo();
            return band;
        }

        private static void AddBand(Transform root, string name, RunController run, CameraRig rig, Sprite white,
                                    int factorIndex, float tileWidth, float bottomY, float height,
                                    Color a, Color c, int sortingOrder)
        {
            var bandGo = new GameObject(name);
            bandGo.transform.SetParent(root, false);
            var tileGo = new GameObject("TileTemplate");
            tileGo.transform.SetParent(bandGo.transform, false);
            var sr = tileGo.AddComponent<SpriteRenderer>();
            sr.sprite = white;
            sr.sortingOrder = sortingOrder;
            tileGo.SetActive(false);

            var band = bandGo.AddComponent<ParallaxBand>();
            var so = new SerializedObject(band);
            Prop(so, "run").objectReferenceValue = run;
            Prop(so, "cameraRig").objectReferenceValue = rig;
            Prop(so, "speedFactorIndex").intValue = factorIndex;
            Prop(so, "tileTemplate").objectReferenceValue = sr;
            Prop(so, "tileWidth").floatValue = tileWidth;
            Prop(so, "bottomY").floatValue = bottomY;
            Prop(so, "height").floatValue = height;
            Prop(so, "colorA").colorValue = a;
            Prop(so, "colorB").colorValue = c;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>Greybox tint per VisualState (index = enum value) so each move is readable.</summary>
        private static Color[] GeraldStateTints()
        {
            var tints = new Color[System.Enum.GetValues(typeof(VisualState)).Length];
            Color run = new Color(0.45f, 0.3f, 0.2f);
            for (int i = 0; i < tints.Length; i++) tints[i] = run;
            tints[(int)VisualState.Jump] = new Color(0.6f, 0.42f, 0.28f);
            tints[(int)VisualState.DoubleJump] = new Color(0.85f, 0.7f, 0.3f);
            tints[(int)VisualState.Fall] = new Color(0.5f, 0.36f, 0.25f);
            tints[(int)VisualState.FastDrop] = new Color(0.9f, 0.35f, 0.2f);
            tints[(int)VisualState.Slide] = new Color(0.3f, 0.45f, 0.75f);
            tints[(int)VisualState.Hit] = new Color(1f, 0.15f, 0.15f);
            tints[(int)VisualState.Caught] = new Color(0.15f, 0.15f, 0.15f);
            tints[(int)VisualState.Throw] = new Color(0.4f, 0.8f, 0.4f);
            tints[(int)VisualState.EspressoChestBeat] = new Color(0.95f, 0.95f, 0.95f);
            tints[(int)VisualState.EspressoRun] = new Color(0.6f, 0.3f, 0.1f);
            tints[(int)VisualState.DropPeel] = new Color(0.9f, 0.8f, 0.3f);
            return tints;
        }

        /// <summary>A plain greybox SpriteRenderer child (markers, peels): white sprite scaled to size.</summary>
        internal static SpriteRenderer AddSprite(Transform parent, string name, Sprite white, Color tint, int sortingOrder,
                                                 Vector2 size, Vector2 localPos)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localScale = new Vector3(size.x, size.y, 1f);
            go.transform.localPosition = new Vector3(localPos.x, localPos.y, 0f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = white;
            sr.color = tint;
            sr.sortingOrder = sortingOrder;
            return sr;
        }

        internal static void SetBool(Object target, string prop, bool value)
        {
            var so = new SerializedObject(target);
            SerializedProperty p = Prop(so, prop);
            if (p == null) return;
            p.boolValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetTemplateOverride(ChunkSpawner spawner, string obstacleId, Obstacle template)
        {
            var so = new SerializedObject(spawner);
            SerializedProperty p = Prop(so, "templateOverrides");
            if (p == null) return;
            p.arraySize = 1;
            SerializedProperty e = p.GetArrayElementAtIndex(0);
            e.FindPropertyRelative("obstacleId").stringValue = obstacleId;
            e.FindPropertyRelative("template").objectReferenceValue = template;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetColors(Object target, string prop, Color[] colors)
        {
            var so = new SerializedObject(target);
            SerializedProperty p = Prop(so, prop);
            if (p == null) return;
            p.arraySize = colors.Length;
            for (int i = 0; i < colors.Length; i++) p.GetArrayElementAtIndex(i).colorValue = colors[i];
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetTintOverrides(ChunkSpawner spawner, (string id, Color tint)[] items)
        {
            var so = new SerializedObject(spawner);
            SerializedProperty p = Prop(so, "tintOverrides");
            if (p == null) return;
            p.arraySize = items.Length;
            for (int i = 0; i < items.Length; i++)
            {
                SerializedProperty e = p.GetArrayElementAtIndex(i);
                e.FindPropertyRelative("obstacleId").stringValue = items[i].id;
                e.FindPropertyRelative("tint").colorValue = items[i].tint;
            }
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>Assigns a serialized object reference by field name; logs if the field is missing.</summary>
        internal static void Set(Object target, string prop, Object value)
        {
            var so = new SerializedObject(target);
            SerializedProperty p = Prop(so, prop);
            if (p == null) return;
            p.objectReferenceValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        internal static SerializedProperty Prop(SerializedObject so, string name)
        {
            SerializedProperty p = so.FindProperty(name);
            if (p == null) Debug.LogError("[Gerald] Builder: no serialized field '" + name + "' on " + so.targetObject.GetType().Name);
            return p;
        }

        internal static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            string parent = Path.GetDirectoryName(path).Replace('\\', '/');
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
        }

        /// <summary>1x1 white PNG imported as a sprite at 1 pixel per unit, so scale = size in metres.</summary>
        internal static Sprite EnsureWhiteSprite()
        {
            string full = Path.GetFullPath(Path.Combine(Application.dataPath, "..", WhiteSpritePath));
            if (!File.Exists(full))
            {
                var tex = new Texture2D(1, 1, TextureFormat.RGBA32, false);
                tex.SetPixel(0, 0, Color.white);
                tex.Apply();
                File.WriteAllBytes(full, tex.EncodeToPNG());
                Object.DestroyImmediate(tex);
                AssetDatabase.ImportAsset(WhiteSpritePath, ImportAssetOptions.ForceSynchronousImport);
            }

            var importer = (TextureImporter)AssetImporter.GetAtPath(WhiteSpritePath);
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.spritePixelsPerUnit = 1f;
                importer.filterMode = FilterMode.Point;
                importer.mipmapEnabled = false;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.wrapMode = TextureWrapMode.Clamp;
                importer.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Sprite>(WhiteSpritePath);
        }

        private static Material EnsureDebugMaterial()
        {
            var mat = AssetDatabase.LoadAssetAtPath<Material>(DebugMaterialPath);
            if (mat != null) return mat;
            Shader shader = Shader.Find("Hidden/Internal-Colored");
            if (shader == null)
            {
                Debug.LogWarning("[Gerald] Hidden/Internal-Colored not found; collider overlay will try at runtime.");
                return null;
            }
            mat = new Material(shader) { name = "debug_lines" };
            AssetDatabase.CreateAsset(mat, DebugMaterialPath);
            return mat;
        }

        private static void PutSceneFirstInBuildSettings(string path)
        {
            var list = new List<EditorBuildSettingsScene> { new EditorBuildSettingsScene(path, true) };
            foreach (EditorBuildSettingsScene s in EditorBuildSettings.scenes)
                if (s.path != path) list.Add(s);
            EditorBuildSettings.scenes = list.ToArray();
        }
    }
}
