using System;
using System.Collections.Generic;

namespace Seans.Core
{
    public sealed class GameSessionState
    {
        public string SessionId = Guid.NewGuid().ToString("N");
        public PlayerRole Role = PlayerRole.Patient;
        public int Trust;
        public string CheckpointId = string.Empty;
        public List<string> SolvedPuzzles = new List<string>();
        public List<string> Flags = new List<string>();

        public bool IsPuzzleSolved(string puzzleId)
        {
            return !string.IsNullOrEmpty(puzzleId) && SolvedPuzzles.Contains(puzzleId);
        }

        public void MarkPuzzleSolved(string puzzleId)
        {
            if (!string.IsNullOrEmpty(puzzleId) && !SolvedPuzzles.Contains(puzzleId))
            {
                SolvedPuzzles.Add(puzzleId);
            }
        }

        public bool HasFlag(string flag)
        {
            return !string.IsNullOrEmpty(flag) && Flags.Contains(flag);
        }

        public bool SetFlag(string flag)
        {
            if (string.IsNullOrEmpty(flag) || Flags.Contains(flag))
            {
                return false;
            }

            Flags.Add(flag);
            return true;
        }
    }
}
