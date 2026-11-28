using NUnit.Framework;
using Seans.Core;
using Seans.Missions;
using Seans.Puzzles;
using UnityEditor;
using UnityEngine;

namespace Seans.Tests
{
    public sealed class Mission01PuzzleDataTests
    {
        private const string DataFolder = "Assets/_Seans/Missions/Mission01/Data/";

        [Test]
        public void Mirror_AcceptsPaintingOrder()
        {
            PuzzleStep step = Load("Puzzle_Mirror.asset");
            PuzzleContext context = new PuzzleContext(new FindingsRegistry());

            Append(context, "symbols", "raven", "fish", "key", "flower");
            Assert.IsTrue(PuzzleResolver.TrySolve(step, context));
        }

        [Test]
        public void Mirror_RejectsWrongOrder()
        {
            PuzzleStep step = Load("Puzzle_Mirror.asset");
            PuzzleContext context = new PuzzleContext(new FindingsRegistry());

            Append(context, "symbols", "fish", "raven", "key", "flower");
            Assert.IsFalse(PuzzleResolver.TrySolve(step, context));
        }

        [Test]
        public void Dresser_AcceptsCode64()
        {
            PuzzleStep step = Load("Puzzle_Dresser.asset");
            PuzzleContext context = new PuzzleContext(new FindingsRegistry());

            context.SetInput(PlayerRole.Patient, "dial1", "6");
            context.SetInput(PlayerRole.Patient, "dial2", "4");
            Assert.IsTrue(PuzzleResolver.TrySolve(step, context));
        }

        [Test]
        public void Dresser_RejectsWrongCode()
        {
            PuzzleStep step = Load("Puzzle_Dresser.asset");
            PuzzleContext context = new PuzzleContext(new FindingsRegistry());

            context.SetInput(PlayerRole.Patient, "dial1", "6");
            context.SetInput(PlayerRole.Patient, "dial2", "5");
            Assert.IsFalse(PuzzleResolver.TrySolve(step, context));
        }

        [Test]
        public void Radio_AcceptsSevenNoteMelody()
        {
            PuzzleStep step = Load("Puzzle_Radio.asset");
            PuzzleContext context = new PuzzleContext(new FindingsRegistry());

            Append(context, "melody", "D", "A", "B", "D", "C", "A", "E");
            Assert.IsTrue(PuzzleResolver.TrySolve(step, context));
        }

        [Test]
        public void Radio_RejectsWrongMelody()
        {
            PuzzleStep step = Load("Puzzle_Radio.asset");
            PuzzleContext context = new PuzzleContext(new FindingsRegistry());

            Append(context, "melody", "D", "A", "B", "D", "C", "A", "C");
            Assert.IsFalse(PuzzleResolver.TrySolve(step, context));
        }

        [Test]
        public void Aquarium_RequiresFeeding()
        {
            PuzzleStep step = Load("Puzzle_Aquarium.asset");
            PuzzleContext context = new PuzzleContext(new FindingsRegistry());

            Assert.IsFalse(PuzzleResolver.TrySolve(step, context));

            context.SetInput(PlayerRole.Patient, "aquarium", "fed");
            Assert.IsTrue(PuzzleResolver.TrySolve(step, context));
        }

        [Test]
        public void Steps_ProduceMissionFlagsAndFilmFinding()
        {
            PuzzleStep mirror = Load("Puzzle_Mirror.asset");
            PuzzleStep dresser = Load("Puzzle_Dresser.asset");
            PuzzleStep radio = Load("Puzzle_Radio.asset");
            PuzzleStep aquarium = Load("Puzzle_Aquarium.asset");

            CollectionAssert.Contains(mirror.flagsOnSolve, Mission01Flags.DresserKey);
            CollectionAssert.Contains(dresser.flagsOnSolve, Mission01Flags.Notes);
            CollectionAssert.Contains(dresser.flagsOnSolve, Mission01Flags.FishFood);
            CollectionAssert.Contains(aquarium.flagsOnSolve, Mission01Flags.RoomKey);
            CollectionAssert.Contains(radio.flagsOnSolve, Mission01Flags.Film);

            Assert.AreEqual(1, radio.findingsOnSolve.Length);
            Assert.AreEqual("finding.m1.film", radio.findingsOnSolve[0].findingId);
        }

        private static PuzzleStep Load(string fileName)
        {
            PuzzleStep step = AssetDatabase.LoadAssetAtPath<PuzzleStep>(DataFolder + fileName);
            Assert.IsNotNull(step, "Puzzle asset is missing: " + fileName);
            return step;
        }

        private static void Append(PuzzleContext context, string key, params string[] values)
        {
            for (int i = 0; i < values.Length; i++)
            {
                context.AppendInput(PlayerRole.Patient, key, values[i]);
            }
        }
    }
}
