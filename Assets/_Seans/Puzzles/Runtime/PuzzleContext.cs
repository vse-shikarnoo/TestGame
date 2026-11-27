using System.Collections.Generic;
using Seans.Core;

namespace Seans.Puzzles
{
    public sealed class PuzzleContext
    {
        private readonly Dictionary<PlayerRole, Dictionary<string, string>> _inputs =
            new Dictionary<PlayerRole, Dictionary<string, string>>();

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
