using Seans.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Seans.Missions
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class DemoFirstPersonController : MonoBehaviour, IPlayerView
    {
        public Camera playerCamera;
        public float moveSpeed = 3.5f;
        public float lookSensitivity = 0.12f;
        public float interactDistance = 3f;
        public LayerMask interactMask = ~(1 << 2);

        private CharacterController _controller;
        private float _pitch;
        private float _verticalVelocity;
        private string _prompt;
        private GUIStyle _promptStyle;
        private IHoldInteractable _activeHold;

        private void Awake()
        {
            _controller = GetComponent<CharacterController>();
            if (playerCamera == null)
            {
                playerCamera = GetComponentInChildren<Camera>();
            }
        }

        private void OnEnable()
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        private void OnDisable()
        {
            CancelActiveHold();
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        public void SetInputEnabled(bool value)
        {
            enabled = value;
        }

        private void Update()
        {
            if (Keyboard.current == null || Mouse.current == null)
            {
                return;
            }

            if (Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }

            if (Cursor.lockState != CursorLockMode.Locked)
            {
                CancelActiveHold();
                if (Mouse.current.leftButton.wasPressedThisFrame)
                {
                    Cursor.lockState = CursorLockMode.Locked;
                    Cursor.visible = false;
                }

                _prompt = string.Empty;
                return;
            }

            Look();
            Move();
            UpdateInteraction();
        }

        private void Look()
        {
            Vector2 delta = Mouse.current.delta.ReadValue();
            transform.Rotate(Vector3.up, delta.x * lookSensitivity, Space.World);

            _pitch -= delta.y * lookSensitivity;
            _pitch = Mathf.Clamp(_pitch, -80f, 80f);
            if (playerCamera != null)
            {
                playerCamera.transform.localRotation = Quaternion.Euler(_pitch, 0f, 0f);
            }
        }

        private void Move()
        {
            Vector2 input = Vector2.zero;
            if (Keyboard.current.wKey.isPressed)
            {
                input.y += 1f;
            }

            if (Keyboard.current.sKey.isPressed)
            {
                input.y -= 1f;
            }

            if (Keyboard.current.dKey.isPressed)
            {
                input.x += 1f;
            }

            if (Keyboard.current.aKey.isPressed)
            {
                input.x -= 1f;
            }

            Vector3 direction = transform.right * input.x + transform.forward * input.y;
            if (direction.sqrMagnitude > 1f)
            {
                direction.Normalize();
            }

            if (_controller.isGrounded && _verticalVelocity < 0f)
            {
                _verticalVelocity = -2f;
            }

            _verticalVelocity += Physics.gravity.y * Time.deltaTime;
            Vector3 velocity = direction * moveSpeed + Vector3.up * _verticalVelocity;
            _controller.Move(velocity * Time.deltaTime);
        }

        private void UpdateInteraction()
        {
            _prompt = string.Empty;
            if (playerCamera == null)
            {
                CancelActiveHold();
                return;
            }

            Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
            RaycastHit hit;
            if (!Physics.Raycast(ray, out hit, interactDistance, interactMask, QueryTriggerInteraction.Ignore))
            {
                CancelActiveHold();
                return;
            }

            IHoldInteractable hold = hit.collider.GetComponentInParent<IHoldInteractable>();
            if (hold != null)
            {
                if (_activeHold != null && !ReferenceEquals(_activeHold, hold))
                {
                    CancelActiveHold();
                }

                _activeHold = hold;
                _prompt = hold.InteractionPrompt;

                if (Keyboard.current.eKey.wasPressedThisFrame)
                {
                    hold.HoldStart(gameObject);
                }

                if (Keyboard.current.eKey.isPressed)
                {
                    hold.HoldTick(gameObject, Time.deltaTime);
                }

                if (Keyboard.current.eKey.wasReleasedThisFrame)
                {
                    hold.HoldCancel(gameObject);
                    _activeHold = null;
                }

                return;
            }

            CancelActiveHold();

            IInteractable interactable = hit.collider.GetComponentInParent<IInteractable>();
            if (interactable == null)
            {
                return;
            }

            _prompt = interactable.InteractionPrompt;
            if (Keyboard.current.eKey.wasPressedThisFrame)
            {
                interactable.Interact(gameObject);
            }
        }

        private void CancelActiveHold()
        {
            if (_activeHold == null)
            {
                return;
            }

            _activeHold.HoldCancel(gameObject);
            _activeHold = null;
        }

        private void OnGUI()
        {
            if (Cursor.lockState != CursorLockMode.Locked)
            {
                return;
            }

            float size = 6f;
            GUI.color = Color.white;
            GUI.DrawTexture(
                new Rect(
                    Screen.width * 0.5f - size * 0.5f,
                    Screen.height * 0.5f - size * 0.5f,
                    size,
                    size),
                Texture2D.whiteTexture);

            if (string.IsNullOrEmpty(_prompt))
            {
                return;
            }

            if (_promptStyle == null)
            {
                _promptStyle = new GUIStyle(GUI.skin.label)
                {
                    fontSize = 20,
                    alignment = TextAnchor.MiddleCenter
                };
                _promptStyle.normal.textColor = Color.white;
            }

            string text = "[E] " + _prompt;
            Vector2 textSize = _promptStyle.CalcSize(new GUIContent(text));
            Rect rect = new Rect(
                Screen.width * 0.5f - (textSize.x + 32f) * 0.5f,
                Screen.height * 0.5f + 28f,
                textSize.x + 32f,
                textSize.y + 16f);

            GUI.color = new Color(0f, 0f, 0f, 0.65f);
            GUI.DrawTexture(rect, Texture2D.whiteTexture);
            GUI.color = Color.white;
            GUI.Label(rect, text, _promptStyle);
        }
    }
}
