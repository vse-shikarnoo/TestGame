using System;
using System.IO;
using Seans.Core;
using Seans.Missions;
using Seans.Puzzles;
using Seans.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Seans.Missions.Editor
{
    public static class DemoSceneBuilder
    {
        private const string DemoFolder = "Assets/_Seans/Missions/Demo";
        private const string DataFolder = DemoFolder + "/Data";
        private const string SceneFolder = DemoFolder + "/Scenes";
        private const string ScenePath = SceneFolder + "/Demo_TwoWorlds.unity";

        [MenuItem("Seans/Bootstrap/Build Demo Scene")]
        public static void BuildDemoScene()
        {
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                return;
            }

            EnsureFolder(DataFolder);
            EnsureFolder(SceneFolder);

            BothSidesVerifier verifier = LoadOrCreateAsset<BothSidesVerifier>(DataFolder + "/BothSidesVerifier.asset");
            FindingDefinition finding = LoadOrCreateAsset<FindingDefinition>(DataFolder + "/DemoFinding.asset");
            PuzzleStep puzzleStep = LoadOrCreateAsset<PuzzleStep>(DataFolder + "/DemoPuzzle.asset");

            finding.findingId = "finding.demo.circuit";
            finding.displayName = "Свет в палате";
            finding.value = "on";
            EditorUtility.SetDirty(finding);

            puzzleStep.puzzleId = "demo.two_worlds";
            puzzleStep.missionId = "demo";
            puzzleStep.designerNote = "Демо-пазл: Эхо открывает защёлку в 1932-м, Пациент включает рубильник в 1972-м.";
            puzzleStep.requiredInputs = new[]
            {
                new PuzzleInputRequirement { side = PlayerRole.Echo, key = "latch", value = "open" },
                new PuzzleInputRequirement { side = PlayerRole.Patient, key = "switch", value = "on" }
            };
            puzzleStep.verifier = verifier;
            puzzleStep.findingsOnSolve = new[] { finding };
            puzzleStep.eventsOnSolve = new[] { "demo.light_on" };
            EditorUtility.SetDirty(puzzleStep);

            AssetDatabase.SaveAssets();

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.35f, 0.35f, 0.4f);

            CreateLighting();
            CreateRoom();

            GameObject systems = new GameObject("DemoSystems");
            SessionRuntime session = systems.AddComponent<SessionRuntime>();
            PuzzleController puzzleController = systems.AddComponent<PuzzleController>();
            puzzleController.step = puzzleStep;
            puzzleController.session = session;

            DemoBootstrap bootstrap = systems.AddComponent<DemoBootstrap>();
            RoleViewSwitcher roleSwitcher = systems.AddComponent<RoleViewSwitcher>();

            GameObject patient = CreatePatient(out DemoFirstPersonController firstPerson);
            PatientSwitch patientSwitch = CreateSwitch(puzzleController, out Transform handle);
            Light rewardLight = CreateRewardLight();

            GameObject echoCanvas = CreateEchoCanvas(session, puzzleController);

            roleSwitcher.session = session;
            roleSwitcher.patientViewRoot = patient;
            roleSwitcher.echoViewRoot = echoCanvas;

            bootstrap.session = session;
            bootstrap.puzzle = puzzleController;
            bootstrap.rewardLight = rewardLight;
            bootstrap.patientSwitch = patientSwitch;
            bootstrap.roleSwitcher = roleSwitcher;

            patient.transform.position = new Vector3(0f, 0.05f, -2f);
            firstPerson.playerCamera = patient.GetComponentInChildren<Camera>();

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
            AddSceneToBuildSettings(ScenePath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log("[Seans] Demo scene built at " + ScenePath);
        }

        public static void BuildDemoSceneBatch()
        {
            try
            {
                BuildDemoScene();
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                EditorApplication.Exit(1);
            }
        }

        [MenuItem("Seans/Bootstrap/Delete Save")]
        public static void DeleteSave()
        {
            SaveService service = new SaveService();
            service.Delete();
            Debug.Log("[Seans] Save deleted: " + service.SavePath);
        }

        private static T LoadOrCreateAsset<T>(string path) where T : ScriptableObject
        {
            T asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<T>();
                AssetDatabase.CreateAsset(asset, path);
            }

            return asset;
        }

        private static void EnsureFolder(string folder)
        {
            if (AssetDatabase.IsValidFolder(folder))
            {
                return;
            }

            string parent = Path.GetDirectoryName(folder);
            string name = Path.GetFileName(folder);
            if (!string.IsNullOrEmpty(parent))
            {
                EnsureFolder(parent.Replace('\\', '/'));
            }

            AssetDatabase.CreateFolder(parent.Replace('\\', '/'), name);
        }

        private static void CreateLighting()
        {
            GameObject lightObject = new GameObject("Directional Light");
            Light light = lightObject.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.1f;
            light.color = new Color(1f, 0.95f, 0.85f);
            lightObject.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
        }

        private static void CreateRoom()
        {
            CreateCube("Floor", new Vector3(0f, -0.1f, 0f), new Vector3(6f, 0.2f, 6f));
            CreateCube("Wall_Back", new Vector3(0f, 1.5f, 3f), new Vector3(6f, 3f, 0.2f));
            CreateCube("Wall_Front", new Vector3(0f, 1.5f, -3f), new Vector3(6f, 3f, 0.2f));
            CreateCube("Wall_Left", new Vector3(-3f, 1.5f, 0f), new Vector3(0.2f, 3f, 6f));
            CreateCube("Wall_Right", new Vector3(3f, 1.5f, 0f), new Vector3(0.2f, 3f, 6f));
            CreateCube("Ceiling", new Vector3(0f, 3f, 0f), new Vector3(6f, 0.2f, 6f));
        }

        private static GameObject CreateCube(string name, Vector3 position, Vector3 scale)
        {
            GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cube.name = name;
            cube.transform.position = position;
            cube.transform.localScale = scale;
            return cube;
        }

        private static GameObject CreatePatient(out DemoFirstPersonController controller)
        {
            GameObject patient = new GameObject("Patient");
            patient.layer = 2;
            patient.transform.position = new Vector3(0f, 0.05f, -2f);

            CharacterController characterController = patient.AddComponent<CharacterController>();
            characterController.height = 1.8f;
            characterController.radius = 0.3f;
            characterController.center = new Vector3(0f, 0.9f, 0f);

            GameObject cameraObject = new GameObject("PlayerCamera");
            cameraObject.transform.SetParent(patient.transform, false);
            cameraObject.transform.localPosition = new Vector3(0f, 1.6f, 0f);
            Camera camera = cameraObject.AddComponent<Camera>();
            camera.tag = "MainCamera";
            camera.nearClipPlane = 0.05f;

            controller = patient.AddComponent<DemoFirstPersonController>();
            controller.playerCamera = camera;
            return patient;
        }

        private static PatientSwitch CreateSwitch(PuzzleController puzzle, out Transform handle)
        {
            GameObject switchObject = CreateCube(
                "PatientSwitch",
                new Vector3(0f, 1.4f, 2.85f),
                new Vector3(0.5f, 0.8f, 0.12f));

            PatientSwitch patientSwitch = switchObject.AddComponent<PatientSwitch>();
            patientSwitch.puzzle = puzzle;

            GameObject handleObject = CreateCube(
                "Handle",
                Vector3.zero,
                new Vector3(0.15f, 0.6f, 0.4f));

            handleObject.transform.SetParent(switchObject.transform, false);
            handleObject.transform.localPosition = new Vector3(0f, 0.1f, 0.6f);
            UnityEngine.Object.DestroyImmediate(handleObject.GetComponent<Collider>());
            handle = handleObject.transform;

            patientSwitch.handle = handle;
            return patientSwitch;
        }

        private static Light CreateRewardLight()
        {
            GameObject lightObject = new GameObject("RewardLight");
            lightObject.transform.position = new Vector3(0f, 2.6f, 0f);
            Light light = lightObject.AddComponent<Light>();
            light.type = LightType.Point;
            light.range = 8f;
            light.intensity = 3f;
            light.color = new Color(1f, 0.7f, 0.35f);
            light.shadows = LightShadows.None;
            light.enabled = false;
            return light;
        }

        private static GameObject CreateEchoCanvas(SessionRuntime session, PuzzleController puzzle)
        {
            GameObject canvasObject = new GameObject(
                "EchoView",
                typeof(Canvas),
                typeof(CanvasScaler),
                typeof(GraphicRaycaster));

            Canvas canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1200f, 675f);
            scaler.matchWidthOrHeight = 0.5f;

            Image background = CreateImage("Background", canvasObject.transform, new Color(0.06f, 0.07f, 0.09f, 1f));
            background.raycastTarget = false;
            Stretch(background.rectTransform);

            Text title = CreateText("Title", canvasObject.transform, "ЭХО · АРХИВ 1932", 34, TextAnchor.UpperLeft);
            SetRect(title.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(48f, -40f), new Vector2(900f, 60f));

            Text hint = CreateText("Hint", canvasObject.transform, "Tab — сменить роль. E — открыть защёлку. F9 — сбросить демо.", 20, TextAnchor.UpperLeft);
            hint.color = new Color(0.7f, 0.7f, 0.7f);
            SetRect(hint.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(48f, -105f), new Vector2(900f, 40f));

            Text status = CreateText("Status", canvasObject.transform, "Защёлка в 1932-м. Найдите вторую половину в 1972-м.", 22, TextAnchor.UpperLeft);
            SetRect(status.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(48f, -160f), new Vector2(900f, 60f));

            GameObject buttonObject = new GameObject("LatchButton", typeof(RectTransform), typeof(Image), typeof(Button));
            buttonObject.transform.SetParent(canvasObject.transform, false);
            Image buttonImage = buttonObject.GetComponent<Image>();
            buttonImage.color = new Color(0.2f, 0.35f, 0.5f, 1f);
            Button button = buttonObject.GetComponent<Button>();
            button.targetGraphic = buttonImage;
            SetRect(buttonObject.GetComponent<RectTransform>(), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(360f, 80f));

            Text buttonLabel = CreateText("Label", buttonObject.transform, "Открыть защёлку", 24, TextAnchor.MiddleCenter);
            Stretch(buttonLabel.rectTransform);

            Text journal = CreateText("Journal", canvasObject.transform, string.Empty, 18, TextAnchor.LowerLeft);
            SetRect(journal.rectTransform, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(48f, 48f), new Vector2(900f, 260f));

            Text findings = CreateText("Findings", canvasObject.transform, "Находки: —", 18, TextAnchor.LowerRight);
            SetRect(findings.rectTransform, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-48f, 48f), new Vector2(520f, 260f));

            EchoPanelView echo = canvasObject.AddComponent<EchoPanelView>();
            echo.session = session;
            echo.puzzle = puzzle;
            echo.latchButton = button;
            echo.statusText = status;
            echo.findingsText = findings;

            JournalLogView log = canvasObject.AddComponent<JournalLogView>();
            log.session = session;
            log.label = journal;

            CreateEventSystem();
            return canvasObject;
        }

        private static void CreateEventSystem()
        {
            GameObject eventSystemObject = new GameObject(
                "EventSystem",
                typeof(EventSystem),
                typeof(InputSystemUIInputModule));

            InputSystemUIInputModule module = eventSystemObject.GetComponent<InputSystemUIInputModule>();
            module.AssignDefaultActions();
        }

        private static Image CreateImage(string name, Transform parent, Color color)
        {
            GameObject imageObject = new GameObject(name, typeof(RectTransform), typeof(Image));
            imageObject.transform.SetParent(parent, false);
            Image image = imageObject.GetComponent<Image>();
            image.color = color;
            return image;
        }

        private static Text CreateText(string name, Transform parent, string content, int size, TextAnchor anchor)
        {
            GameObject textObject = new GameObject(name, typeof(RectTransform), typeof(Text));
            textObject.transform.SetParent(parent, false);
            Text text = textObject.GetComponent<Text>();
            text.text = content;
            text.font = GetBuiltinFont();
            text.fontSize = size;
            text.color = Color.white;
            text.alignment = anchor;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.raycastTarget = false;
            return text;
        }

        private static Font GetBuiltinFont()
        {
            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (font == null)
            {
                font = Font.CreateDynamicFontFromOSFont("Arial", 16);
            }

            return font;
        }

        private static void SetRect(
            RectTransform rect,
            Vector2 anchorMin,
            Vector2 anchorMax,
            Vector2 pivot,
            Vector2 anchoredPosition,
            Vector2 sizeDelta)
        {
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = pivot;
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = sizeDelta;
        }

        private static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        private static void AddSceneToBuildSettings(string scenePath)
        {
            EditorBuildSettingsScene[] scenes = EditorBuildSettings.scenes;
            for (int i = 0; i < scenes.Length; i++)
            {
                if (scenes[i].path == scenePath)
                {
                    return;
                }
            }

            EditorBuildSettingsScene[] updated = new EditorBuildSettingsScene[scenes.Length + 1];
            Array.Copy(scenes, updated, scenes.Length);
            updated[updated.Length - 1] = new EditorBuildSettingsScene(scenePath, true);
            EditorBuildSettings.scenes = updated;
        }
    }
}
