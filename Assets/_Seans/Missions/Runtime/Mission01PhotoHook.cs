using Seans.Core;
using UnityEngine;

namespace Seans.Missions
{
    public sealed class Mission01PhotoHook : MonoBehaviour, IInteractable
    {
        public Mission01Controller controller;

        public string InteractionPrompt
        {
            get { return "Рассмотреть фотографию"; }
        }

        public void Interact(GameObject interactor)
        {
            if (controller != null)
            {
                controller.ShowPhoto();
            }
        }
    }
}
