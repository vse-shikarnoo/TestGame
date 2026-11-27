using Seans.Core;
using Seans.Puzzles;
using Seans.UI;
using UnityEngine;

namespace Seans.Missions
{
    public sealed class DemoBootstrap : MonoBehaviour
    {
        public SessionRuntime session;
        public PuzzleController puzzle;
        public Light rewardLight;
        public PatientSwitch patientSwitch;
        public RoleViewSwitcher roleSwitcher;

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
