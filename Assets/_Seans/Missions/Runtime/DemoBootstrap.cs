using Seans.Core;
using Seans.Puzzles;
using Seans.UI;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace Seans.Missions
{
    public sealed class DemoBootstrap : MonoBehaviour
    {
        public SessionRuntime session;
        public PuzzleController puzzle;
        public Light rewardLight;
        public PatientSwitch patientSwitch;
        public RoleViewSwitcher roleSwitcher;

        private GUIStyle _hintStyle;

        private void Start()
        {
            if (session == null)
            {
                session = FindFirstObjectByType<SessionRuntime>();
            }

            if (puzzle != null)
            {
                puzzle.Solved += OnPuzzleSolved;
            }

            if (session != null && puzzle != null && puzzle.Step != null &&
                session.IsPuzzleSolved(puzzle.Step.puzzleId))
            {
                ApplySolvedVisuals();
            }
        }

        private void Update()
        {
            if (Keyboard.current != null && Keyboard.current.f9Key.wasPressedThisFrame)
            {
                ResetDemo();
            }
        }

        private void OnGUI()
        {
            if (_hintStyle == null)
            {
                _hintStyle = new GUIStyle(GUI.skin.label)
                {
                    fontSize = 20,
                    alignment = TextAnchor.UpperRight
                };
                _hintStyle.normal.textColor = new Color(1f, 1f, 1f, 0.7f);
            }

            GUI.Label(
                new Rect(Screen.width - 430f, 10f, 420f, 30f),
                "F9 — сбросить демо",
                _hintStyle);
        }

        public void ResetDemo()
        {
            if (session != null)
            {
                session.ResetSave();
            }

            Scene active = SceneManager.GetActiveScene();
            if (active.buildIndex >= 0)
            {
                SceneManager.LoadScene(active.buildIndex);
            }
            else
            {
                SceneManager.LoadScene(active.name);
            }
        }

        private void OnDestroy()
        {
            if (puzzle != null)
            {
                puzzle.Solved -= OnPuzzleSolved;
            }
        }

        private void OnPuzzleSolved()
        {
            ApplySolvedVisuals();
        }

        private void ApplySolvedVisuals()
        {
            if (rewardLight != null)
            {
                rewardLight.enabled = true;
            }

            if (patientSwitch != null)
            {
                patientSwitch.SetOn(true);
            }
        }
    }
}
