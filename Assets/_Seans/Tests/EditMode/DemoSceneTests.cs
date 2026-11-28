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
    public sealed class DemoSceneTests
    {
        private const string ScenePath = "Assets/_Seans/Missions/Demo/Scenes/Demo_TwoWorlds.unity";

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
            PuzzleController puzzle = Find<PuzzleController>();

            Assert.IsNotNull(session, "SessionRuntime is missing.");
            Assert.IsNotNull(puzzle, "PuzzleController is missing.");
            Assert.IsNotNull(puzzle.step, "PuzzleController.step is not assigned.");
            Assert.AreSame(session, puzzle.session, "PuzzleController.session is not wired.");

            DemoBootstrap bootstrap = Find<DemoBootstrap>();
            Assert.IsNotNull(bootstrap, "DemoBootstrap is missing.");
            Assert.IsNotNull(bootstrap.rewardLight, "Reward light is not assigned.");
            Assert.IsNotNull(bootstrap.patientSwitch, "Patient switch is not assigned.");

            RoleViewSwitcher switcher = Find<RoleViewSwitcher>();
            Assert.IsNotNull(switcher, "RoleViewSwitcher is missing.");
            Assert.IsNotNull(switcher.patientViewRoot, "Patient view root is not assigned.");
            Assert.IsNotNull(switcher.echoViewRoot, "Echo view root is not assigned.");
        }

        [Test]
        public void Scene_HasWiredPatient()
        {
            DemoFirstPersonController controller = Find<DemoFirstPersonController>();
            Assert.IsNotNull(controller, "First-person controller is missing.");
            Assert.IsNotNull(controller.GetComponent<CharacterController>(), "CharacterController is missing.");
            Assert.IsNotNull(controller.playerCamera, "Player camera is not assigned.");
        }

        [Test]
        public void Scene_HasWiredEchoUi()
        {
            EchoPanelView echo = Find<EchoPanelView>();
            Assert.IsNotNull(echo, "EchoPanelView is missing.");
            Assert.IsNotNull(echo.latchButton, "Latch button is not assigned.");
            Assert.IsNotNull(echo.statusText, "Status text is not assigned.");
            Assert.IsNotNull(echo.findingsText, "Findings text is not assigned.");

            JournalLogView log = Find<JournalLogView>();
            Assert.IsNotNull(log, "JournalLogView is missing.");
            Assert.IsNotNull(log.label, "Journal label is not assigned.");

            Assert.IsNotNull(Find<Canvas>(), "Echo canvas is missing.");
        }

        [Test]
        public void Scene_HasWiredSwitch()
        {
            PatientSwitch patientSwitch = Find<PatientSwitch>();
            Assert.IsNotNull(patientSwitch, "PatientSwitch is missing.");
            Assert.IsNotNull(patientSwitch.puzzle, "PatientSwitch.puzzle is not assigned.");
            Assert.IsNotNull(patientSwitch.handle, "PatientSwitch.handle is not assigned.");
        }

        private T Find<T>() where T : Object
        {
            foreach (GameObject root in _scene.GetRootGameObjects())
            {
                T component = root.GetComponentInChildren<T>(true);
                if (component != null)
                {
                    return component;
                }
            }

            return null;
        }
    }
}
