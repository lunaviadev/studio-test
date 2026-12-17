using System.IO;
using Prototype.Abilities;
using Prototype.Core;
using Prototype.Enemies;
using Prototype.Feedback;
using Prototype.Game;
using Prototype.Player;
using Prototype.UI;
using Unity.AI.Navigation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Prototype.EditorTools
{
    public static class PrototypeSceneBuilder
    {
        private const string Root = "Assets/_Project";
        private const string DataDir = Root + "/Data";
        private const string AbilityDir = DataDir + "/Abilities";
        private const string EnemyDir = DataDir + "/Enemies";
        private const string MaterialDir = Root + "/Materials";
        private const string PrefabDir = Root + "/Prefabs";
        private const string SceneDir = Root + "/Scenes";
        public const string ScenePath = SceneDir + "/Arena.unity";
        private const string EnemyPrefabPath = PrefabDir + "/Enemy.prefab";
        private const string InputPath = Root + "/Input/PlayerControls.inputactions";

        [MenuItem("Tools/Prototype/Rebuild Arena Scene")]
        public static void RebuildFromMenu()
        {
            if (!EditorUtility.DisplayDialog("Rebuild Arena Scene",
                    "This regenerates Arena.unity and the prefabs. Ability, enemy and movement data assets are kept.",
                    "Rebuild", "Cancel"))
                return;
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;
            BuildAll();
        }

        public static void BuildAll()
        {
            foreach (string dir in new[] { AbilityDir, EnemyDir, MaterialDir, PrefabDir, SceneDir })
                Directory.CreateDirectory(dir);
            AssetDatabase.Refresh();

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var mats = new Materials();
            MeleeSwingVisual swingPrefab = BuildSwingPrefab(mats);
            Projectile projectilePrefab = BuildProjectilePrefab(mats);

            var movement = LoadOrCreate<PlayerMovementSettings>(DataDir + "/PlayerMovementSettings.asset", null);
            AbilityDefinition slash = LoadOrCreate<MeleeAbility>(AbilityDir + "/Melee_Slash.asset", a => new SerializedSetter(a)
                .Set("displayName", "Slash").Set("uiColor", new Color(1f, 0.85f, 0.3f)).Set("cooldown", 0.35f)
                .Set("damage", 20f).Set("range", 2.4f).Set("arcDegrees", 130f).Set("knockback", 10f)
                .Set("hitFeel.hitStopSeconds", 0.05f).Set("hitFeel.cameraShake", 0.22f)
                .Set("swingVisual", swingPrefab).Apply());
            LoadOrCreate<MeleeAbility>(AbilityDir + "/Melee_Slam.asset", a => new SerializedSetter(a)
                .Set("displayName", "Slam").Set("uiColor", new Color(1f, 0.5f, 0.2f)).Set("cooldown", 1.6f)
                .Set("damage", 45f).Set("range", 3.4f).Set("arcDegrees", 360f).Set("knockback", 22f)
                .Set("hitFeel.hitStopSeconds", 0.11f).Set("hitFeel.cameraShake", 0.55f)
                .Set("swingVisual", swingPrefab).Apply());
            AbilityDefinition bolt = LoadOrCreate<ProjectileAbility>(AbilityDir + "/Projectile_Bolt.asset", a => new SerializedSetter(a)
                .Set("displayName", "Bolt").Set("uiColor", new Color(0.35f, 0.9f, 1f)).Set("cooldown", 0.25f)
                .Set("projectilePrefab", projectilePrefab).Set("damage", 12f).Set("speed", 30f).Set("range", 20f)
                .Set("radius", 0.3f).Set("knockback", 5f).Set("count", 1)
                .Set("hitFeel.hitStopSeconds", 0.025f).Set("hitFeel.cameraShake", 0.1f).Apply());
            LoadOrCreate<ProjectileAbility>(AbilityDir + "/Projectile_Spread.asset", a => new SerializedSetter(a)
                .Set("displayName", "Spread").Set("uiColor", new Color(0.6f, 0.5f, 1f)).Set("cooldown", 0.9f)
                .Set("projectilePrefab", projectilePrefab).Set("damage", 10f).Set("speed", 24f).Set("range", 11f)
                .Set("radius", 0.3f).Set("knockback", 7f).Set("count", 5).Set("spreadDegrees", 50f)
                .Set("hitFeel.hitStopSeconds", 0.02f).Set("hitFeel.cameraShake", 0.12f).Apply());

            EnemyDefinition grunt = LoadOrCreate<EnemyDefinition>(EnemyDir + "/Enemy_Grunt.asset", d => new SerializedSetter(d)
                .Set("bodyMaterial", mats.Enemy).Apply());
            EnemyDefinition brute = LoadOrCreate<EnemyDefinition>(EnemyDir + "/Enemy_Brute.asset", d => new SerializedSetter(d)
                .Set("bodyMaterial", mats.Brute).Set("visualScale", 1.35f).Set("maxHealth", 140f)
                .Set("knockbackTaken", 0.4f).Set("staggerSeconds", 0.15f).Set("moveSpeed", 2.4f)
                .Set("attackRadius", 2.6f).Set("attackTriggerDistance", 2f).Set("windUpSeconds", 0.8f)
                .Set("damage", 25f).Set("knockback", 20f)
                .Set("hitFeel.hitStopSeconds", 0.12f).Set("hitFeel.cameraShake", 0.65f).Apply());

            EnemyController enemyPrefab = BuildEnemyPrefab(mats, grunt);

            BuildScene(scene, mats, movement, slash, bolt, enemyPrefab, grunt, grunt, brute);

            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            AssetDatabase.SaveAssets();
            Debug.Log("[PrototypeSceneBuilder] Arena scene, prefabs and data assets built.");
        }

        private static void BuildScene(Scene scene, Materials mats, PlayerMovementSettings movement, AbilityDefinition slot1,
                                       AbilityDefinition slot2, EnemyController enemyPrefab,
                                       params EnemyDefinition[] enemyMix)
        {
            var light = new GameObject("Directional Light").AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.2f;
            light.shadows = LightShadows.Soft;
            light.transform.rotation = Quaternion.Euler(55f, -35f, 0f);
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.62f, 0.66f, 0.75f);
            RenderSettings.ambientEquatorColor = new Color(0.45f, 0.45f, 0.5f);
            RenderSettings.ambientGroundColor = new Color(0.25f, 0.24f, 0.24f);

            NavMeshSurface surface = BuildEnvironment(mats);
            Transform[] spawnPoints = BuildSpawnPoints();

            var rig = new GameObject("Camera Rig").AddComponent<TopDownCameraRig>();
            var camGo = new GameObject("Main Camera") { tag = "MainCamera" };
            camGo.transform.SetParent(rig.transform, false);
            camGo.transform.localPosition = new Vector3(0f, 21f, -14f);
            camGo.transform.localRotation = Quaternion.Euler(56f, 0f, 0f);
            var cam = camGo.AddComponent<Camera>();
            cam.fieldOfView = 45f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.16f, 0.17f, 0.2f);
            camGo.AddComponent<AudioListener>();
            CameraShake shake = camGo.AddComponent<CameraShake>();

            GameObject player = BuildPlayer(mats, movement, slot1, slot2, cam);
            new SerializedSetter(rig).Set("target", player.transform).Apply();
            rig.transform.position = player.transform.position;

            var systems = new GameObject("Systems");
            HitStop hitStop = systems.AddComponent<HitStop>();
            new SerializedSetter(systems.AddComponent<GameFeelDirector>())
                .Set("hitStop", hitStop).Set("cameraShake", shake).Apply();
            new SerializedSetter(systems.AddComponent<GameFlow>())
                .Set("input", player.GetComponent<PlayerInputReader>()).Apply();

            var spawner = new GameObject("Enemy Spawner").AddComponent<EnemySpawner>();
            new SerializedSetter(spawner).Set("enemyPrefab", enemyPrefab).SetArray("definitions", enemyMix)
                .SetArray("spawnPoints", spawnPoints).Set("player", player.GetComponent<Health>()).Apply();

            BuildHud(player);

            EditorSceneManager.SaveScene(scene, ScenePath);

            surface.BuildNavMesh();
            string navPath = SceneDir + "/Arena_NavMesh.asset";
            AssetDatabase.DeleteAsset(navPath);
            AssetDatabase.CreateAsset(surface.navMeshData, navPath);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
        }

        private static NavMeshSurface BuildEnvironment(Materials mats)
        {
            var env = new GameObject("Environment");
            Block(env, "Floor", new Vector3(0f, -0.5f, 0f), new Vector3(40f, 1f, 40f), mats.Ground);

            const float half = 20f, h = 2f, t = 1f;
            Block(env, "Wall N", new Vector3(0f, h / 2f, half + t / 2f), new Vector3(40f + 2 * t, h, t), mats.Wall);
            Block(env, "Wall S", new Vector3(0f, h / 2f, -half - t / 2f), new Vector3(40f + 2 * t, h, t), mats.Wall);
            Block(env, "Wall E", new Vector3(half + t / 2f, h / 2f, 0f), new Vector3(t, h, 40f), mats.Wall);
            Block(env, "Wall W", new Vector3(-half - t / 2f, h / 2f, 0f), new Vector3(t, h, 40f), mats.Wall);

            Vector3[] pillars = { new(-7f, 0, 6f), new(7f, 0, 6f), new(-7f, 0, -6f), new(7f, 0, -6f) };
            foreach (Vector3 p in pillars)
                Block(env, "Pillar", p + Vector3.up, new Vector3(1.6f, 2f, 1.6f), mats.Cover);
            Block(env, "Low Wall A", new Vector3(0f, 0.6f, 11f), new Vector3(8f, 1.2f, 0.8f), mats.Cover);
            Block(env, "Low Wall B", new Vector3(0f, 0.6f, -11f), new Vector3(8f, 1.2f, 0.8f), mats.Cover);
            Block(env, "Low Wall C", new Vector3(13f, 0.6f, 0f), new Vector3(0.8f, 1.2f, 7f), mats.Cover);
            Block(env, "Low Wall D", new Vector3(-13f, 0.6f, 0f), new Vector3(0.8f, 1.2f, 7f), mats.Cover);

            var surface = env.AddComponent<NavMeshSurface>();
            surface.collectObjects = CollectObjects.Children;
            surface.useGeometry = NavMeshCollectGeometry.PhysicsColliders;
            return surface;
        }

        private static Transform[] BuildSpawnPoints()
        {
            var root = new GameObject("Spawn Points").transform;
            Vector3[] points =
            {
                new(-16f, 0, 16f), new(16f, 0, 16f), new(-16f, 0, -16f),
                new(16f, 0, -16f), new(0f, 0, 16f), new(0f, 0, -16f)
            };
            var result = new Transform[points.Length];
            for (int i = 0; i < points.Length; i++)
            {
                result[i] = new GameObject($"Spawn {i + 1}").transform;
                result[i].SetParent(root, false);
                result[i].position = points[i];
            }
            return result;
        }

        private static GameObject BuildPlayer(Materials mats, PlayerMovementSettings movement,
                                              AbilityDefinition slot1, AbilityDefinition slot2, Camera cam)
        {
            var player = new GameObject("Player");
            var cc = player.AddComponent<CharacterController>();
            cc.center = new Vector3(0f, 1f, 0f);
            cc.height = 2f;
            cc.radius = 0.5f;
            cc.skinWidth = 0.05f;

            Visual(player, PrimitiveType.Capsule, "Body", new Vector3(0f, 1f, 0f), Vector3.one, mats.Player);
            Visual(player, PrimitiveType.Cube, "Facing", new Vector3(0f, 1.35f, 0.45f), new Vector3(0.35f, 0.2f, 0.4f), mats.Accent);
            var castOrigin = new GameObject("Cast Origin").transform;
            castOrigin.SetParent(player.transform, false);
            castOrigin.localPosition = new Vector3(0f, 1f, 0f);

            Health health = player.AddComponent<Health>();
            new SerializedSetter(health).Set("maxHealth", 100f).SetEnum("team", (int)Team.Player).Apply();

            var input = player.AddComponent<PlayerInputReader>();
            new SerializedSetter(input).Set("actions", AssetDatabase.LoadAssetAtPath<InputActionAsset>(InputPath)).Apply();

            var motor = player.AddComponent<PlayerMotor>();
            new SerializedSetter(motor).Set("settings", movement).Set("input", input).Set("viewTransform", cam.transform).Apply();

            var aim = player.AddComponent<PlayerAim>();
            new SerializedSetter(aim).Set("input", input).Set("motor", motor).Set("viewCamera", cam).Apply();

            var dash = player.AddComponent<PlayerDash>();
            new SerializedSetter(dash).Set("input", input).Apply();

            var caster = player.AddComponent<AbilityCaster>();
            new SerializedSetter(caster).SetArray("slots", slot1, slot2).Set("input", input)
                .Set("aim", aim).Set("castOrigin", castOrigin).Apply();

            player.AddComponent<HitFlash>();

            var death = player.AddComponent<PlayerDeathHandler>();
            new SerializedSetter(death).Set("input", input).SetArray("disableOnDeath", motor, aim, dash, caster).Apply();

            return player;
        }

        private static void BuildHud(GameObject player)
        {
            var canvasGo = new GameObject("HUD");
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            Sprite sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

            Image back = UiImage(canvasGo.transform, "Health Back", sprite, new Color(0f, 0f, 0f, 0.6f));
            Anchor(back.rectTransform, new Vector2(0f, 1f), new Vector2(40f, -40f), new Vector2(420f, 34f));
            Image fill = UiImage(back.transform, "Health Fill", sprite, new Color(0.35f, 0.9f, 0.45f));
            Stretch(fill.rectTransform, 4f);
            fill.type = Image.Type.Filled;
            fill.fillMethod = Image.FillMethod.Horizontal;
            UiText(back.transform, "Label", font, "HP", 20, TextAnchor.MiddleLeft).rectTransform.anchoredPosition = new Vector2(10f, 0f);

            CooldownSlotUI a1 = Slot(canvasGo.transform, "Slot Ability 1", sprite, font, new Vector2(-170f, 50f));
            CooldownSlotUI a2 = Slot(canvasGo.transform, "Slot Ability 2", sprite, font, new Vector2(0f, 50f));
            CooldownSlotUI dashSlot = Slot(canvasGo.transform, "Slot Dash", sprite, font, new Vector2(170f, 50f));

            Text help = UiText(canvasGo.transform, "Controls", font,
                "Move: WASD / Left Stick    Aim: Mouse / Right Stick\nRestart: R / Start", 18, TextAnchor.UpperRight);
            Anchor(help.rectTransform, new Vector2(1f, 1f), new Vector2(-40f, -40f), new Vector2(620f, 60f));
            help.color = new Color(1f, 1f, 1f, 0.7f);

            Image deathPanel = UiImage(canvasGo.transform, "Death Panel", null, new Color(0f, 0f, 0f, 0.65f));
            Stretch(deathPanel.rectTransform, 0f);
            Text deathText = UiText(deathPanel.transform, "Text", font, "DEFEATED\n<size=32>Press R / Start to restart</size>", 72, TextAnchor.MiddleCenter);
            Stretch(deathText.rectTransform, 0f);

            var hud = canvasGo.AddComponent<HudController>();
            new SerializedSetter(hud)
                .Set("playerHealth", player.GetComponent<Health>())
                .Set("abilityCaster", player.GetComponent<AbilityCaster>())
                .Set("playerDash", player.GetComponent<PlayerDash>())
                .Set("healthFill", fill)
                .SetArray("abilitySlots", a1, a2)
                .Set("dashSlot", dashSlot)
                .Set("deathPanel", deathPanel.gameObject)
                .Apply();
        }

        private static CooldownSlotUI Slot(Transform parent, string name, Sprite sprite, Font font, Vector2 offset)
        {
            Image bg = UiImage(parent, name, sprite, Color.white);
            Anchor(bg.rectTransform, new Vector2(0.5f, 0f), offset, new Vector2(150f, 110f));
            bg.rectTransform.pivot = new Vector2(0.5f, 0f);

            Image overlay = UiImage(bg.transform, "Cooldown", sprite, new Color(0f, 0f, 0f, 0.7f));
            Stretch(overlay.rectTransform, 0f);
            overlay.type = Image.Type.Filled;
            overlay.fillMethod = Image.FillMethod.Radial360;
            overlay.fillOrigin = (int)Image.Origin360.Top;
            overlay.fillClockwise = false;
            overlay.fillAmount = 0f;

            Text label = UiText(bg.transform, "Label", font, name, 22, TextAnchor.MiddleCenter);
            label.color = new Color(0.08f, 0.08f, 0.1f);
            label.fontStyle = FontStyle.Bold;
            Stretch(label.rectTransform, 4f);

            var slot = bg.gameObject.AddComponent<CooldownSlotUI>();
            new SerializedSetter(slot).Set("background", bg).Set("cooldownOverlay", overlay).Set("label", label).Apply();
            return slot;
        }

        private static Image UiImage(Transform parent, string name, Sprite sprite, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var img = go.AddComponent<Image>();
            img.sprite = sprite;
            img.color = color;
            img.raycastTarget = false;
            return img;
        }

        private static Text UiText(Transform parent, string name, Font font, string text, int size, TextAnchor align)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var t = go.AddComponent<Text>();
            t.font = font;
            t.text = text;
            t.fontSize = size;
            t.alignment = align;
            t.color = Color.white;
            t.supportRichText = true;
            t.raycastTarget = false;
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            ((RectTransform)go.transform).sizeDelta = new Vector2(400f, 40f);
            return t;
        }

        private static void Anchor(RectTransform rt, Vector2 anchor, Vector2 position, Vector2 size)
        {
            rt.anchorMin = rt.anchorMax = rt.pivot = anchor;
            rt.anchoredPosition = position;
            rt.sizeDelta = size;
        }

        private static void Stretch(RectTransform rt, float inset)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(inset, inset);
            rt.offsetMax = new Vector2(-inset, -inset);
        }

        private static EnemyController BuildEnemyPrefab(Materials mats, EnemyDefinition defaultDefinition)
        {
            var go = new GameObject("Enemy");
            var col = go.AddComponent<CapsuleCollider>();
            col.center = new Vector3(0f, 1f, 0f);
            col.height = 2f;
            col.radius = 0.5f;

            var agent = go.AddComponent<NavMeshAgent>();
            agent.radius = 0.5f;
            agent.height = 2f;
            agent.angularSpeed = 720f;
            agent.autoBraking = true;

            Renderer body = Visual(go, PrimitiveType.Capsule, "Body", new Vector3(0f, 1f, 0f), Vector3.one, mats.Enemy);
            Visual(body.gameObject, PrimitiveType.Cube, "Eyes", new Vector3(0f, 0.35f, 0.42f), new Vector3(0.6f, 0.15f, 0.2f), mats.Accent);
            Renderer telegraph = Visual(go, PrimitiveType.Cylinder, "Telegraph", new Vector3(0f, 0.03f, 0f), new Vector3(1f, 0.01f, 1f), mats.Telegraph);
            telegraph.shadowCastingMode = ShadowCastingMode.Off;
            telegraph.gameObject.SetActive(false);

            go.AddComponent<Health>();
            new SerializedSetter(go.AddComponent<HitFlash>())
                .SetArray("renderers", body, body.transform.GetChild(0).GetComponent<Renderer>()).Apply();
            new SerializedSetter(go.AddComponent<EnemyController>())
                .Set("definition", defaultDefinition).Set("telegraph", telegraph.transform).Set("body", body).Apply();
            go.AddComponent<DespawnOnDeath>();

            return SavePrefab(go, EnemyPrefabPath).GetComponent<EnemyController>();
        }

        private static Projectile BuildProjectilePrefab(Materials mats)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            go.name = "Projectile";
            Object.DestroyImmediate(go.GetComponent<Collider>());
            go.transform.localScale = Vector3.one * 0.45f;
            var r = go.GetComponent<MeshRenderer>();
            r.sharedMaterial = mats.Bolt;
            r.shadowCastingMode = ShadowCastingMode.Off;

            var trail = go.AddComponent<TrailRenderer>();
            trail.sharedMaterial = mats.Bolt;
            trail.time = 0.12f;
            trail.widthMultiplier = 0.35f;
            trail.widthCurve = AnimationCurve.Linear(0f, 1f, 1f, 0f);
            trail.shadowCastingMode = ShadowCastingMode.Off;

            go.AddComponent<Projectile>();
            return SavePrefab(go, PrefabDir + "/Projectile.prefab").GetComponent<Projectile>();
        }

        private static MeleeSwingVisual BuildSwingPrefab(Materials mats)
        {
            var go = new GameObject("MeleeSwing");
            go.AddComponent<MeshFilter>();
            var r = go.AddComponent<MeshRenderer>();
            r.sharedMaterial = mats.Slash;
            r.shadowCastingMode = ShadowCastingMode.Off;
            go.AddComponent<MeleeSwingVisual>();
            return SavePrefab(go, PrefabDir + "/MeleeSwing.prefab").GetComponent<MeleeSwingVisual>();
        }

        private static GameObject SavePrefab(GameObject temp, string path)
        {
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(temp, path);
            Object.DestroyImmediate(temp);
            return prefab;
        }

        private static void Block(GameObject parent, string name, Vector3 position, Vector3 size, Material mat)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent.transform, false);
            go.transform.localPosition = position;
            go.transform.localScale = size;
            go.GetComponent<Renderer>().sharedMaterial = mat;
            GameObjectUtility.SetStaticEditorFlags(go, StaticEditorFlags.BatchingStatic | StaticEditorFlags.ContributeGI);
        }

        private static Renderer Visual(GameObject parent, PrimitiveType type, string name, Vector3 localPos, Vector3 scale, Material mat)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = name;
            Object.DestroyImmediate(go.GetComponent<Collider>());
            go.transform.SetParent(parent.transform, false);
            go.transform.localPosition = localPos;
            go.transform.localScale = scale;
            var r = go.GetComponent<Renderer>();
            r.sharedMaterial = mat;
            return r;
        }

        private static T LoadOrCreate<T>(string path, System.Action<T> configureNew) where T : ScriptableObject
        {
            var existing = AssetDatabase.LoadAssetAtPath<T>(path);
            if (existing != null)
                return existing;

            var asset = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(asset, path);
            configureNew?.Invoke(asset);
            EditorUtility.SetDirty(asset);
            return asset;
        }

        private sealed class Materials
        {
            public readonly Material Ground = Lit("M_Ground", new Color(0.42f, 0.43f, 0.46f));
            public readonly Material Wall = Lit("M_Wall", new Color(0.3f, 0.31f, 0.35f));
            public readonly Material Cover = Lit("M_Cover", new Color(0.55f, 0.53f, 0.5f));
            public readonly Material Player = Lit("M_Player", new Color(0.2f, 0.55f, 1f));
            public readonly Material Enemy = Lit("M_Enemy", new Color(0.85f, 0.25f, 0.25f));
            public readonly Material Brute = Lit("M_EnemyBrute", new Color(0.55f, 0.12f, 0.35f));
            public readonly Material Accent = Lit("M_Accent", new Color(0.95f, 0.95f, 0.9f));
            public readonly Material Telegraph = Unlit("M_Telegraph", new Color(1f, 0.35f, 0.1f));
            public readonly Material Slash = Unlit("M_Slash", new Color(1f, 0.92f, 0.55f));
            public readonly Material Bolt = Unlit("M_Bolt", new Color(0.4f, 0.95f, 1f));

            private static Material Lit(string name, Color c) => Make(name, "Universal Render Pipeline/Lit", c);
            private static Material Unlit(string name, Color c) => Make(name, "Universal Render Pipeline/Unlit", c);

            private static Material Make(string name, string shaderName, Color color)
            {
                string path = $"{MaterialDir}/{name}.mat";
                var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
                if (mat == null)
                {
                    mat = new Material(Shader.Find(shaderName));
                    AssetDatabase.CreateAsset(mat, path);
                }
                mat.SetColor("_BaseColor", color);
                if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", 0.15f);
                EditorUtility.SetDirty(mat);
                return mat;
            }
        }
    }
}
