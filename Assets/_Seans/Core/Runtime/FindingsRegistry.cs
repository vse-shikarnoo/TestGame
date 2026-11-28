using System;
using System.Collections.Generic;

namespace Seans.Core
{
    public sealed class FindingsRegistry
    {
        private readonly Dictionary<string, string> _findings =
            new Dictionary<string, string>(StringComparer.Ordinal);

        public event Action<FindingRecord> FindingUnlocked;

        public IReadOnlyDictionary<string, string> All
        {
            get { return _findings; }
        }

        public bool Has(string findingId)
        {
            return !string.IsNullOrEmpty(findingId) && _findings.ContainsKey(findingId);
        }

        public bool TryGet(string findingId, out string value)
        {
            if (string.IsNullOrEmpty(findingId))
            {
                value = null;
                return false;
            }

            return _findings.TryGetValue(findingId, out value);
        }

        public bool Unlock(string findingId, string value)
        {
            if (string.IsNullOrEmpty(findingId))
            {
                throw new ArgumentException("Finding id is required.", nameof(findingId));
            }

            if (_findings.ContainsKey(findingId))
            {
                return false;
            }

            _findings.Add(findingId, value ?? string.Empty);
            FindingUnlocked?.Invoke(new FindingRecord(findingId, value ?? string.Empty));
            return true;
        }

        public void Load(IEnumerable<FindingRecord> records)
        {
            _findings.Clear();
            if (records == null)
            {
                return;
            }

            foreach (FindingRecord record in records)
            {
                if (record != null && !string.IsNullOrEmpty(record.id))
                {
                    _findings[record.id] = record.value ?? string.Empty;
                }
            }
        }

        public List<FindingRecord> Snapshot()
        {
            List<FindingRecord> snapshot = new List<FindingRecord>(_findings.Count);
            foreach (KeyValuePair<string, string> pair in _findings)
            {
                snapshot.Add(new FindingRecord(pair.Key, pair.Value));
            }

            return snapshot;
        }
    }
}
