using Seans.Core;
using Seans.Puzzles;
using UnityEngine;

namespace Seans.Missions
{
    public sealed class PatientSwitch : MonoBehaviour, IInteractable
    {
        public PuzzleController puzzle;
        public Transform handle;
        public float onAngle = -35f;

        private bool _isOn;

        public string InteractionPrompt
        {
            get { return "Включить рубильник"; }
        }

        public void Interact(GameObject interactor)
        {
            if (_isOn || puzzle == null)
            {
                return;
            }

            _isOn = true;
            puzzle.SubmitInput(PlayerRole.Patient, "switch", "on");
            if (handle != null)
            {
                handle.localRotation = Quaternion.Euler(onAngle, 0f, 0f);
            }
        }

        public void SetOn(bool value)
        {
            _isOn = value;
            if (handle != null)
            {
                handle.localRotation = Quaternion.Euler(value ? onAngle : 0f, 0f, 0f);
            }
        }
    }
}
