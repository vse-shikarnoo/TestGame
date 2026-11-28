using Seans.Core;
using UnityEngine;

namespace Seans.Missions
{
    public sealed class Mission01DresserDial : MonoBehaviour, IInteractable
    {
        public Mission01Controller controller;
        public int dialIndex = 1;
        public TextMesh label;
        public int value;

        public string InteractionPrompt
        {
            get
            {
                if (controller != null && !controller.HasFlag(Mission01Flags.DresserKey))
                {
                    return "Комод заперт. Нужен ключ из-под зеркала";
                }

                return "Повернуть диск " + dialIndex;
            }
        }

        public void Interact(GameObject interactor)
        {
            if (controller == null)
            {
                return;
            }

            if (!controller.HasFlag(Mission01Flags.DresserKey))
            {
                controller.Notify("Комод заперт. Сначала найдите ключ.");
                return;
            }

            if (controller.IsSolved(controller.dresserPuzzle))
            {
                controller.Notify("Комод уже открыт.");
                return;
            }

            value = (value + 1) % 10;
            SetValue(value);
            controller.SubmitDial(dialIndex, value);
        }

        public void SetValue(int newValue)
        {
            value = Mathf.Clamp(newValue, 0, 9);
            if (label != null)
            {
                label.text = value.ToString();
            }
        }
    }
}
