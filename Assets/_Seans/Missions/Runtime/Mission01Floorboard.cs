using Seans.Core;
using UnityEngine;

namespace Seans.Missions
{
    public sealed class Mission01Floorboard : MonoBehaviour, IInteractable
    {
        public Mission01Controller controller;
        public Transform board;
        public float openAngle = -28f;

        public string InteractionPrompt
        {
            get
            {
                if (controller != null && controller.HasFlag(Mission01Flags.RadioCrank))
                {
                    return "Половица приподнята";
                }

                return "Приподнять половицу";
            }
        }

        public void Interact(GameObject interactor)
        {
            if (controller == null)
            {
                return;
            }

            if (controller.HasFlag(Mission01Flags.RadioCrank))
            {
                controller.Notify("Под половицей больше ничего нет.");
                return;
            }

            controller.TakeCrank();
            if (board != null)
            {
                board.localRotation = Quaternion.Euler(openAngle, 0f, 0f);
            }
        }
    }
}
