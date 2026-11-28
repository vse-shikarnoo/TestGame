using UnityEngine;

namespace Seans.Missions
{
    public sealed class Mission01SlidingPart : MonoBehaviour
    {
        public Vector3 openOffset = new Vector3(-0.9f, 0f, 0f);

        private Vector3 _closedPosition;
        private bool _open;

        private void Awake()
        {
            _closedPosition = transform.localPosition;
        }

        public void SetOpen(bool value)
        {
            _open = value;
            transform.localPosition = _closedPosition + (value ? openOffset : Vector3.zero);
        }

        public bool IsOpen
        {
            get { return _open; }
        }
    }
}
