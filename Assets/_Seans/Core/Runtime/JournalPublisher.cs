using System;

namespace Seans.Core
{
    public sealed class JournalPublisher : IDisposable
    {
        private readonly EventJournal _journal;
        private readonly IEventTransport _transport;
        private bool _disposed;

        public JournalPublisher(EventJournal journal, IEventTransport transport)
        {
            _journal = journal ?? throw new ArgumentNullException(nameof(journal));
            _transport = transport ?? throw new ArgumentNullException(nameof(transport));
            _transport.EventReceived += OnEventReceived;
        }

        public EventJournal Journal
        {
            get { return _journal; }
        }

        public void Publish(GameEvent gameEvent)
        {
            if (_disposed || gameEvent == null)
            {
                return;
            }

            _transport.Send(gameEvent);
        }

        private void OnEventReceived(GameEvent gameEvent)
        {
            _journal.Append(gameEvent);
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            _transport.EventReceived -= OnEventReceived;
        }
    }
}
