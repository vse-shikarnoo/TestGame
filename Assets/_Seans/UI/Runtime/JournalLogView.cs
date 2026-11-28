using System.Collections.Generic;
using System.Text;
using Seans.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Seans.UI
{
    public sealed class JournalLogView : MonoBehaviour
    {
        public SessionRuntime session;
        public Text label;
        public int maxLines = 8;

        private readonly List<string> _lines = new List<string>();
        private readonly StringBuilder _builder = new StringBuilder();

        private void Start()
        {
            if (session == null)
            {
                session = FindFirstObjectByType<SessionRuntime>();
            }

            if (session != null)
            {
                session.Journal.EventApplied += OnEventApplied;
                RebuildFromJournal();
            }
        }

        private void OnDestroy()
        {
            if (session != null)
            {
                session.Journal.EventApplied -= OnEventApplied;
            }
        }

        private void OnEventApplied(GameEvent gameEvent)
        {
            AppendLine(Format(gameEvent));
        }

        private void RebuildFromJournal()
        {
            _lines.Clear();
            IReadOnlyList<GameEvent> events = session.Journal.Events;
            int start = Mathf.Max(0, events.Count - maxLines);
            for (int i = start; i < events.Count; i++)
            {
                _lines.Add(Format(events[i]));
            }

            RefreshLabel();
        }

        private void AppendLine(string line)
        {
            _lines.Add(line);
            while (_lines.Count > maxLines)
            {
                _lines.RemoveAt(0);
            }

            RefreshLabel();
        }

        private void RefreshLabel()
        {
            if (label == null)
            {
                return;
            }

            _builder.Length = 0;
            for (int i = 0; i < _lines.Count; i++)
            {
                if (i > 0)
                {
                    _builder.Append('\n');
                }

                _builder.Append(_lines[i]);
            }

            label.text = _builder.ToString();
        }

        private static string Format(GameEvent gameEvent)
        {
            return "[" + gameEvent.source + "] " + gameEvent.type;
        }
    }
}
