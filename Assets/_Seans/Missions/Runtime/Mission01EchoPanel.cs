using System.Text;
using Seans.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Seans.Missions
{
    public sealed class Mission01EchoPanel : MonoBehaviour
    {
        public Mission01Controller controller;
        public SessionRuntime session;
        public Text statusText;
        public Text paintingText;
        public Text safeText;
        public Text sheetText;
        public Text archiveText;
        public Text findingsText;
        public float uiScale = 1.6f;

        private readonly StringBuilder _builder = new StringBuilder();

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
            if (controller == null)
            {
                controller = FindFirstObjectByType<Mission01Controller>();
            }

            if (session == null)
            {
                session = FindFirstObjectByType<SessionRuntime>();
            }

            if (controller != null)
            {
                controller.ProgressChanged += Refresh;
            }

            if (session != null)
            {
                session.Findings.FindingUnlocked += OnFindingUnlocked;
                session.Journal.EventApplied += OnEventApplied;
            }

            Refresh();
        }

        private void OnDestroy()
        {
            if (controller != null)
            {
                controller.ProgressChanged -= Refresh;
            }

            if (session != null)
            {
                session.Findings.FindingUnlocked -= OnFindingUnlocked;
                session.Journal.EventApplied -= OnEventApplied;
            }
        }

        private void OnFindingUnlocked(FindingRecord finding)
        {
            Refresh();
        }

        private void OnEventApplied(GameEvent gameEvent)
        {
            if (gameEvent.type == "puzzle.solved" || gameEvent.type == "mission.completed")
            {
                Refresh();
            }
        }

        public void Refresh()
        {
            if (controller == null || session == null)
            {
                return;
            }

            bool mirror = session.IsPuzzleSolved(Mission01Puzzles.Mirror);
            bool dresser = session.IsPuzzleSolved(Mission01Puzzles.Dresser);
            bool radio = session.IsPuzzleSolved(Mission01Puzzles.Radio);
            bool aquarium = session.IsPuzzleSolved(Mission01Puzzles.Aquarium);
            bool exit = controller.IsExitOpen;

            if (statusText != null)
            {
                statusText.text =
                    "Зеркало " + Mark(mirror) +
                    "   Комод " + Mark(dresser) +
                    "   Радио " + Mark(radio) +
                    "   Аквариум " + Mark(aquarium) +
                    "   Дверь " + Mark(exit);
            }

            if (paintingText != null)
            {
                paintingText.text =
                    "ОКНО 1932\n\n" +
                    "Слева направо:\n" +
                    "1. Ворон на ветке\n" +
                    "2. Рыба в чаше\n" +
                    "3. Ключ на подносе\n" +
                    "4. Цветок в вазе\n\n" +
                    "Ворон на картине: шесть.";
            }

            if (safeText != null)
            {
                safeText.text =
                    "СЕЙФ\n\n" +
                    "Записка внутри: «Сколько ворон на картине — столько и на первом диске. " +
                    "Сколько флаконов на полке — столько и на втором».";
            }

            if (sheetText != null)
            {
                sheetText.text = dresser
                    ? "ЧИСТЫЙ НОТНЫЙ ЛИСТ\n\nре — ля — си — ре — до — ля — ми"
                    : "ЧИСТЫЙ НОТНЫЙ ЛИСТ\n\nЛист заперт в комоде. Откройте комод в 1972-м.";
            }

            if (archiveText != null)
            {
                _builder.Length = 0;
                _builder.Append("АРХИВ · 1932\n\n");
                _builder.Append("В аквариуме жила рыба. Из архива известно: рыба проглотила ключ от палаты.\n\n");
                if (aquarium)
                {
                    _builder.Append("Ключ найден. Дверь палаты можно открыть.\n\n");
                }
                else
                {
                    _builder.Append("В настоящем аквариум сухой. На дне — чешуя.\n\n");
                }

                if (radio)
                {
                    _builder.Append("Радио произнесло: «Плёнка помнит всё». Запись добавлена в реестр.");
                }
                else
                {
                    _builder.Append("Радио 1972-го молчит: нет ручки и нет мелодии.");
                }

                archiveText.text = _builder.ToString();
            }

            if (findingsText != null)
            {
                _builder.Length = 0;
                _builder.Append("НАХОДКИ\n");
                bool any = false;
                foreach (var pair in session.Findings.All)
                {
                    if (pair.Key.StartsWith("finding.demo."))
                    {
                        continue;
                    }

                    any = true;
                    _builder.Append("• ");
                    _builder.Append(DisplayFinding(pair.Key, pair.Value));
                    _builder.Append('\n');
                }

                if (!any)
                {
                    _builder.Append("—");
                }

                findingsText.text = _builder.ToString();
            }
        }

        private static string Mark(bool value)
        {
            return value ? "✓" : "—";
        }

        private static string DisplayFinding(string id, string value)
        {
            if (id == "finding.m1.film")
            {
                return "«Плёнка помнит всё»";
            }

            if (id == "finding.demo.circuit")
            {
                return "Свет в палате";
            }

            return id + " = " + value;
        }
    }
}
