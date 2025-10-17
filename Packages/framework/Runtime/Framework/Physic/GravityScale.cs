using UnityEngine;

namespace Framework.Physic
{
    public class GravityScale : MonoBehaviour
    {
        [SerializeField]
        private float _gravityScale = 1.0f;
        private float _originalGravityScale;

        [SerializeField]
        private Rigidbody _rigidbody;

        private void Awake()
        {
            if (null == _rigidbody)
            {
                _rigidbody = GetComponent<Rigidbody>();
            }
            _rigidbody.useGravity = false;
            _originalGravityScale = _gravityScale;
        }

        private void FixedUpdate()
        {
            Vector3 scaledGravity = UnityEngine.Physics.gravity * _gravityScale;
            _rigidbody.AddForce(scaledGravity, ForceMode.Acceleration);
        }

        public void ChangeGravityScale(float newGravityScale)
        {
            _gravityScale = newGravityScale;
        }

        public void ResetGravityScale()
        {
            _gravityScale = _originalGravityScale;
        }
    }
}