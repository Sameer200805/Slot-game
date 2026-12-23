using System.IO;
using SlotGame.Audio;
using SlotGame.Core;
using SlotGame.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SlotGame.EditorTools
{
    /// <summary>Editor-only: builds the scene, symbol assets and reel prefab from Assets/UI.</summary>
    public static class SlotSceneBuilder
    {
        private const string ScenePath = "Assets/Scenes/Main.unity";

        // Positions are measured from the 816x624 cabinet art, relative to its centre.
        private static readonly float[] ReelX = { -125f, 5f, 135f };
        private const float ReelY = -39f;

        [MenuItem("Slot Game/1. Build Scene")]
        public static void BuildScene()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            foreach (var folder in new[] { "Prefabs", "Scenes", "UI/Generated" })
                Directory.CreateDirectory("Assets/" + folder);
            AssetDatabase.Refresh();

            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            Camera.main.clearFlags = CameraClearFlags.SolidColor;
            Camera.main.backgroundColor = Color.black;
            CreateEventSystem();

            var canvas = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvas.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvas.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(816, 624);
            scaler.matchWidthOrHeight = 1f;
            var root = canvas.transform;

            Picture(root, "Background", Load("background"), Vector2.zero, new Vector2(1920, 1080));
            var full = new Vector2(816, 624);
            Picture(root, "Cabinet", Load("cabinet"), Vector2.zero, full);
            Picture(root, "ReelStrips", Load("reel_strips"), Vector2.zero, full);

            var machine = new GameObject("SlotMachine").AddComponent<SlotMachine>();
            var reels = new Object[ReelX.Length];
            var prefab = CreateReelPrefab();
            for (int i = 0; i < ReelX.Length; i++)
            {
                var reel = (GameObject)PrefabUtility.InstantiatePrefab(prefab, root);
                reel.name = "Reel " + (i + 1);
                reel.GetComponent<RectTransform>().anchoredPosition = new Vector2(ReelX[i], ReelY);
                reels[i] = reel.GetComponent<Reel>();
            }
            SetArray(machine, "reels", reels);
            // Arguments: name, weight (chance), payout multiplier.
            SetArray(machine, "symbols", new Object[]
            {
                Symbol("cherry", 4, 5), Symbol("bell", 3, 10),
                Symbol("bar", 2, 30), Symbol("seven", 1, 100)
            });

            var lever = Picture(root, "Lever", Load("lever_up"), Vector2.zero, full);
            var leverButton = Clickable(root, "LeverHitArea", new Vector2(311, -119), new Vector2(92, 270));

            var frame = Load("frame");
            var balanceText = Label(Picture(root, "Credits", frame, new Vector2(-345, 260), new Vector2(190, 80)).transform, 22);
            var betText = Label(Picture(root, "Bet", frame, new Vector2(-345, 100), new Vector2(190, 80)).transform, 22);
            var betDown = ArrowButton(root, "arrow_left", new Vector2(-375, 30));
            var betUp = ArrowButton(root, "arrow_right", new Vector2(-315, 30));

            var spinImage = Picture(root, "SpinButton", frame, new Vector2(5, -258), new Vector2(240, 101));
            spinImage.raycastTarget = true;
            var spin = spinImage.gameObject.AddComponent<Button>();
            Label(spin.transform, 34).text = "SPIN";

            var messageText = Label(Picture(root, "Message", frame, new Vector2(5, -172), new Vector2(380, 70)).transform, 22);

            var panel = Picture(root, "RestartPanel", Load("panel"), Vector2.zero, new Vector2(520, 262));
            panel.raycastTarget = true;
            Label(panel.transform, 30).text = "Out of credits. Restart?\n\n\n";
            var yes = Picture(panel.transform, "Yes",
                Slice("yes_no", "yes", new Rect(70, 690 - 225, 372, 142)), new Vector2(0, -40), new Vector2(160, 61));
            yes.raycastTarget = true;
            var restart = yes.gameObject.AddComponent<Button>();
            panel.gameObject.SetActive(false);

            var view = canvas.AddComponent<SlotView>();
            Set(view, "machine", machine);
            Set(view, "spinButton", spin);
            Set(view, "leverButton", leverButton);
            Set(view, "betDownButton", betDown);
            Set(view, "betUpButton", betUp);
            Set(view, "restartButton", restart);
            Set(view, "restartPanel", panel.gameObject);
            Set(view, "balanceText", balanceText);
            Set(view, "betText", betText);
            Set(view, "messageText", messageText);
            Set(view, "lever", lever);
            Set(view, "leverUp", Load("lever_up"));
            Set(view, "leverDown", Load("lever_down"));

            var audio = machine.gameObject.AddComponent<SlotAudio>();
            Set(audio, "machine", machine);
            Set(audio, "spinClip", AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Sounds/spin.wav"));
            Set(audio, "winClip", AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Sounds/win.wav"));

            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            AssetDatabase.SaveAssets();
            Debug.Log("Scene built. Press Play to test.");
        }

        [MenuItem("Slot Game/2. Build WebGL")]
        public static void BuildWebGL()
        {
            // Uncompressed so that any simple web server can host the build.
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;
            var report = BuildPipeline.BuildPlayer(new[] { ScenePath }, "Build/WebGL",
                BuildTarget.WebGL, BuildOptions.None);
            Debug.Log("WebGL build: " + report.summary.result);
        }

        private static void CreateEventSystem()
        {
            var events = new GameObject("EventSystem", typeof(EventSystem));
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
            events.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
#else
            events.AddComponent<StandaloneInputModule>();
#endif
        }

        private static Sprite Load(string name)
        {
            string path = $"Assets/UI/{name}.png";
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.mipmapEnabled = false;
            importer.maxTextureSize = 2048;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        /// <summary>Cuts one region out of a sheet. Rect origin is bottom-left.</summary>
        private static Sprite Slice(string sheet, string name, Rect rect)
        {
            var texture = Load(sheet).texture;
            string path = $"Assets/UI/Generated/{name}.asset";
            AssetDatabase.DeleteAsset(path);
            var sprite = Sprite.Create(texture, rect, new Vector2(0.5f, 0.5f));
            AssetDatabase.CreateAsset(sprite, path);
            return sprite;
        }

        private static SymbolData Symbol(string name, int weight, int payout)
        {
            string path = $"Assets/Prefabs/{name}.asset";
            var sprite = Load(name);
            var symbol = AssetDatabase.LoadAssetAtPath<SymbolData>(path);
            if (symbol == null)
            {
                symbol = ScriptableObject.CreateInstance<SymbolData>();
                AssetDatabase.CreateAsset(symbol, path);
            }
            Set(symbol, "sprite", sprite);
            var so = new SerializedObject(symbol);
            so.FindProperty("weight").intValue = weight;
            so.FindProperty("payoutMultiplier").intValue = payout;
            so.ApplyModifiedProperties();
            return symbol;
        }

        private static GameObject CreateReelPrefab()
        {
            var root = new GameObject("Reel", typeof(RectTransform), typeof(RectMask2D), typeof(Reel));
            root.GetComponent<RectTransform>().sizeDelta = new Vector2(108, 210);
            var cells = new Object[4];
            for (int i = 0; i < cells.Length; i++)
                cells[i] = Picture(root.transform, "Cell " + i, null, Vector2.zero, new Vector2(96, 96));
            var reel = root.GetComponent<Reel>();
            SetArray(reel, "cells", cells);
            var so = new SerializedObject(reel);
            so.FindProperty("cellHeight").floatValue = 105f;
            so.ApplyModifiedProperties();

            var prefab = PrefabUtility.SaveAsPrefabAsset(root, "Assets/Prefabs/Reel.prefab");
            Object.DestroyImmediate(root);
            return prefab;
        }

        private static Image Picture(Transform parent, string name, Sprite sprite, Vector2 position, Vector2 size)
        {
            var image = new GameObject(name, typeof(RectTransform), typeof(Image)).GetComponent<Image>();
            image.transform.SetParent(parent, false);
            image.rectTransform.anchoredPosition = position;
            image.rectTransform.sizeDelta = size;
            image.sprite = sprite;
            image.raycastTarget = false;
            return image;
        }

        private static Button Clickable(Transform parent, string name, Vector2 position, Vector2 size)
        {
            var image = Picture(parent, name, null, position, size);
            image.color = Color.clear;
            image.raycastTarget = true;
            return image.gameObject.AddComponent<Button>();
        }

        // Each arrow sheet holds four states, top to bottom: normal, hover, pressed, disabled.
        private static Button ArrowButton(Transform parent, string sheet, Vector2 position)
        {
            var states = new Sprite[4];
            for (int i = 0; i < 4; i++)
                states[i] = Slice(sheet, $"{sheet}_{i}", new Rect(0, 768 - i * 256, 256, 256));

            var image = Picture(parent, sheet, states[0], position, new Vector2(60, 60));
            image.raycastTarget = true;
            var button = image.gameObject.AddComponent<Button>();
            button.transition = Selectable.Transition.SpriteSwap;
            button.spriteState = new SpriteState
            {
                highlightedSprite = states[1], pressedSprite = states[2], disabledSprite = states[3]
            };
            return button;
        }

        private static Text Label(Transform parent, int size)
        {
            var text = new GameObject("Text", typeof(RectTransform), typeof(Text)).GetComponent<Text>();
            text.transform.SetParent(parent, false);
            text.rectTransform.anchorMin = Vector2.zero;
            text.rectTransform.anchorMax = Vector2.one;
            text.rectTransform.sizeDelta = Vector2.zero;
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = size;
            text.fontStyle = FontStyle.Bold;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = Color.white;
            text.raycastTarget = false;
            return text;
        }

        private static void Set(Object target, string field, Object value)
        {
            var so = new SerializedObject(target);
            so.FindProperty(field).objectReferenceValue = value;
            so.ApplyModifiedProperties();
        }

        private static void SetArray(Object target, string field, Object[] values)
        {
            var so = new SerializedObject(target);
            var array = so.FindProperty(field);
            array.arraySize = values.Length;
            for (int i = 0; i < values.Length; i++)
                array.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
            so.ApplyModifiedProperties();
        }
    }
}
