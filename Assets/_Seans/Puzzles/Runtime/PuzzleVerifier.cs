using UnityEngine;

namespace Seans.Puzzles
{
    public abstract class PuzzleVerifier : ScriptableObject
    {
        public abstract bool Verify(PuzzleStep step, PuzzleContext context);
    }
}
