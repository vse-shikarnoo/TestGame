namespace Seans.Puzzles
{
    public static class PuzzleResolver
    {
        public static bool TrySolve(PuzzleStep step, PuzzleContext context)
        {
            if (step == null || context == null || step.verifier == null)
            {
                return false;
            }

            return step.verifier.Verify(step, context);
        }
    }
}
