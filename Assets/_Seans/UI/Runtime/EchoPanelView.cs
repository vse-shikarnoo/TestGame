using Seans.Core;
using Seans.Puzzles;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Seans.UI
{
    public sealed class EchoPanelView : MonoBehaviour
    {
        public SessionRuntime session;
        public PuzzleController puzzle;
        public Button latchButton;
        public Text statusText;
        public Text findingsText;
        public float uiScale = 1.6f;

        private void Awake()
        {
            ApplyUiScale();
        }

        private void ApplyUiScale()
        {
            float scale = uiScale > 0f ? uiScale : 1.6f;
            CanvasScaler scaler = GetComponent<CanvasScaler>();
            if (scaler != null && scaler.uiScaleMode == CanvasScaler.ScaleMode.ScaleWithScreenSize)
            {
                scaler.referenceResolution = new Vector2(1920f / scale, 1080f / scale);
                scaler.matchWidthOrHeight = 0.5f;
            }
        }

        private void Start()
        {
            if (session == null)
            {
                session = FindFirstObjectByType<SessionRuntime>();
            }

            if (puzzle == null)
            {
                puzzle = FindFirstObjectByType<PuzzleController>();
            }

            if (latchButton != null)
            {
                latchButton.onClick.AddListener(OnLatchClicked);
            }

            if (session != null)
            {
                session.Journal.EventApplied += OnEventApplied;
                session.Findings.FindingUnlocked += OnFindingUnlocked;
            }

            Refresh();
        }

        private void OnDestroy()
        {
            if (latchButton != null)
            {
                latchButton.onClick.RemoveListener(OnLatchClicked);
            }

            if (session != null)
            {
                session.Journal.EventApplied -= OnEventApplied;
                session.Findings.FindingUnlocked -= OnFindingUnlocked;
            }
        }

        private void Update()
        {
            if (session == null || session.State.Role != PlayerRole.Echo || Keyboard.current == null)
            {
                return;
            }

            if (Keyboard.current.eKey.wasPressedThisFrame)
            {
                OnLatchClicked();
            }
        }

        public void OnLatchClicked()
        {
            if (puzzle != null)
            {
                puzzle.SubmitInput(PlayerRole.Echo, "latch", "open");
            }
        }

        private void OnEventApplied(GameEvent gameEvent)
        {
            Refresh();
        }

        private void OnFindingUnlocked(FindingRecord finding)
        {
            Refresh();
        }

        private void Refresh()
        {
            if (session == null)
            {
                return;
            }

            bool solved = puzzle != null && puzzle.Step != null && session.IsPuzzleSolved(puzzle.Step.puzzleId);

            if (statusText != null)
            {
                statusText.text = solved
                    ? "Пазл решён. Свет в 1972-м включён."
                    : "Защёлка в 1932-м. Найдите вторую половину в 1972-м.";
            }

            if (findingsText != null)
            {
                if (session.Findings.All.Count == 0)
                {
                    findingsText.text = "Находки: —";
                }
                else
                {
                    string text = "Находки:\n";
                    foreach (var pair in session.Findings.All)
                    {
                        text += "• " + pair.Key + " = " + pair.Value + "\n";
                    }

                    findingsText.text = text;
                }
            }

            if (latchButton != null)
            {
                latchButton.interactable = !solved;
            }
        }
    }
}
