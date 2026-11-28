using System;
using System.Collections.Generic;
using UnityEngine;

namespace Seans.Puzzles
{
    [CreateAssetMenu(menuName = "Seans/Puzzles/Verifiers/Sequence", fileName = "SequenceVerifier")]
    public sealed class SequenceVerifier : PuzzleVerifier
    {
        public override bool Verify(PuzzleStep step, PuzzleContext context)
        {
            if (step == null || context == null ||
                step.requiredSequences == null || step.requiredSequences.Length == 0)
            {
                return false;
            }

            for (int i = 0; i < step.requiredSequences.Length; i++)
            {
                PuzzleSequenceRequirement requirement = step.requiredSequences[i];
                if (string.IsNullOrEmpty(requirement.key) ||
                    requirement.values == null || requirement.values.Length == 0)
                {
                    return false;
                }

                IReadOnlyList<string> actual = context.GetSequence(requirement.side, requirement.key);
                if (actual == null || actual.Count != requirement.values.Length)
                {
                    return false;
                }

                for (int j = 0; j < requirement.values.Length; j++)
                {
                    if (!string.Equals(actual[j], requirement.values[j], StringComparison.Ordinal))
                    {
                        return false;
                    }
                }
            }

            return true;
        }
    }
}
