using UnityEngine;

namespace Seans.Core
{
    public interface IInteractable
    {
        string InteractionPrompt { get; }

        void Interact(GameObject interactor);
    }
}
