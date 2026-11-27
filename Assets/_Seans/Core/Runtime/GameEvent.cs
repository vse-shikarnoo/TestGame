using System;

namespace Seans.Core
{
    [Serializable]
    public sealed class GameEvent
    {
        public string id;
        public string type;
        public PlayerRole source;
        public string payload;
        public long timestampUtcTicks;

        public GameEvent()
        {
        }

        public GameEvent(string type, PlayerRole source, string payload = null, string id = null)
        {
            this.id = string.IsNullOrEmpty(id) ? Guid.NewGuid().ToString("N") : id;
            this.type = type;
            this.source = source;
            this.payload = payload ?? string.Empty;
            timestampUtcTicks = DateTime.UtcNow.Ticks;
        }
    }
}
