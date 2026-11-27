using System;
using Seans.Core;

namespace Seans.Puzzles
{
    [Serializable]
    public sealed class PuzzleInputPayload
    {
        public PlayerRole side;
        public string key;
        public string value;

        public PuzzleInputPayload()
        {
        }

        public PuzzleInputPayload(PlayerRole side, string key, string value)
        {
            this.side = side;
            this.key = key;
            this.value = value;
        }
    }
}
