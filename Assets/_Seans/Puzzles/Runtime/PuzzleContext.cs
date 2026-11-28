using System.Collections.Generic;
using Seans.Core;

namespace Seans.Puzzles
{
    public sealed class PuzzleContext
    {
        private readonly Dictionary<PlayerRole, Dictionary<string, string>> _inputs =
            new Dictionary<PlayerRole, Dictionary<string, string>>();
        private readonly Dictionary<PlayerRole, Dictionary<string, List<string>>> _sequences =
            new Dictionary<PlayerRole, Dictionary<string, List<string>>>();

        public FindingsRegistry Findings { get; private set; }

        public PuzzleContext(FindingsRegistry findings)
        {
            Findings = findings;
        }

        public void SetInput(PlayerRole side, string key, string value)
        {
            if (string.IsNullOrEmpty(key))
            {
                return;
            }

            Dictionary<string, string> sideInputs;
            if (!_inputs.TryGetValue(side, out sideInputs))
            {
                sideInputs = new Dictionary<string, string>();
                _inputs.Add(side, sideInputs);
            }

            sideInputs[key] = value ?? string.Empty;
        }

        public void AppendInput(PlayerRole side, string key, string value)
        {
            if (string.IsNullOrEmpty(key))
            {
                return;
            }

            Dictionary<string, List<string>> sideSequences;
            if (!_sequences.TryGetValue(side, out sideSequences))
            {
                sideSequences = new Dictionary<string, List<string>>();
                _sequences.Add(side, sideSequences);
            }

            List<string> sequence;
            if (!sideSequences.TryGetValue(key, out sequence))
            {
                sequence = new List<string>();
                sideSequences.Add(key, sequence);
            }

            sequence.Add(value ?? string.Empty);
        }

        public IReadOnlyList<string> GetSequence(PlayerRole side, string key)
        {
            if (string.IsNullOrEmpty(key))
            {
                return null;
            }

            Dictionary<string, List<string>> sideSequences;
            List<string> sequence;
            if (_sequences.TryGetValue(side, out sideSequences) &&
                sideSequences.TryGetValue(key, out sequence))
            {
                return sequence;
            }

            return null;
        }

        public void ClearSequence(PlayerRole side, string key)
        {
            if (string.IsNullOrEmpty(key))
            {
                return;
            }

            Dictionary<string, List<string>> sideSequences;
            List<string> sequence;
            if (_sequences.TryGetValue(side, out sideSequences) &&
                sideSequences.TryGetValue(key, out sequence))
            {
                sequence.Clear();
            }
        }

        public bool TryGetInput(PlayerRole side, string key, out string value)
        {
            value = null;
            if (string.IsNullOrEmpty(key))
            {
                return false;
            }

            Dictionary<string, string> sideInputs;
            return _inputs.TryGetValue(side, out sideInputs) && sideInputs.TryGetValue(key, out value);
        }

        public bool HasInput(PlayerRole side, string key, string expectedValue)
        {
            string value;
            return TryGetInput(side, key, out value) &&
                   string.Equals(value, expectedValue, System.StringComparison.Ordinal);
        }
    }
}
