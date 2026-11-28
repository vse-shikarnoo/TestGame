using UnityEngine;

namespace Seans.Core
{
    public interface IHoldInteractable
    {
        string InteractionPrompt { get; }

        void HoldStart(GameObject interactor);

        bool HoldTick(GameObject interactor, float deltaTime);

        void HoldCancel(GameObject interactor);
    }
}
