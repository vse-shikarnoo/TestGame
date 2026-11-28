using UnityEngine;

namespace Seans.Puzzles
{
    [CreateAssetMenu(menuName = "Seans/Puzzles/Finding", fileName = "Finding")]
    public sealed class FindingDefinition : ScriptableObject
    {
        public string findingId = "finding.demo.circuit";
        public string displayName = "Демо-находка";
        public string value = "on";
        [TextArea] public string designerNote;
    }
}
