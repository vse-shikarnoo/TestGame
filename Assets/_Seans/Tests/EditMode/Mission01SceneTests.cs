using NUnit.Framework;
using Seans.Core;
using Seans.Missions;
using Seans.Puzzles;
using Seans.UI;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Seans.Tests
{
    public sealed class Mission01SceneTests
    {
        private const string ScenePath = "Assets/_Seans/Missions/Mission01/Scenes/Mission01_Awakening.unity";

        private Scene _scene;

        [SetUp]
        public void SetUp()
        {
            _scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        }

        [Test]
        public void Scene_HasWiredSystems()
        {
            SessionRuntime session = Find<SessionRuntime>();
            Mission01Controller controller = Find<Mission01Controller>();

            Assert.IsNotNull(session, "SessionRuntime is missing.");
            Assert.IsNotNull(controller, "Mission01Controller is missing.");
            Assert.AreSame(session, controller.session, "Mission01Controller.session is not wired.");
            Assert.IsNotNull(controller.mirrorPuzzle, "Mirror puzzle is missing.");
            Assert.IsNotNull(controller.dresserPuzzle, "Dresser puzzle is missing.");
            Assert.IsNotNull(controller.radioPuzzle, "Radio puzzle is missing.");
            Assert.IsNotNull(controller.aquariumPuzzle, "Aquarium puzzle is missing.");

            AssertPuzzle(controller.mirrorPuzzle, session, Mission01Puzzles.Mirror);
            AssertPuzzle(controller.dresserPuzzle, session, Mission01Puzzles.Dresser);
            AssertPuzzle(controller.radioPuzzle, session, Mission01Puzzles.Radio);
            AssertPuzzle(controller.aquariumPuzzle, session, Mission01Puzzles.Aquarium);
        }

        [Test]
        public void Scene_HasMirrorAndDresser()
        {
            Mission01Controller controller = Find<Mission01Controller>();
            Mission01SymbolPlate[] plates = FindAll<Mission01SymbolPlate>();
            Mission01DresserDial[] dials = FindAll<Mission01DresserDial>();

            Assert.AreEqual(4, plates.Length, "There must be four wallpaper symbols.");
            Assert.AreEqual(4, controller.symbolPlates.Length, "Controller does not reference all symbols.");
            Assert.IsNotNull(controller.mirrorSlide, "Mirror slide is not wired.");
            Assert.IsNotNull(controller.mirrorKey, "Mirror key is not wired.");
            Assert.IsNotNull(controller.drawerSlide, "Drawer slide is not wired.");
            Assert.IsNotNull(controller.dresserContents, "Dresser contents are not wired.");

            for (int i = 0; i < plates.Length; i++)
            {
                Assert.AreSame(controller, plates[i].controller, "Symbol plate controller is not wired.");
                Assert.IsNotNull(plates[i].plateRenderer, "Symbol plate renderer is not wired.");
            }

            Assert.AreEqual(2, dials.Length, "There must be two dresser dials.");
            for (int i = 0; i < dials.Length; i++)
            {
                Assert.AreSame(controller, dials[i].controller, "Dial controller is not wired.");
                Assert.IsNotNull(dials[i].label, "Dial label is not wired.");
            }
        }

        [Test]
        public void Scene_HasRadioAndAquarium()
        {
            Mission01Controller controller = Find<Mission01Controller>();
            Mission01RadioButton[] buttons = FindAll<Mission01RadioButton>();
            Mission01Aquarium aquarium = Find<Mission01Aquarium>();
            Mission01Floorboard floorboard = Find<Mission01Floorboard>();

            Assert.AreEqual(8, buttons.Length, "Radio must have eight frequency buttons.");
            for (int i = 0; i < buttons.Length; i++)
            {
                Assert.AreSame(controller, buttons[i].controller, "Radio button controller is not wired.");
                Assert.IsNotNull(buttons[i].buttonRenderer, "Radio button renderer is not wired.");
            }

            Assert.IsNotNull(controller.radioTone, "Radio tone player is not wired.");
            Assert.IsNotNull(controller.radioCrank, "Radio crank is not wired.");
            Assert.IsNotNull(controller.radioLamp, "Radio lamp is not wired.");
            Assert.IsNotNull(aquarium, "Aquarium is missing.");
            Assert.AreSame(controller, aquarium.controller, "Aquarium controller is not wired.");
            Assert.IsNotNull(aquarium.waterFill, "Aquarium water is not wired.");
            Assert.IsNotNull(aquarium.fish, "Aquarium fish is not wired.");
            Assert.IsNotNull(aquarium.key, "Aquarium key is not wired.");
            Assert.IsNotNull(floorboard, "Floorboard is missing.");
            Assert.AreSame(controller, floorboard.controller, "Floorboard controller is not wired.");
            Assert.IsNotNull(floorboard.board, "Floorboard board is not wired.");
        }

        [Test]
        public void Scene_HasDoorAndPhotoHook()
        {
            Mission01Controller controller = Find<Mission01Controller>();
            Mission01ExitDoor door = Find<Mission01ExitDoor>();
            Mission01PhotoHook photo = Find<Mission01PhotoHook>();

            Assert.IsNotNull(door, "Exit door is missing.");
            Assert.AreSame(controller, door.controller, "Exit door controller is not wired.");
            Assert.IsNotNull(controller.doorSlide, "Door slide is not wired.");
            Assert.IsNotNull(controller.corridor, "Corridor is not wired.");
            Assert.IsNotNull(photo, "Photo hook is missing.");
            Assert.AreSame(controller, photo.controller, "Photo hook controller is not wired.");
            Assert.IsNotNull(controller.photoHook, "Photo hook object is not wired.");
            Assert.IsFalse(controller.photoHook.activeSelf, "Photo hook must start hidden.");
        }

        [Test]
        public void Scene_HasWiredEchoUi()
        {
            Mission01Controller controller = Find<Mission01Controller>();
            Mission01EchoPanel echo = Find<Mission01EchoPanel>();
            JournalLogView log = Find<JournalLogView>();

            Assert.IsNotNull(echo, "Mission01EchoPanel is missing.");
            Assert.AreSame(controller, echo.controller, "Echo controller is not wired.");
            Assert.IsNotNull(echo.session, "Echo session is not wired.");
            Assert.IsNotNull(echo.statusText, "Echo status text is not wired.");
            Assert.IsNotNull(echo.paintingText, "Echo painting text is not wired.");
            Assert.IsNotNull(echo.safeText, "Echo safe text is not wired.");
            Assert.IsNotNull(echo.sheetText, "Echo sheet text is not wired.");
            Assert.IsNotNull(echo.archiveText, "Echo archive text is not wired.");
            Assert.IsNotNull(echo.findingsText, "Echo findings text is not wired.");

            Assert.IsNotNull(log, "JournalLogView is missing.");
            Assert.IsNotNull(log.label, "Journal label is not wired.");
            Assert.IsNotNull(Find<Canvas>(), "Echo canvas is missing.");
        }

        [Test]
        public void Scene_HasWiredPatientAndRoleSwitcher()
        {
            DemoFirstPersonController player = Find<DemoFirstPersonController>();
            RoleViewSwitcher switcher = Find<RoleViewSwitcher>();

            Assert.IsNotNull(player, "First-person controller is missing.");
            Assert.IsNotNull(player.GetComponent<CharacterController>(), "CharacterController is missing.");
            Assert.IsNotNull(player.playerCamera, "Player camera is not wired.");
            Assert.IsNotNull(switcher, "RoleViewSwitcher is missing.");
            Assert.IsNotNull(switcher.patientViewRoot, "Patient view root is not wired.");
            Assert.IsNotNull(switcher.echoViewRoot, "Echo view root is not wired.");
        }

        private static void AssertPuzzle(PuzzleController puzzle, SessionRuntime session, string expectedId)
        {
            Assert.IsNotNull(puzzle.step, "Puzzle step is missing for " + expectedId + ".");
            Assert.AreEqual(expectedId, puzzle.step.puzzleId, "Unexpected puzzle id.");
            Assert.AreSame(session, puzzle.session, "Puzzle session is not wired for " + expectedId + ".");
            Assert.IsFalse(puzzle.writeCheckpoint, "Mission puzzles must not write checkpoints on solve.");
            Assert.IsNotNull(puzzle.step.verifier, "Puzzle verifier is missing for " + expectedId + ".");
        }

        private T Find<T>() where T : Object
        {
            T[] all = FindAll<T>();
            return all.Length > 0 ? all[0] : null;
        }

        private T[] FindAll<T>() where T : Object
        {
            System.Collections.Generic.List<T> found = new System.Collections.Generic.List<T>();
            foreach (GameObject root in _scene.GetRootGameObjects())
            {
                found.AddRange(root.GetComponentsInChildren<T>(true));
            }

            return found.ToArray();
        }
    }
}
