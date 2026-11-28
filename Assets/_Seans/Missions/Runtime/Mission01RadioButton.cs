using Seans.Core;
using UnityEngine;

namespace Seans.Missions
{
    public sealed class Mission01RadioButton : MonoBehaviour, IInteractable
    {
        public Mission01Controller controller;
        public string note = "D";
        public string displayName = "ре";
        public Renderer buttonRenderer;
        public Color idleColor = new Color(0.22f, 0.24f, 0.27f);
        public Color activeColor = new Color(0.95f, 0.72f, 0.3f);

        private float _flashTimer;

        public string InteractionPrompt
        {
            get
            {
                if (controller != null && !controller.HasFlag(Mission01Flags.RadioCrank))
                {
                    return "Радио без ручки настройки";
                }

                return "Настроить радио на «" + displayName + "»";
            }
        }

        private void Update()
        {
            if (_flashTimer <= 0f)
            {
                return;
            }

            _flashTimer -= Time.deltaTime;
            if (_flashTimer <= 0f && buttonRenderer != null)
            {
                buttonRenderer.material.color = idleColor;
            }
        }

        public void Interact(GameObject interactor)
        {
            if (controller == null)
            {
                return;
            }

            if (!controller.HasFlag(Mission01Flags.RadioCrank))
            {
                controller.Notify("У радио нет ручки. Поищите под половицей.");
                return;
            }

            if (controller.IsSolved(controller.radioPuzzle))
            {
                controller.Notify("Радио уже играет.");
                return;
            }

            controller.SubmitRadioNote(note);
            if (buttonRenderer != null)
            {
                buttonRenderer.material.color = activeColor;
            }

            _flashTimer = 0.18f;
        }
    }
}
