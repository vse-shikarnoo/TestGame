using UnityEngine;

namespace Seans.Puzzles
{
    [CreateAssetMenu(menuName = "Seans/Puzzles/Verifiers/Both Sides", fileName = "BothSidesVerifier")]
    public sealed class BothSidesVerifier : PuzzleVerifier
    {
        public override bool Verify(PuzzleStep step, PuzzleContext context)
        {
            if (step == null || context == null || step.requiredInputs == null || step.requiredInputs.Length == 0)
            {
                return false;
            }

            for (int i = 0; i < step.requiredInputs.Length; i++)
            {
                PuzzleInputRequirement requirement = step.requiredInputs[i];
                if (string.IsNullOrEmpty(requirement.key))
                {
                    return false;
                }

                if (!context.HasInput(requirement.side, requirement.key, requirement.value))
                {
                    return false;
                }
            }

            return true;
        }
    }
}
