using Seans.Core;
using UnityEngine;

namespace Seans.Missions
{
    public sealed class Mission01SymbolPlate : MonoBehaviour, IInteractable
    {
        public Mission01Controller controller;
        public string symbol = "raven";
        public string displayName = "Ворон";
        public Renderer plateRenderer;
        public Color idleColor = new Color(0.32f, 0.3f, 0.27f);
        public Color activeColor = new Color(0.85f, 0.65f, 0.25f);

        private bool _highlighted;

        public string InteractionPrompt
        {
            get { return "Нажать символ «" + displayName + "»"; }
        }

        public void Interact(GameObject interactor)
        {
            if (controller != null)
            {
                controller.SubmitSymbol(symbol, this);
            }
        }

        public void SetHighlighted(bool value)
        {
            _highlighted = value;
            if (plateRenderer != null)
            {
                plateRenderer.material.color = value ? activeColor : idleColor;
            }
        }

        public bool IsHighlighted
        {
            get { return _highlighted; }
        }
    }
}
