using NUnit.Framework;
using Seans.Core;
using Seans.Puzzles;
using UnityEngine;

namespace Seans.Tests
{
    public sealed class PuzzleTests
    {
        private PuzzleStep _step;
        private BothSidesVerifier _verifier;

        [SetUp]
        public void SetUp()
        {
            _verifier = ScriptableObject.CreateInstance<BothSidesVerifier>();
            _step = ScriptableObject.CreateInstance<PuzzleStep>();
            _step.puzzleId = "demo.two_worlds";
            _step.verifier = _verifier;
            _step.requiredInputs = new[]
            {
                new PuzzleInputRequirement { side = PlayerRole.Echo, key = "latch", value = "open" },
                new PuzzleInputRequirement { side = PlayerRole.Patient, key = "switch", value = "on" }
            };
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_step);
            Object.DestroyImmediate(_verifier);
        }

        [Test]
        public void TrySolve_RequiresBothSides()
        {
            PuzzleContext context = new PuzzleContext(new FindingsRegistry());
            context.SetInput(PlayerRole.Echo, "latch", "open");

            Assert.IsFalse(PuzzleResolver.TrySolve(_step, context));

            context.SetInput(PlayerRole.Patient, "switch", "on");
            Assert.IsTrue(PuzzleResolver.TrySolve(_step, context));
        }

        [Test]
        public void TrySolve_RejectsWrongValue()
        {
            PuzzleContext context = new PuzzleContext(new FindingsRegistry());
            context.SetInput(PlayerRole.Echo, "latch", "open");
            context.SetInput(PlayerRole.Patient, "switch", "off");

            Assert.IsFalse(PuzzleResolver.TrySolve(_step, context));
        }

        [Test]
        public void TrySolve_RejectsMissingVerifier()
        {
            _step.verifier = null;
            PuzzleContext context = new PuzzleContext(new FindingsRegistry());

            Assert.IsFalse(PuzzleResolver.TrySolve(_step, context));
        }
    }
}
