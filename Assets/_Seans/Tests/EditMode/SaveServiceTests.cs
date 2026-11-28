using System.IO;
using System.Text.RegularExpressions;
using NUnit.Framework;
using Seans.Core;
using UnityEngine;
using UnityEngine.TestTools;

namespace Seans.Tests
{
    public sealed class SaveServiceTests
    {
        private string _path;

        [SetUp]
        public void SetUp()
        {
            _path = Path.Combine(
                Path.GetTempPath(),
                "seans_test_" + System.Guid.NewGuid().ToString("N") + ".json");
        }

        [TearDown]
        public void TearDown()
        {
            DeleteIfExists(_path);
            DeleteIfExists(_path + ".tmp");
            DeleteIfExists(_path + ".bak");
        }

        [Test]
        public void SaveAndLoad_RoundTrips()
        {
            SaveService service = new SaveService(_path);
            SaveData data = new SaveData
            {
                sessionId = "session-1",
                role = PlayerRole.Echo,
                trust = 4,
                checkpointId = "checkpoint.demo"
            };
            data.solvedPuzzles.Add("demo.two_worlds");
            data.flags.Add("demo.key_taken");
            data.findings.Add(new FindingRecord("finding.demo", "on"));
            data.journal.Add(new GameEvent("puzzle.solved", PlayerRole.Patient, "demo.two_worlds", "event-1"));

            Assert.IsTrue(service.Save(data));

            SaveData loaded;
            Assert.IsTrue(service.TryLoad(out loaded));
            Assert.AreEqual("session-1", loaded.sessionId);
            Assert.AreEqual(PlayerRole.Echo, loaded.role);
            Assert.AreEqual(4, loaded.trust);
            Assert.AreEqual("checkpoint.demo", loaded.checkpointId);
            Assert.AreEqual(1, loaded.solvedPuzzles.Count);
            Assert.AreEqual(1, loaded.flags.Count);
            Assert.AreEqual("demo.key_taken", loaded.flags[0]);
            Assert.AreEqual(1, loaded.findings.Count);
            Assert.AreEqual(1, loaded.journal.Count);
            Assert.AreEqual("event-1", loaded.journal[0].id);
        }

        [Test]
        public void TryLoad_MissingFile_ReturnsFalse()
        {
            SaveService service = new SaveService(_path);
            SaveData data;

            Assert.IsFalse(service.TryLoad(out data));
            Assert.IsNull(data);
        }

        [Test]
        public void TryLoad_CorruptFile_ReturnsFalse()
        {
            File.WriteAllText(_path, "{ this is not json");
            SaveService service = new SaveService(_path);
            SaveData data;

            LogAssert.Expect(LogType.Error, new Regex(@"^\[Seans\.SaveService\] Load failed:"));

            Assert.IsFalse(service.TryLoad(out data));
            Assert.IsNull(data);
        }

        private static void DeleteIfExists(string path)
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
    }
}
