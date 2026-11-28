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
    public static class Mission01SceneBuilder
    {
        private const string MissionFolder = "Assets/_Seans/Missions/Mission01";
        private const string DataFolder = MissionFolder + "/Data";
        private const string MaterialFolder = DataFolder + "/Materials";
        private const string SceneFolder = MissionFolder + "/Scenes";
        private const string ScenePath = SceneFolder + "/Mission01_Awakening.unity";

        [MenuItem("Seans/Bootstrap/Build Mission 01")]
        public static void BuildMission01Scene()
        {
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                return;
            }

            EnsureFolder(DataFolder);
            EnsureFolder(MaterialFolder);
            EnsureFolder(SceneFolder);

            MissionData data = BuildMissionData();
            Mats mats = BuildMaterials();

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.33f, 0.32f, 0.35f);
            RenderSettings.fog = false;

            CreateLighting();
            BuildRoom(mats);

            SceneRefs refs = new SceneRefs();
            BuildMirrorZone(refs, mats);
            BuildDresser(refs, mats);
            BuildShelf(mats);
            BuildBed(mats);
            BuildRadio(refs, mats);
            BuildAquarium(refs, mats);
            BuildDoor(refs, mats);

            GameObject patient = CreatePatient(out DemoFirstPersonController firstPerson);
            refs.Patient = patient.transform;
            refs.FirstPerson = firstPerson;

            GameObject systems = new GameObject("Mission01Systems");
            SessionRuntime session = systems.AddComponent<SessionRuntime>();
            PuzzleController mirrorPuzzle = AddPuzzle(systems, data.Mirror, session);
            PuzzleController dresserPuzzle = AddPuzzle(systems, data.Dresser, session);
            PuzzleController radioPuzzle = AddPuzzle(systems, data.Radio, session);
            PuzzleController aquariumPuzzle = AddPuzzle(systems, data.Aquarium, session);

            Mission01Controller controller = systems.AddComponent<Mission01Controller>();
            controller.session = session;
            controller.mirrorPuzzle = mirrorPuzzle;
            controller.dresserPuzzle = dresserPuzzle;
            controller.radioPuzzle = radioPuzzle;
            controller.aquariumPuzzle = aquariumPuzzle;
            controller.symbolPlates = refs.SymbolPlates;
            controller.mirrorSlide = refs.MirrorSlide;
            controller.drawerSlide = refs.DrawerSlide;
            controller.doorSlide = refs.DoorSlide;
            controller.mirrorKey = refs.MirrorKey;
            controller.dresserContents = refs.DresserContents;
            controller.dial1 = refs.Dial1;
            controller.dial2 = refs.Dial2;
            controller.radioCrank = refs.RadioCrank;
            controller.radioLamp = refs.RadioLamp;
            controller.aquarium = refs.Aquarium;
            controller.radioTone = refs.RadioTone;
            controller.corridor = refs.Corridor;
            controller.photoHook = refs.PhotoHook;

            RoleViewSwitcher roleSwitcher = systems.AddComponent<RoleViewSwitcher>();
            roleSwitcher.session = session;
            roleSwitcher.patientViewRoot = patient;
            GameObject echoCanvas = BuildEchoUi(refs, session, controller);
            roleSwitcher.echoViewRoot = echoCanvas;
            controller.echoPanel = refs.EchoPanel;
            WireController(controller, refs);

            patient.transform.position = new Vector3(0f, 0.05f, -1.6f);
            firstPerson.playerCamera = patient.GetComponentInChildren<Camera>();

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
            AddSceneToBuildSettings(ScenePath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log("[Seans] Mission 01 scene built at " + ScenePath);
        }

        public static void BuildMission01SceneBatch()
        {
            try
            {
                BuildMission01Scene();
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                EditorApplication.Exit(1);
            }
        }

        private sealed class MissionData
        {
            public PuzzleStep Mirror;
            public PuzzleStep Dresser;
            public PuzzleStep Radio;
            public PuzzleStep Aquarium;
        }

        private sealed class Mats
        {
            public Material Wall;
            public Material Floor;
            public Material Ceiling;
            public Material Wood;
            public Material DarkWood;
            public Material Metal;
            public Material Mirror;
            public Material Paper;
            public Material Glass;
            public Material Water;
            public Material Key;
            public Material Food;
            public Material Lamp;
            public Material Door;
            public Material Corridor;
            public Material Plate;
            public Material Radio;
            public Material Button;
            public Material Photo;
            public Material Fish;
        }

        private sealed class SceneRefs
        {
            public Mission01SlidingPart MirrorSlide;
            public GameObject MirrorKey;
            public Mission01SymbolPlate[] SymbolPlates;
            public Mission01SlidingPart DrawerSlide;
            public GameObject DresserContents;
            public Mission01DresserDial Dial1;
            public Mission01DresserDial Dial2;
            public Mission01PhotoHook PhotoHookComponent;
            public GameObject RadioCrank;
            public GameObject RadioLamp;
            public Mission01RadioButton[] RadioButtons;
            public Mission01RadioTone RadioTone;
            public Mission01Floorboard Floorboard;
            public Mission01Aquarium Aquarium;
            public Mission01SlidingPart DoorSlide;
            public Mission01ExitDoor ExitDoor;
            public GameObject Corridor;
            public GameObject PhotoHook;
            public Mission01EchoPanel EchoPanel;
            public DemoFirstPersonController FirstPerson;
            public Transform Patient;
        }

        private static MissionData BuildMissionData()
        {
            BothSidesVerifier bothSides = LoadOrCreateAsset<BothSidesVerifier>(DataFolder + "/BothSidesVerifier.asset");
            SequenceVerifier sequence = LoadOrCreateAsset<SequenceVerifier>(DataFolder + "/SequenceVerifier.asset");
            FindingDefinition film = LoadOrCreateAsset<FindingDefinition>(DataFolder + "/Finding_FilmRemembers.asset");

            film.findingId = "finding.m1.film";
            film.displayName = "Плёнка помнит всё";
            film.value = "film_remembers";
            film.designerNote = "Первая запись реестра сезона. Ключ сверки в миссиях 5 и 6.";
            EditorUtility.SetDirty(film);

            PuzzleStep mirror = LoadOrCreateAsset<PuzzleStep>(DataFolder + "/Puzzle_Mirror.asset");
            mirror.puzzleId = Mission01Puzzles.Mirror;
            mirror.missionId = "m1";
            mirror.designerNote = "Порядок символов на обоях: ворон, рыба, ключ, цветок. Подсказка — картина Эхо.";
            mirror.requiredInputs = new PuzzleInputRequirement[0];
            mirror.requiredSequences = new[]
            {
                new PuzzleSequenceRequirement
                {
                    side = PlayerRole.Patient,
                    key = "symbols",
                    values = new[] { "raven", "fish", "key", "flower" }
                }
            };
            mirror.verifier = sequence;
            mirror.findingsOnSolve = new FindingDefinition[0];
            mirror.flagsOnSolve = new[] { Mission01Flags.DresserKey };
            mirror.eventsOnSolve = new[] { "m1.mirror_open" };
            EditorUtility.SetDirty(mirror);

            PuzzleStep dresser = LoadOrCreateAsset<PuzzleStep>(DataFolder + "/Puzzle_Dresser.asset");
            dresser.puzzleId = Mission01Puzzles.Dresser;
            dresser.missionId = "m1";
            dresser.designerNote = "Код комода 6–4. Эхо считает ворон на картине, Пациент — флаконы на полке.";
            dresser.requiredInputs = new[]
            {
                new PuzzleInputRequirement { side = PlayerRole.Patient, key = "dial1", value = "6" },
                new PuzzleInputRequirement { side = PlayerRole.Patient, key = "dial2", value = "4" }
            };
            dresser.requiredSequences = new PuzzleSequenceRequirement[0];
            dresser.verifier = bothSides;
            dresser.findingsOnSolve = new FindingDefinition[0];
            dresser.flagsOnSolve = new[] { Mission01Flags.Notes, Mission01Flags.FishFood };
            dresser.eventsOnSolve = new[] { "m1.dresser_open" };
            EditorUtility.SetDirty(dresser);

            PuzzleStep radio = LoadOrCreateAsset<PuzzleStep>(DataFolder + "/Puzzle_Radio.asset");
            radio.puzzleId = Mission01Puzzles.Radio;
            radio.missionId = "m1";
            radio.designerNote = "Мелодия ре–ля–си–ре–до–ля–ми. Ноты видны Эхо на чистом листе.";
            radio.requiredInputs = new PuzzleInputRequirement[0];
            radio.requiredSequences = new[]
            {
                new PuzzleSequenceRequirement
                {
                    side = PlayerRole.Patient,
                    key = "melody",
                    values = new[] { "D", "A", "B", "D", "C", "A", "E" }
                }
            };
            radio.verifier = sequence;
            radio.findingsOnSolve = new[] { film };
            radio.flagsOnSolve = new[] { Mission01Flags.Film };
            radio.eventsOnSolve = new[] { "m1.radio_phrase" };
            EditorUtility.SetDirty(radio);

            PuzzleStep aquarium = LoadOrCreateAsset<PuzzleStep>(DataFolder + "/Puzzle_Aquarium.asset");
            aquarium.puzzleId = Mission01Puzzles.Aquarium;
            aquarium.missionId = "m1";
            aquarium.designerNote = "Покормить сухой аквариум и удержать руку 5 секунд. Рыба выплёвывает ключ.";
            aquarium.requiredInputs = new[]
            {
                new PuzzleInputRequirement { side = PlayerRole.Patient, key = "aquarium", value = "fed" }
            };
            aquarium.requiredSequences = new PuzzleSequenceRequirement[0];
            aquarium.verifier = bothSides;
            aquarium.findingsOnSolve = new FindingDefinition[0];
            aquarium.flagsOnSolve = new[] { Mission01Flags.RoomKey };
            aquarium.eventsOnSolve = new[] { "m1.aquarium_filled" };
            EditorUtility.SetDirty(aquarium);

            AssetDatabase.SaveAssets();
            return new MissionData
            {
                Mirror = mirror,
                Dresser = dresser,
                Radio = radio,
                Aquarium = aquarium
            };
        }

        private static Mats BuildMaterials()
        {
            return new Mats
            {
                Wall = CreateMaterial("M1_Wall", new Color(0.38f, 0.35f, 0.31f), 0f, 0.08f),
                Floor = CreateMaterial("M1_Floor", new Color(0.24f, 0.2f, 0.17f), 0f, 0.15f),
                Ceiling = CreateMaterial("M1_Ceiling", new Color(0.44f, 0.43f, 0.41f), 0f, 0.05f),
                Wood = CreateMaterial("M1_Wood", new Color(0.33f, 0.21f, 0.12f), 0f, 0.2f),
                DarkWood = CreateMaterial("M1_DarkWood", new Color(0.18f, 0.11f, 0.07f), 0f, 0.2f),
                Metal = CreateMaterial("M1_Metal", new Color(0.34f, 0.35f, 0.37f), 0.7f, 0.55f),
                Mirror = CreateMaterial("M1_Mirror", new Color(0.11f, 0.15f, 0.19f), 0.9f, 0.95f),
                Paper = CreateMaterial("M1_Paper", new Color(0.9f, 0.87f, 0.76f), 0f, 0.1f),
                Glass = CreateTransparentMaterial("M1_Glass", new Color(0.55f, 0.72f, 0.78f, 0.18f)),
                Water = CreateTransparentMaterial("M1_Water", new Color(0.12f, 0.38f, 0.62f, 0.55f)),
                Key = CreateMaterial("M1_Key", new Color(0.82f, 0.62f, 0.18f), 0.8f, 0.7f),
                Food = CreateMaterial("M1_Food", new Color(0.28f, 0.45f, 0.2f), 0f, 0.2f),
                Lamp = CreateEmissiveMaterial("M1_Lamp", new Color(1f, 0.62f, 0.24f)),
                Door = CreateMaterial("M1_Door", new Color(0.27f, 0.17f, 0.11f), 0f, 0.2f),
                Corridor = CreateMaterial("M1_Corridor", new Color(0.015f, 0.015f, 0.02f), 0f, 0.05f),
                Plate = CreateMaterial("M1_Plate", new Color(0.32f, 0.3f, 0.27f), 0.1f, 0.2f),
                Radio = CreateMaterial("M1_Radio", new Color(0.16f, 0.18f, 0.2f), 0.3f, 0.4f),
                Button = CreateMaterial("M1_Button", new Color(0.22f, 0.24f, 0.27f), 0.2f, 0.3f),
                Photo = CreateMaterial("M1_Photo", new Color(0.86f, 0.83f, 0.73f), 0f, 0.1f),
                Fish = CreateMaterial("M1_Fish", new Color(0.72f, 0.45f, 0.24f), 0.1f, 0.35f)
            };
        }

        private static void CreateLighting()
        {
            GameObject directional = new GameObject("Directional Light");
            Light sun = directional.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.intensity = 0.35f;
            sun.color = new Color(0.75f, 0.8f, 0.9f);
            sun.shadows = LightShadows.Soft;
            directional.transform.rotation = Quaternion.Euler(55f, -35f, 0f);

            CreatePointLight("WardLight", new Vector3(0f, 2.7f, 0f), new Color(1f, 0.82f, 0.62f), 2.4f, 12f);
            CreatePointLight("MirrorLight", new Vector3(-2.7f, 2.45f, 2.2f), new Color(0.95f, 0.75f, 0.5f), 1.2f, 6f);
            CreatePointLight("AquariumLight", new Vector3(3.1f, 2.3f, -1.5f), new Color(0.55f, 0.72f, 0.9f), 0.9f, 5f);
        }

        private static void CreatePointLight(string name, Vector3 position, Color color, float intensity, float range)
        {
            GameObject lightObject = new GameObject(name);
            lightObject.transform.position = position;
            Light light = lightObject.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = color;
            light.intensity = intensity;
            light.range = range;
            light.shadows = LightShadows.None;
        }

        private static void BuildRoom(Mats mats)
        {
            CreateCube("Floor", null, new Vector3(0f, -0.1f, 0f), new Vector3(8f, 0.2f, 7f), mats.Floor);
            CreateCube("Ceiling", null, new Vector3(0f, 3.1f, 0f), new Vector3(8f, 0.2f, 7f), mats.Ceiling);
            CreateCube("Wall_North", null, new Vector3(0f, 1.5f, 3.5f), new Vector3(8f, 3f, 0.2f), mats.Wall);
            CreateCube("Wall_South", null, new Vector3(0f, 1.5f, -3.5f), new Vector3(8f, 3f, 0.2f), mats.Wall);
            CreateCube("Wall_West", null, new Vector3(-4f, 1.5f, 0f), new Vector3(0.2f, 3f, 7f), mats.Wall);
            CreateCube("Wall_East", null, new Vector3(4f, 1.5f, 0f), new Vector3(0.2f, 3f, 7f), mats.Wall);
            CreateCube("Baseboard_North", null, new Vector3(0f, 0.12f, 3.38f), new Vector3(8f, 0.24f, 0.06f), mats.DarkWood);
        }

        private static GameObject CreatePatient(out DemoFirstPersonController controller)
        {
            GameObject patient = new GameObject("Patient");
            patient.layer = 2;
            patient.transform.position = new Vector3(0f, 0.05f, -1.6f);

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

        private static PuzzleController AddPuzzle(GameObject systems, PuzzleStep step, SessionRuntime session)
        {
            PuzzleController puzzle = systems.AddComponent<PuzzleController>();
            puzzle.step = step;
            puzzle.session = session;
            puzzle.saveOnSolve = true;
            puzzle.writeCheckpoint = false;
            return puzzle;
        }

        private static void BuildMirrorZone(SceneRefs refs, Mats mats)
        {
            GameObject zone = new GameObject("MirrorZone");

            CreateCube("MirrorFrame", zone.transform, new Vector3(-2.7f, 1.7f, 3.38f), new Vector3(1.5f, 2.2f, 0.08f), mats.Metal);
            CreateCube("MirrorNiche", zone.transform, new Vector3(-2.7f, 1.7f, 3.34f), new Vector3(1.2f, 1.7f, 0.02f), mats.Corridor, false);

            GameObject mirrorPanel = CreateEmpty("MirrorPanel", zone.transform, new Vector3(-2.7f, 1.7f, 3.29f));
            Mission01SlidingPart slide = mirrorPanel.AddComponent<Mission01SlidingPart>();
            slide.openOffset = new Vector3(-0.95f, 0f, 0f);
            CreateCube("MirrorGlass", mirrorPanel.transform, Vector3.zero, new Vector3(1.3f, 1.9f, 0.05f), mats.Mirror);
            refs.MirrorSlide = slide;

            GameObject key = CreateCube("MirrorKey", zone.transform, new Vector3(-2.7f, 1.2f, 3.24f), new Vector3(0.1f, 0.3f, 0.06f), mats.Key, false);
            key.SetActive(false);
            refs.MirrorKey = key;

            string[] symbols = { "raven", "fish", "key", "flower" };
            string[] names = { "Ворон", "Рыба", "Ключ", "Цветок" };
            float[] xs = { -0.9f, -0.1f, 0.7f, 1.5f };
            Mission01SymbolPlate[] plates = new Mission01SymbolPlate[symbols.Length];
            for (int i = 0; i < symbols.Length; i++)
            {
                GameObject plateRoot = CreateEmpty("Symbol_" + symbols[i], zone.transform, new Vector3(xs[i], 1.6f, 3.3f));
                GameObject plate = CreateCube("Plate", plateRoot.transform, Vector3.zero, new Vector3(0.5f, 0.5f, 0.06f), mats.Plate);
                CreateWorldText(
                    "Label",
                    plateRoot.transform,
                    names[i],
                    new Vector3(0f, 0f, -0.045f),
                    Quaternion.Euler(0f, 180f, 0f),
                    0.07f,
                    64,
                    new Color(0.95f, 0.93f, 0.85f),
                    TextAnchor.MiddleCenter);

                Mission01SymbolPlate symbolPlate = plateRoot.AddComponent<Mission01SymbolPlate>();
                symbolPlate.symbol = symbols[i];
                symbolPlate.displayName = names[i];
                symbolPlate.plateRenderer = plate.GetComponent<Renderer>();
                symbolPlate.idleColor = new Color(0.32f, 0.3f, 0.27f);
                symbolPlate.activeColor = new Color(0.9f, 0.7f, 0.25f);
                plates[i] = symbolPlate;
            }

            refs.SymbolPlates = plates;
        }

        private static void BuildDresser(SceneRefs refs, Mats mats)
        {
            GameObject dresser = CreateEmpty("Dresser", null, new Vector3(2.75f, 0f, 3.05f));
            CreateCube("Body", dresser.transform, new Vector3(0f, 0.55f, 0f), new Vector3(1.5f, 1.1f, 0.7f), mats.Wood);
            CreateCube("Top", dresser.transform, new Vector3(0f, 1.12f, 0f), new Vector3(1.62f, 0.06f, 0.8f), mats.DarkWood);

            GameObject drawer = CreateEmpty("Drawer", dresser.transform, new Vector3(0f, 0.55f, -0.38f));
            Mission01SlidingPart drawerSlide = drawer.AddComponent<Mission01SlidingPart>();
            drawerSlide.openOffset = new Vector3(0f, -0.04f, -0.38f);
            CreateCube("DrawerFront", drawer.transform, Vector3.zero, new Vector3(1.35f, 0.32f, 0.06f), mats.DarkWood);
            CreateCube("DrawerHandle", drawer.transform, new Vector3(0f, 0f, -0.05f), new Vector3(0.32f, 0.05f, 0.04f), mats.Metal, false);
            refs.DrawerSlide = drawerSlide;

            GameObject dial1 = CreateDial("Dial1", dresser.transform, new Vector3(-0.35f, 0.88f, -0.38f), 1, mats);
            GameObject dial2 = CreateDial("Dial2", dresser.transform, new Vector3(0.35f, 0.88f, -0.38f), 2, mats);
            refs.Dial1 = dial1.GetComponent<Mission01DresserDial>();
            refs.Dial2 = dial2.GetComponent<Mission01DresserDial>();

            GameObject contents = CreateEmpty("DresserContents", dresser.transform, new Vector3(0f, 1.18f, -0.05f));
            CreateCube("Notes", contents.transform, new Vector3(-0.32f, 0f, 0f), new Vector3(0.34f, 0.02f, 0.44f), mats.Paper, false);
            CreateCube("FishFood", contents.transform, new Vector3(0.28f, 0.06f, 0f), new Vector3(0.22f, 0.18f, 0.16f), mats.Food, false);
            contents.SetActive(false);
            refs.DresserContents = contents;

            GameObject photo = CreateEmpty("PhotoHook", dresser.transform, new Vector3(0.55f, 1.18f, -0.08f));
            CreateCube("Photo", photo.transform, Vector3.zero, new Vector3(0.28f, 0.02f, 0.34f), mats.Photo);
            refs.PhotoHookComponent = photo.AddComponent<Mission01PhotoHook>();
            photo.SetActive(false);
            refs.PhotoHook = photo;
        }

        private static GameObject CreateDial(string name, Transform parent, Vector3 localPosition, int index, Mats mats)
        {
            GameObject root = CreateEmpty(name, parent, localPosition);
            GameObject visual = CreateCube("Face", root.transform, Vector3.zero, new Vector3(0.22f, 0.22f, 0.06f), mats.Metal);
            TextMesh label = CreateWorldText(
                "Value",
                root.transform,
                "0",
                new Vector3(0f, 0f, -0.045f),
                Quaternion.Euler(0f, 180f, 0f),
                0.1f,
                64,
                new Color(0.95f, 0.92f, 0.8f),
                TextAnchor.MiddleCenter);

            Mission01DresserDial dial = root.AddComponent<Mission01DresserDial>();
            dial.dialIndex = index;
            dial.label = label;
            dial.value = 0;
            return root;
        }

        private static void BuildShelf(Mats mats)
        {
            GameObject shelf = CreateEmpty("Shelf", null, new Vector3(-3.75f, 1.45f, 0.4f));
            CreateCube("Board", shelf.transform, Vector3.zero, new Vector3(0.38f, 0.06f, 2.2f), mats.Wood);
            CreateCube("Lip", shelf.transform, new Vector3(0.18f, 0.06f, 0f), new Vector3(0.04f, 0.08f, 2.2f), mats.DarkWood, false);

            float[] zs = { -0.7f, -0.25f, 0.2f, 0.65f };
            for (int i = 0; i < zs.Length; i++)
            {
                CreateCylinder(
                    "Flask_" + (i + 1),
                    shelf.transform,
                    new Vector3(0.02f, 0.18f, zs[i]),
                    new Vector3(0.1f, 0.18f, 0.1f),
                    mats.Glass);
                CreateCylinder(
                    "FlaskLiquid_" + (i + 1),
                    shelf.transform,
                    new Vector3(0.02f, 0.13f, zs[i]),
                    new Vector3(0.08f, 0.1f, 0.08f),
                    mats.Food);
            }
        }

        private static void BuildBed(Mats mats)
        {
            GameObject bed = CreateEmpty("Bed", null, new Vector3(3.15f, 0f, 1.35f));
            CreateCube("Frame", bed.transform, new Vector3(0f, 0.25f, 0f), new Vector3(1.4f, 0.5f, 2.2f), mats.DarkWood);
            CreateCube("Mattress", bed.transform, new Vector3(0f, 0.55f, 0f), new Vector3(1.3f, 0.18f, 2.0f), mats.Paper);
            CreateCube("Pillow", bed.transform, new Vector3(0f, 0.68f, -0.72f), new Vector3(0.72f, 0.12f, 0.36f), mats.Paper, false);
            CreateCube("Blanket", bed.transform, new Vector3(0f, 0.66f, 0.38f), new Vector3(1.24f, 0.08f, 1.15f), mats.Plate, false);
        }

        private static void BuildRadio(SceneRefs refs, Mats mats)
        {
            GameObject table = CreateEmpty("RadioTable", null, new Vector3(-3.1f, 0f, -1.5f));
            CreateCube("TableTop", table.transform, new Vector3(0f, 0.9f, 0f), new Vector3(1.0f, 0.06f, 1.0f), mats.Wood);
            CreateCube("LegA", table.transform, new Vector3(-0.4f, 0.45f, -0.4f), new Vector3(0.08f, 0.9f, 0.08f), mats.DarkWood);
            CreateCube("LegB", table.transform, new Vector3(0.4f, 0.45f, -0.4f), new Vector3(0.08f, 0.9f, 0.08f), mats.DarkWood);
            CreateCube("LegC", table.transform, new Vector3(-0.4f, 0.45f, 0.4f), new Vector3(0.08f, 0.9f, 0.08f), mats.DarkWood);
            CreateCube("LegD", table.transform, new Vector3(0.4f, 0.45f, 0.4f), new Vector3(0.08f, 0.9f, 0.08f), mats.DarkWood);

            GameObject radio = CreateEmpty("Radio", table.transform, new Vector3(0f, 1.15f, 0f));
            CreateCube("Body", radio.transform, Vector3.zero, new Vector3(0.65f, 0.45f, 0.5f), mats.Radio);
            CreateCube("Speaker", radio.transform, new Vector3(0.34f, 0.04f, -0.15f), new Vector3(0.02f, 0.25f, 0.2f), mats.DarkWood, false);
            AudioSource source = radio.AddComponent<AudioSource>();
            source.playOnAwake = false;
            Mission01RadioTone tone = radio.AddComponent<Mission01RadioTone>();
            refs.RadioTone = tone;

            string[] notes = { "C", "D", "E", "F", "G", "A", "B", "C5" };
            string[] names = { "до", "ре", "ми", "фа", "соль", "ля", "си", "до²" };
            float[] zs = { -0.3f, -0.1f, 0.1f, 0.3f };
            Mission01RadioButton[] radioButtons = new Mission01RadioButton[notes.Length];
            for (int i = 0; i < notes.Length; i++)
            {
                int column = i % 4;
                int row = i / 4;
                float y = row == 0 ? 0.1f : -0.1f;
                GameObject buttonRoot = CreateEmpty("RadioButton_" + names[i], radio.transform, new Vector3(0.36f, y, zs[column]));
                GameObject button = CreateCube("Button", buttonRoot.transform, Vector3.zero, new Vector3(0.05f, 0.14f, 0.16f), mats.Button);
                CreateWorldText(
                    "Label",
                    buttonRoot.transform,
                    names[i],
                    new Vector3(0.04f, 0f, 0f),
                    Quaternion.Euler(0f, 90f, 0f),
                    0.045f,
                    64,
                    new Color(0.95f, 0.92f, 0.82f),
                    TextAnchor.MiddleCenter);

                Mission01RadioButton radioButton = buttonRoot.AddComponent<Mission01RadioButton>();
                radioButton.note = notes[i];
                radioButton.displayName = names[i];
                radioButton.buttonRenderer = button.GetComponent<Renderer>();
                radioButton.idleColor = new Color(0.22f, 0.24f, 0.27f);
                radioButton.activeColor = new Color(0.95f, 0.72f, 0.3f);
                radioButtons[i] = radioButton;
            }

            refs.RadioButtons = radioButtons;

            GameObject crank = CreateEmpty("RadioCrank", radio.transform, new Vector3(0.34f, 0.02f, 0.36f));
            CreateCube("CrankArm", crank.transform, new Vector3(0f, 0f, 0.05f), new Vector3(0.03f, 0.03f, 0.14f), mats.Metal, false);
            CreateCube("CrankHandle", crank.transform, new Vector3(0f, 0.05f, 0.1f), new Vector3(0.03f, 0.12f, 0.03f), mats.Metal, false);
            crank.SetActive(false);
            refs.RadioCrank = crank;

            GameObject lamp = CreateEmpty("RadioLamp", radio.transform, new Vector3(0.34f, 0.17f, 0.36f));
            CreateCube("Bulb", lamp.transform, Vector3.zero, new Vector3(0.06f, 0.06f, 0.06f), mats.Lamp, false);
            GameObject lampLightObject = new GameObject("LampLight");
            lampLightObject.transform.SetParent(lamp.transform, false);
            Light lampLight = lampLightObject.AddComponent<Light>();
            lampLight.type = LightType.Point;
            lampLight.color = new Color(1f, 0.65f, 0.25f);
            lampLight.intensity = 1.2f;
            lampLight.range = 2.5f;
            lampLight.shadows = LightShadows.None;
            lamp.SetActive(false);
            refs.RadioLamp = lamp;

            GameObject board = CreateEmpty("Floorboard", null, new Vector3(-2.45f, 0.02f, -0.55f));
            CreateCube("Gap", board.transform, new Vector3(0f, -0.015f, 0f), new Vector3(0.72f, 0.02f, 0.5f), mats.Corridor, false);
            GameObject boardVisual = CreateCube("Board", board.transform, new Vector3(0f, 0.015f, 0f), new Vector3(0.7f, 0.04f, 0.46f), mats.Wood);
            Mission01Floorboard floorboard = board.AddComponent<Mission01Floorboard>();
            floorboard.board = boardVisual.transform;
            refs.Floorboard = floorboard;
        }

        private static void BuildAquarium(SceneRefs refs, Mats mats)
        {
            GameObject root = CreateEmpty("Aquarium", null, new Vector3(3.35f, 0f, -1.7f));
            CreateCube("Stand", root.transform, new Vector3(0f, 0.35f, 0f), new Vector3(1.0f, 0.7f, 1.2f), mats.Wood);
            CreateCube("StandTop", root.transform, new Vector3(0f, 0.72f, 0f), new Vector3(1.08f, 0.06f, 1.28f), mats.DarkWood);

            GameObject tank = CreateEmpty("Tank", root.transform, new Vector3(0f, 0.75f, 0f));
            Mission01Aquarium aquarium = tank.AddComponent<Mission01Aquarium>();
            CreateCube("Glass", tank.transform, new Vector3(0f, 0.35f, 0f), new Vector3(0.82f, 0.7f, 1.02f), mats.Glass);
            CreateCube("Gravel", tank.transform, new Vector3(0f, 0.03f, 0f), new Vector3(0.78f, 0.04f, 0.98f), mats.DarkWood, false);

            GameObject water = CreateCube("Water", tank.transform, new Vector3(0f, 0.01f, 0f), new Vector3(0.72f, 0.01f, 0.92f), mats.Water, false);
            water.SetActive(false);
            aquarium.waterFill = water.transform;
            aquarium.fullWaterHeight = 0.56f;
            aquarium.waterSize = new Vector3(0.72f, 1f, 0.92f);

            GameObject fish = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            fish.name = "Fish";
            fish.transform.SetParent(tank.transform, false);
            fish.transform.localPosition = new Vector3(0f, 0.3f, 0.05f);
            fish.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            fish.transform.localScale = new Vector3(0.12f, 0.08f, 0.28f);
            fish.GetComponent<Renderer>().sharedMaterial = mats.Fish;
            UnityEngine.Object.DestroyImmediate(fish.GetComponent<Collider>());
            fish.SetActive(false);
            aquarium.fish = fish;

            GameObject key = CreateCube("AquariumKey", tank.transform, new Vector3(0f, 0.16f, 0.3f), new Vector3(0.1f, 0.02f, 0.22f), mats.Key, false);
            key.SetActive(false);
            aquarium.key = key;

            refs.Aquarium = aquarium;
        }

        private static void BuildDoor(SceneRefs refs, Mats mats)
        {
            GameObject door = CreateEmpty("ExitDoor", null, new Vector3(0f, 1.1f, -3.38f));
            Mission01SlidingPart slide = door.AddComponent<Mission01SlidingPart>();
            slide.openOffset = new Vector3(1.35f, 0f, 0f);
            CreateCube("DoorPanel", door.transform, Vector3.zero, new Vector3(1.2f, 2.2f, 0.08f), mats.Door);
            CreateCube("DoorHandle", door.transform, new Vector3(-0.42f, 0f, 0.06f), new Vector3(0.08f, 0.08f, 0.08f), mats.Metal, false);
            refs.ExitDoor = door.AddComponent<Mission01ExitDoor>();
            refs.DoorSlide = slide;

            GameObject corridor = CreateEmpty("Corridor", null, new Vector3(0f, 1.1f, -3.44f));
            CreateCube("CorridorBack", corridor.transform, Vector3.zero, new Vector3(1.26f, 2.2f, 0.02f), mats.Corridor, false);
            CreateWorldText(
                "CorridorLabel",
                corridor.transform,
                "КОРИДОР",
                new Vector3(0f, 0.45f, 0.02f),
                Quaternion.identity,
                0.09f,
                64,
                new Color(0.55f, 0.55f, 0.58f),
                TextAnchor.MiddleCenter);
            corridor.SetActive(false);
            refs.Corridor = corridor;
        }

        private static void WireController(Mission01Controller controller, SceneRefs refs)
        {
            if (refs.SymbolPlates != null)
            {
                for (int i = 0; i < refs.SymbolPlates.Length; i++)
                {
                    if (refs.SymbolPlates[i] != null)
                    {
                        refs.SymbolPlates[i].controller = controller;
                    }
                }
            }

            if (refs.Dial1 != null)
            {
                refs.Dial1.controller = controller;
            }

            if (refs.Dial2 != null)
            {
                refs.Dial2.controller = controller;
            }

            if (refs.RadioButtons != null)
            {
                for (int i = 0; i < refs.RadioButtons.Length; i++)
                {
                    if (refs.RadioButtons[i] != null)
                    {
                        refs.RadioButtons[i].controller = controller;
                    }
                }
            }

            if (refs.Floorboard != null)
            {
                refs.Floorboard.controller = controller;
            }

            if (refs.Aquarium != null)
            {
                refs.Aquarium.controller = controller;
            }

            if (refs.ExitDoor != null)
            {
                refs.ExitDoor.controller = controller;
            }

            if (refs.PhotoHookComponent != null)
            {
                refs.PhotoHookComponent.controller = controller;
            }
        }

        private static GameObject BuildEchoUi(SceneRefs refs, SessionRuntime session, Mission01Controller controller)
        {
            GameObject canvasObject = new GameObject(
                "Mission01EchoView",
                typeof(Canvas),
                typeof(CanvasScaler),
                typeof(GraphicRaycaster));

            Canvas canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1200f, 675f);
            scaler.matchWidthOrHeight = 0.5f;

            Image background = CreateImage("Background", canvasObject.transform, new Color(0.05f, 0.06f, 0.08f, 1f));
            background.raycastTarget = false;
            Stretch(background.rectTransform);

            Text title = CreateText("Title", canvasObject.transform, "ЭХО · АРХИВ 1932 · ПАЛАТА №7", 32, TextAnchor.UpperLeft);
            SetRect(title.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(40f, -26f), new Vector2(1120f, 44f));

            Text hint = CreateText(
                "Hint",
                canvasObject.transform,
                "Tab — вернуться к Пациенту. Читайте вслух: порядок, числа и ноты.",
                18,
                TextAnchor.UpperLeft);
            hint.color = new Color(0.68f, 0.68f, 0.66f);
            SetRect(hint.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(40f, -74f), new Vector2(1120f, 28f));

            Text status = CreateText("Status", canvasObject.transform, string.Empty, 20, TextAnchor.UpperLeft);
            status.color = new Color(0.95f, 0.86f, 0.62f);
            SetRect(status.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(40f, -108f), new Vector2(1120f, 30f));

            Text archive = CreatePanel("ArchivePanel", canvasObject.transform, new Vector2(40f, -150f), new Vector2(350f, 370f));
            Text painting = CreatePanel("PaintingPanel", canvasObject.transform, new Vector2(410f, -150f), new Vector2(390f, 370f));

            Image rightPanel = CreateImage("ControlsPanel", canvasObject.transform, new Color(0.1f, 0.12f, 0.15f, 0.96f));
            rightPanel.raycastTarget = false;
            SetRect(rightPanel.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(820f, -150f), new Vector2(340f, 370f));

            Text safe = CreateText("SafeText", rightPanel.transform, string.Empty, 18, TextAnchor.UpperLeft);
            SetRect(safe.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -16f), new Vector2(-32f, 170f));

            Text sheet = CreateText("SheetText", rightPanel.transform, string.Empty, 18, TextAnchor.UpperLeft);
            SetRect(sheet.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -196f), new Vector2(-32f, 158f));

            Text findings = CreatePanel("FindingsPanel", canvasObject.transform, new Vector2(40f, -535f), new Vector2(550f, 112f));
            Text journal = CreatePanel("JournalPanel", canvasObject.transform, new Vector2(610f, -535f), new Vector2(550f, 112f));

            Mission01EchoPanel echo = canvasObject.AddComponent<Mission01EchoPanel>();
            echo.controller = controller;
            echo.session = session;
            echo.statusText = status;
            echo.paintingText = painting;
            echo.safeText = safe;
            echo.sheetText = sheet;
            echo.archiveText = archive;
            echo.findingsText = findings;
            refs.EchoPanel = echo;

            JournalLogView log = canvasObject.AddComponent<JournalLogView>();
            log.session = session;
            log.label = journal;
            log.maxLines = 4;

            CreateEventSystem();
            return canvasObject;
        }

        private static Text CreatePanel(string name, Transform parent, Vector2 anchoredPosition, Vector2 size)
        {
            Image panel = CreateImage(name, parent, new Color(0.1f, 0.12f, 0.15f, 0.96f));
            panel.raycastTarget = false;
            SetRect(
                panel.rectTransform,
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                anchoredPosition,
                size);

            Text body = CreateText("Text", panel.transform, string.Empty, 18, TextAnchor.UpperLeft);
            SetRect(
                body.rectTransform,
                Vector2.zero,
                Vector2.one,
                new Vector2(0.5f, 0.5f),
                Vector2.zero,
                new Vector2(-32f, -32f));
            body.rectTransform.offsetMin = new Vector2(16f, 16f);
            body.rectTransform.offsetMax = new Vector2(-16f, -16f);
            return body;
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
            text.color = new Color(0.9f, 0.89f, 0.85f);
            text.alignment = anchor;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.raycastTarget = false;
            return text;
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

        private static Material CreateMaterial(string name, Color color, float metallic, float smoothness)
        {
            string path = MaterialFolder + "/" + name + ".mat";
            Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null)
            {
                shader = Shader.Find("Standard");
            }

            if (material == null)
            {
                material = new Material(shader);
                AssetDatabase.CreateAsset(material, path);
            }
            else if (material.shader != shader)
            {
                material.shader = shader;
            }

            material.color = color;
            if (material.HasProperty("_BaseColor"))
            {
                material.SetColor("_BaseColor", color);
            }

            if (material.HasProperty("_Metallic"))
            {
                material.SetFloat("_Metallic", metallic);
            }

            if (material.HasProperty("_Smoothness"))
            {
                material.SetFloat("_Smoothness", smoothness);
            }

            material.SetFloat("_Surface", 0f);
            material.SetFloat("_ZWrite", 1f);
            material.DisableKeyword("_SURFACE_TYPE_TRANSPARENT");
            material.renderQueue = (int)RenderQueue.Geometry;
            EditorUtility.SetDirty(material);
            return material;
        }

        private static Material CreateTransparentMaterial(string name, Color color)
        {
            string path = MaterialFolder + "/" + name + ".mat";
            Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
            Shader shader = Shader.Find("Universal Render Pipeline/Unlit");
            if (shader == null)
            {
                shader = Shader.Find("Unlit/Color");
            }

            if (material == null)
            {
                material = new Material(shader);
                AssetDatabase.CreateAsset(material, path);
            }
            else if (material.shader != shader)
            {
                material.shader = shader;
            }

            material.color = color;
            if (material.HasProperty("_BaseColor"))
            {
                material.SetColor("_BaseColor", color);
            }

            material.SetFloat("_Surface", 1f);
            material.SetFloat("_Blend", 0f);
            material.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            material.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            material.SetFloat("_ZWrite", 0f);
            material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            material.renderQueue = (int)RenderQueue.Transparent;
            EditorUtility.SetDirty(material);
            return material;
        }

        private static Material CreateEmissiveMaterial(string name, Color color)
        {
            Material material = CreateMaterial(name, color, 0f, 0.4f);
            material.EnableKeyword("_EMISSION");
            if (material.HasProperty("_EmissionColor"))
            {
                material.SetColor("_EmissionColor", color * 2.5f);
            }

            material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
            EditorUtility.SetDirty(material);
            return material;
        }

        private static GameObject CreateCube(
            string name,
            Transform parent,
            Vector3 localPosition,
            Vector3 localScale,
            Material material,
            bool collider = true)
        {
            GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cube.name = name;
            if (parent != null)
            {
                cube.transform.SetParent(parent, false);
            }

            cube.transform.localPosition = localPosition;
            cube.transform.localScale = localScale;
            if (material != null)
            {
                cube.GetComponent<Renderer>().sharedMaterial = material;
            }

            if (!collider)
            {
                UnityEngine.Object.DestroyImmediate(cube.GetComponent<Collider>());
            }

            return cube;
        }

        private static GameObject CreateCylinder(
            string name,
            Transform parent,
            Vector3 localPosition,
            Vector3 localScale,
            Material material,
            bool collider = false)
        {
            GameObject cylinder = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            cylinder.name = name;
            if (parent != null)
            {
                cylinder.transform.SetParent(parent, false);
            }

            cylinder.transform.localPosition = localPosition;
            cylinder.transform.localScale = localScale;
            if (material != null)
            {
                cylinder.GetComponent<Renderer>().sharedMaterial = material;
            }

            if (!collider)
            {
                UnityEngine.Object.DestroyImmediate(cylinder.GetComponent<Collider>());
            }

            return cylinder;
        }

        private static GameObject CreateEmpty(string name, Transform parent, Vector3 localPosition)
        {
            GameObject empty = new GameObject(name);
            if (parent != null)
            {
                empty.transform.SetParent(parent, false);
            }

            empty.transform.localPosition = localPosition;
            return empty;
        }

        private static TextMesh CreateWorldText(
            string name,
            Transform parent,
            string content,
            Vector3 localPosition,
            Quaternion localRotation,
            float characterSize,
            int fontSize,
            Color color,
            TextAnchor anchor)
        {
            GameObject textObject = new GameObject(name);
            textObject.transform.SetParent(parent, false);
            textObject.transform.localPosition = localPosition;
            textObject.transform.localRotation = localRotation;

            TextMesh text = textObject.AddComponent<TextMesh>();
            text.text = content;
            text.font = GetBuiltinFont();
            text.fontSize = fontSize;
            text.characterSize = characterSize;
            text.anchor = anchor;
            text.alignment = TextAlignment.Center;
            text.color = color;

            MeshRenderer renderer = textObject.GetComponent<MeshRenderer>();
            if (renderer != null && text.font != null)
            {
                renderer.sharedMaterial = text.font.material;
            }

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
