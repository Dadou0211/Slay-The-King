using UnityEngine;
using UnityEngine.Events;

namespace Framework.Tools
{
    public class PhysicMethodsRelay : MonoBehaviour
    {
        [SerializeField]
        private UnityEvent<Collider> _onTriggerEnter;

        public UnityEvent<Collider> TriggerEnterEvent { get { return _onTriggerEnter;  } }

        [SerializeField]
        private UnityEvent<Collider> _onTriggerStay;

        public UnityEvent<Collider> TriggerStayEvent { get { return _onTriggerStay; } }

        [SerializeField]
        private UnityEvent<Collider> _onTriggerExit;

        public UnityEvent<Collider> TriggerExitEvent { get { return _onTriggerExit; } }

        [SerializeField]
        private UnityEvent<Collision> _onCollisionEnter;

        public UnityEvent<Collision> CollisionEnterEvent { get { return _onCollisionEnter; } }

        [SerializeField]
        private UnityEvent<Collision> _onCollisionStay;

        public UnityEvent<Collision> CollisionStayEvent { get { return _onCollisionStay; } }

        [SerializeField]
        private UnityEvent<Collision> _onCollisionExit;

        public UnityEvent<Collision> CollisionExitEvent { get { return _onCollisionExit; } }

        private void OnTriggerEnter(Collider other)
        {
            _onTriggerEnter?.Invoke(other);
        }

        private void OnTriggerStay(Collider other)
        {
            _onTriggerStay?.Invoke(other);
        }

        private void OnTriggerExit(Collider other)
        {
            _onTriggerExit?.Invoke(other);
        }

        private void OnCollisionEnter(Collision collision)
        {
            _onCollisionEnter?.Invoke(collision);
        }

        private void OnCollisionStay(Collision collision)
        {
            _onCollisionStay?.Invoke(collision);
        }

        private void OnCollisionExit(Collision collision)
        {
            _onCollisionExit?.Invoke(collision);
        }

    }

}