using NUnit.Framework;
using Seans.Core;
using Seans.Puzzles;
using UnityEngine;

namespace Seans.Tests
{
    public sealed class SequenceVerifierTests
    {
        private PuzzleStep _step;
        private SequenceVerifier _verifier;
        private PuzzleContext _context;

        [SetUp]
        public void SetUp()
        {
            _verifier = ScriptableObject.CreateInstance<SequenceVerifier>();
            _step = ScriptableObject.CreateInstance<PuzzleStep>();
            _step.puzzleId = "m1.mirror";
            _step.verifier = _verifier;
            _step.requiredSequences = new[]
            {
                new PuzzleSequenceRequirement
                {
                    side = PlayerRole.Patient,
                    key = "symbols",
                    values = new[] { "raven", "fish", "key", "flower" }
                }
            };
            _context = new PuzzleContext(new FindingsRegistry());
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_step);
            Object.DestroyImmediate(_verifier);
        }

        [Test]
        public void Verify_AcceptsExactSequence()
        {
            Append("raven", "fish", "key", "flower");

            Assert.IsTrue(PuzzleResolver.TrySolve(_step, _context));
        }

        [Test]
        public void Verify_RejectsWrongOrder()
        {
            Append("fish", "raven", "key", "flower");

            Assert.IsFalse(PuzzleResolver.TrySolve(_step, _context));
        }

        [Test]
        public void Verify_RejectsIncompleteSequence()
        {
            Append("raven", "fish", "key");

            Assert.IsFalse(PuzzleResolver.TrySolve(_step, _context));
        }

        [Test]
        public void Verify_RejectsMissingRequirements()
        {
            _step.requiredSequences = new PuzzleSequenceRequirement[0];

            Assert.IsFalse(PuzzleResolver.TrySolve(_step, _context));
        }

        [Test]
        public void ClearSequence_ResetsProgress()
        {
            Append("raven", "fish", "key", "flower");
            _context.ClearSequence(PlayerRole.Patient, "symbols");
            Append("raven");

            Assert.IsFalse(PuzzleResolver.TrySolve(_step, _context));
        }

        private void Append(params string[] values)
        {
            for (int i = 0; i < values.Length; i++)
            {
                _context.AppendInput(PlayerRole.Patient, "symbols", values[i]);
            }
        }
    }
}
