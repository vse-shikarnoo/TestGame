using Seans.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Seans.Missions
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class DemoFirstPersonController : MonoBehaviour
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
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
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
                return;
            }

            Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
            RaycastHit hit;
            if (!Physics.Raycast(ray, out hit, interactDistance, interactMask, QueryTriggerInteraction.Ignore))
            {
                return;
            }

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

        private void OnGUI()
        {
            if (Cursor.lockState != CursorLockMode.Locked)
            {
                return;
            }

            float size = 4f;
            GUI.color = Color.white;
            GUI.DrawTexture(
                new Rect(
                    Screen.width * 0.5f - size * 0.5f,
                    Screen.height * 0.5f - size * 0.5f,
                    size,
                    size),
                Texture2D.whiteTexture);

            if (!string.IsNullOrEmpty(_prompt))
            {
                GUI.Label(
                    new Rect(Screen.width * 0.5f - 150f, Screen.height * 0.5f + 20f, 300f, 30f),
                    "[E] " + _prompt);
            }
        }
    }
}
