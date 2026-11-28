using System;
using System.Collections.Generic;

namespace Seans.Core
{
    [Serializable]
    public sealed class SaveData
    {
        public int schemaVersion = 1;
        public string sessionId = string.Empty;
        public PlayerRole role = PlayerRole.Patient;
        public int trust;
        public string checkpointId = string.Empty;
        public List<string> solvedPuzzles = new List<string>();
        public List<string> flags = new List<string>();
        public List<FindingRecord> findings = new List<FindingRecord>();
        public List<GameEvent> journal = new List<GameEvent>();
    }
}
