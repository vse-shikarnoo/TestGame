using System;
using Seans.Core;

namespace Seans.Puzzles
{
    [Serializable]
    public struct PuzzleInputRequirement
    {
        public PlayerRole side;
        public string key;
        public string value;
    }
}
