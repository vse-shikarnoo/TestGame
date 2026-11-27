using NUnit.Framework;
using Seans.Core;

namespace Seans.Tests
{
    public sealed class EventJournalTests
    {
        [Test]
        public void Append_AddsEventOnce()
        {
            EventJournal journal = new EventJournal();
            GameEvent gameEvent = new GameEvent("test.event", PlayerRole.Patient);

            Assert.IsTrue(journal.Append(gameEvent));
            Assert.AreEqual(1, journal.Count);
            Assert.IsTrue(journal.Contains(gameEvent.id));
        }

        [Test]
        public void Append_DuplicateId_IsIgnored()
        {
            EventJournal journal = new EventJournal();
            GameEvent first = new GameEvent("test.event", PlayerRole.Patient, null, "same-id");
            GameEvent duplicate = new GameEvent("test.event", PlayerRole.Patient, null, "same-id");

            Assert.IsTrue(journal.Append(first));
            Assert.IsFalse(journal.Append(duplicate));
            Assert.AreEqual(1, journal.Count);
        }

        [Test]
        public void Append_PreservesOrder()
        {
            EventJournal journal = new EventJournal();
            journal.Append(new GameEvent("first", PlayerRole.Patient));
            journal.Append(new GameEvent("second", PlayerRole.Echo));

            Assert.AreEqual("first", journal.Events[0].type);
            Assert.AreEqual("second", journal.Events[1].type);
        }

        [Test]
        public void EventApplied_FiresOncePerEvent()
        {
            EventJournal journal = new EventJournal();
            int count = 0;
            journal.EventApplied += _ => count++;

            GameEvent gameEvent = new GameEvent("test.event", PlayerRole.Patient);
            journal.Append(gameEvent);
            journal.Append(gameEvent);

            Assert.AreEqual(1, count);
        }

        [Test]
        public void ContainsType_FindsEvent()
        {
            EventJournal journal = new EventJournal();
            journal.Append(new GameEvent("puzzle.solved", PlayerRole.Patient));

            Assert.IsTrue(journal.ContainsType("puzzle.solved"));
            Assert.IsFalse(journal.ContainsType("missing"));
        }
    }
}
