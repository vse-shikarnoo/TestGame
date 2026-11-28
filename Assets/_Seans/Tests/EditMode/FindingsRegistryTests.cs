using NUnit.Framework;
using Seans.Core;

namespace Seans.Tests
{
    public sealed class FindingsRegistryTests
    {
        [Test]
        public void Unlock_IsIdempotent()
        {
            FindingsRegistry registry = new FindingsRegistry();

            Assert.IsTrue(registry.Unlock("finding.demo", "on"));
            Assert.IsFalse(registry.Unlock("finding.demo", "off"));

            string value;
            Assert.IsTrue(registry.TryGet("finding.demo", out value));
            Assert.AreEqual("on", value);
        }

        [Test]
        public void Load_ReplacesContents()
        {
            FindingsRegistry registry = new FindingsRegistry();
            registry.Unlock("old", "1");
            registry.Load(new[] { new FindingRecord("new", "2") });

            Assert.IsFalse(registry.Has("old"));
            Assert.IsTrue(registry.Has("new"));
        }

        [Test]
        public void Snapshot_ReturnsRecords()
        {
            FindingsRegistry registry = new FindingsRegistry();
            registry.Unlock("a", "1");
            registry.Unlock("b", "2");

            Assert.AreEqual(2, registry.Snapshot().Count);
        }
    }
}
