using System;

namespace Seans.Core
{
    public sealed class LocalEventTransport : IEventTransport
    {
        public bool IsHost
        {
            get { return true; }
        }

        public event Action<GameEvent> EventReceived;

        public void Send(GameEvent gameEvent)
        {
            if (gameEvent == null)
            {
                return;
            }

            EventReceived?.Invoke(gameEvent);
        }
    }
}
