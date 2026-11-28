using System;
using Seans.Core;

namespace Seans.Puzzles
{
    [Serializable]
    public struct PuzzleSequenceRequirement
    {
        public PlayerRole side;
        public string key;
        public string[] values;
    }
}
