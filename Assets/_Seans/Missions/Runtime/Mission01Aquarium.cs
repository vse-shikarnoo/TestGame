using Seans.Core;
using UnityEngine;

namespace Seans.Missions
{
    public sealed class Mission01Aquarium : MonoBehaviour, IHoldInteractable
    {
        public Mission01Controller controller;
        public float holdSeconds = 5f;
        public Transform waterFill;
        public float fullWaterHeight = 0.52f;
        public Vector3 waterSize = new Vector3(0.72f, 1f, 0.92f);
        public GameObject fish;
        public GameObject key;

        private bool _holding;
        private float _progress;
        private bool _solvedVisuals;

        public string InteractionPrompt
        {
            get
            {
                if (controller == null)
                {
                    return "Аквариум";
                }

                if (controller.IsSolved(controller.aquariumPuzzle))
                {
                    return "Аквариум полон воды";
                }

                if (!controller.HasFlag(Mission01Flags.FishFood))
                {
                    return "Сухой аквариум. На дне — чешуя. Нужен корм";
                }

                if (_holding)
                {
                    int percent = Mathf.RoundToInt(Mathf.Clamp01(_progress / holdSeconds) * 100f);
                    return "Держите руку... " + percent + "%";
                }

                return "Насыпать корм и держать руку";
            }
        }

        public void HoldStart(GameObject interactor)
        {
            if (controller == null || controller.IsSolved(controller.aquariumPuzzle))
            {
                return;
            }

            if (!controller.HasFlag(Mission01Flags.FishFood))
            {
                controller.Notify("Аквариум сухой. Сначала найдите корм для рыб.");
                return;
            }

            _holding = true;
            _progress = 0f;
            ApplyWater(0f);
        }

        public bool HoldTick(GameObject interactor, float deltaTime)
        {
            if (!_holding)
            {
                return false;
            }

            if (!controller.HasFlag(Mission01Flags.FishFood))
            {
                HoldCancel(interactor);
                return false;
            }

            _progress += deltaTime;
            float t = Mathf.Clamp01(_progress / holdSeconds);
            ApplyWater(t * 0.35f);

            if (t >= 1f)
            {
                _holding = false;
                controller.SubmitAquariumFed();
                SetSolvedVisuals();
                return true;
            }

            return false;
        }

        public void HoldCancel(GameObject interactor)
        {
            if (!_holding)
            {
                return;
            }

            _holding = false;
            _progress = 0f;

            if (controller != null && controller.IsSolved(controller.aquariumPuzzle))
            {
                SetSolvedVisuals();
                return;
            }

            ApplyWater(0f);
            if (controller != null)
            {
                controller.Notify("Ритуал прерван. Нужно держать руку до конца.");
            }
        }

        public void SetSolvedVisuals()
        {
            _solvedVisuals = true;
            ApplyWater(1f);
            if (fish != null)
            {
                fish.SetActive(true);
            }

            if (key != null)
            {
                key.SetActive(true);
            }
        }

        public void ResetVisuals()
        {
            _solvedVisuals = false;
            _holding = false;
            _progress = 0f;
            ApplyWater(0f);
            if (fish != null)
            {
                fish.SetActive(false);
            }

            if (key != null)
            {
                key.SetActive(false);
            }
        }

        private void ApplyWater(float t)
        {
            if (waterFill == null)
            {
                return;
            }

            float height = Mathf.Max(0.001f, fullWaterHeight * Mathf.Clamp01(t));
            waterFill.gameObject.SetActive(t > 0.001f);
            waterFill.localScale = new Vector3(waterSize.x, height, waterSize.z);
            waterFill.localPosition = new Vector3(0f, height * 0.5f, 0f);
        }

        public bool IsSolvedVisual
        {
            get { return _solvedVisuals; }
        }
    }
}
