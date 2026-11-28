using Seans.Core;
using UnityEngine;

namespace Seans.Missions
{
    public sealed class Mission01ExitDoor : MonoBehaviour, IInteractable
    {
        public Mission01Controller controller;

        public string InteractionPrompt
        {
            get
            {
                if (controller == null)
                {
                    return "Дверь палаты";
                }

                if (controller.IsExitOpen)
                {
                    return "Дверь открыта";
                }

                return controller.HasFlag(Mission01Flags.RoomKey)
                    ? "Открыть дверь палаты"
                    : "Дверь заперта. Нужен ключ";
            }
        }

        public void Interact(GameObject interactor)
        {
            if (controller != null)
            {
                controller.TryOpenExitDoor();
            }
        }
    }
}
