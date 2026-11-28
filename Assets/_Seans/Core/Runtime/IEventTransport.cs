using System;

namespace Seans.Core
{
    public interface IEventTransport
    {
        bool IsHost { get; }

        event Action<GameEvent> EventReceived;

        void Send(GameEvent gameEvent);
    }
}
