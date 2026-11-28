using Seans.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Seans.UI
{
    public sealed class RoleViewSwitcher : MonoBehaviour
    {
        public SessionRuntime session;
        public GameObject patientViewRoot;
        public GameObject echoViewRoot;
        public bool allowHotSeat = true;

        private void Start()
        {
            if (session == null)
            {
                session = FindFirstObjectByType<SessionRuntime>();
            }

            if (session != null)
            {
                session.RoleChanged += OnRoleChanged;
                Apply(session.State.Role);
            }
        }

        private void OnDestroy()
        {
            if (session != null)
            {
                session.RoleChanged -= OnRoleChanged;
            }
        }

        private void Update()
        {
            if (!allowHotSeat || session == null || Keyboard.current == null)
            {
                return;
            }

            if (Keyboard.current.tabKey.wasPressedThisFrame)
            {
                session.ToggleRole();
            }
        }

        private void OnRoleChanged()
        {
            Apply(session.State.Role);
        }

        private void Apply(PlayerRole role)
        {
            bool isPatient = role == PlayerRole.Patient;

            // Keep the patient camera alive so the Game view always has a rendering camera.
            // Only the player input is switched off while Echo is active.
            if (patientViewRoot != null)
            {
                IPlayerView playerView = patientViewRoot.GetComponentInChildren<IPlayerView>(true);
                if (playerView != null)
                {
                    playerView.SetInputEnabled(isPatient);
                }
                else
                {
                    Debug.LogWarning(
                        "[Seans.RoleViewSwitcher] IPlayerView not found under patientViewRoot.",
                        patientViewRoot);
                }
            }

            if (echoViewRoot != null)
            {
                echoViewRoot.SetActive(!isPatient);
            }

            Cursor.lockState = isPatient ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !isPatient;
        }
    }
}
