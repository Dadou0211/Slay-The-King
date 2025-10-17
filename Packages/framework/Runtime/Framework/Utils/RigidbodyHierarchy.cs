using UnityEngine;

namespace Framework.Utils
{
    public class RigidbodyHierarchy : MonoBehaviour
    {
        [SerializeField]
        private bool _isKinematicOnAwake = false;
        private Rigidbody[] _rigidbodies;

        private void Awake()
        {
            _rigidbodies = GetComponentsInChildren<Rigidbody>();
            SetKinematic(_isKinematicOnAwake);
        }

        public void SetKinematic(bool isKinematic)
        {
            foreach (var rigidbody in _rigidbodies)
            {
                rigidbody.isKinematic = isKinematic;
            }
        }
    }
}