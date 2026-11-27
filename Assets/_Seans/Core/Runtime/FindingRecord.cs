using System;

namespace Seans.Core
{
    [Serializable]
    public sealed class FindingRecord
    {
        public string id;
        public string value;

        public FindingRecord()
        {
        }

        public FindingRecord(string id, string value)
        {
            this.id = id;
            this.value = value;
        }
    }
}
