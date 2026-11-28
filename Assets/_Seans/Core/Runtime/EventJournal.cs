using System;
using System.Collections.Generic;

namespace Seans.Core
{
    public sealed class EventJournal
    {
        private readonly List<GameEvent> _events = new List<GameEvent>();
        private readonly HashSet<string> _eventIds = new HashSet<string>(StringComparer.Ordinal);

        public event Action<GameEvent> EventApplied;

        public IReadOnlyList<GameEvent> Events
        {
            get { return _events; }
        }

        public int Count
        {
            get { return _events.Count; }
        }

        public bool Append(GameEvent gameEvent)
        {
            if (gameEvent == null)
            {
                throw new ArgumentNullException(nameof(gameEvent));
            }

            if (string.IsNullOrEmpty(gameEvent.id))
            {
                throw new ArgumentException("Event id is required.", nameof(gameEvent));
            }

            if (!_eventIds.Add(gameEvent.id))
            {
                return false;
            }

            _events.Add(gameEvent);
            EventApplied?.Invoke(gameEvent);
            return true;
        }

        public bool Contains(string eventId)
        {
            return !string.IsNullOrEmpty(eventId) && _eventIds.Contains(eventId);
        }

        public bool ContainsType(string eventType)
        {
            if (string.IsNullOrEmpty(eventType))
            {
                return false;
            }

            for (int i = 0; i < _events.Count; i++)
            {
                if (string.Equals(_events[i].type, eventType, StringComparison.Ordinal))
                {
                    return true;
                }
            }

            return false;
        }

        public void Clear()
        {
            _events.Clear();
            _eventIds.Clear();
        }
    }
}
