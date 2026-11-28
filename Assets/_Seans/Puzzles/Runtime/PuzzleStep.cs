using UnityEngine;

namespace Seans.Puzzles
{
    [CreateAssetMenu(menuName = "Seans/Puzzles/Puzzle Step", fileName = "PuzzleStep")]
    public sealed class PuzzleStep : ScriptableObject
    {
        public string puzzleId = "demo.two_worlds";
        public string missionId = "demo";
        [TextArea] public string designerNote;
        public PuzzleInputRequirement[] requiredInputs = new PuzzleInputRequirement[0];
        public PuzzleSequenceRequirement[] requiredSequences = new PuzzleSequenceRequirement[0];
        public PuzzleVerifier verifier;
        public FindingDefinition[] findingsOnSolve = new FindingDefinition[0];
        public string[] flagsOnSolve = new string[0];
        public string[] eventsOnSolve = new string[0];
    }
}
