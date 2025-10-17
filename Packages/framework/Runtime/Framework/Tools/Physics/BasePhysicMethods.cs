using System.Collections;
using UnityEngine;

namespace Framework.Tools.Physics
{
    public abstract class BasePhysicMethods : MonoBehaviour
    {
        [Header("Physic Filter")]
        [SerializeField] LayerMask _collisionLayerMask;
        [SerializeField] float _velocityMagnitudeThreshold = 0f;

        [Header("Identifier Filter")]
        [SerializeField] GameObject _targetObject;
        [SerializeField, UnityEngine.Serialization.FormerlySerializedAs("_tagMask")] string _tagFilter = string.Empty;
        [SerializeField] string _nameFilter = string.Empty;
        [SerializeField] bool _matchExactName = true;

        [Header("Delays")]
        [SerializeField] float _delayBetweenTriggerStayEvent = 0f;
        [SerializeField] float _delayBetweenCollisionStayEvent = 0f;

        protected float _lastTimeWhenTriggerStayEvent = 0f;
        protected float _lastTimeWhenCollisionStayEvent = 0f;

        [Header("Relays")]
        [SerializeField] bool _attachChildrenRelay = true;

        protected virtual void OnEnable()
        {
            if (_attachChildrenRelay)
            {
                AttachChildrenRelay();
            }
        }

        protected virtual void OnDisable()
        {
            if (_attachChildrenRelay)
            {
                DetachChildrenRelay();
            }
        }

        protected void AttachChildrenRelay()
        {
            var relays = GetComponentsInChildren<PhysicMethodsRelay>();
            foreach (var oneRelay in relays)
            {
                oneRelay.CollisionEnterEvent.AddListener(OnCollisionEnter);
                oneRelay.CollisionStayEvent.AddListener(OnCollisionStay);
                oneRelay.CollisionExitEvent.AddListener(OnCollisionExit);
                oneRelay.TriggerEnterEvent.AddListener(OnTriggerEnter);
                oneRelay.TriggerStayEvent.AddListener(OnTriggerStay);
                oneRelay.TriggerExitEvent.AddListener(OnTriggerExit);
            }
        }

        protected void DetachChildrenRelay()
        {
            var relays = GetComponentsInChildren<PhysicMethodsRelay>();
            foreach (var oneRelay in relays)
            {
                oneRelay.CollisionEnterEvent.RemoveListener(OnCollisionEnter);
                oneRelay.CollisionStayEvent.RemoveListener(OnCollisionStay);
                oneRelay.CollisionExitEvent.RemoveListener(OnCollisionExit);
                oneRelay.TriggerEnterEvent.RemoveListener(OnTriggerEnter);
                oneRelay.TriggerStayEvent.RemoveListener(OnTriggerStay);
                oneRelay.TriggerExitEvent.RemoveListener(OnTriggerExit);
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!enabled)
            {
                return;
            }

            if (IsObjectValid(other.gameObject))
            {
                RaiseOnTriggerEnter(other);
            }
        }

        private void OnTriggerStay(Collider other)
        {
            if (!enabled)
            {
                return;
            }

            if (IsObjectValid(other.gameObject) && IsTriggerDelayCorrect())
            {
                _lastTimeWhenTriggerStayEvent = Time.time;
                
                RaiseOnTriggerStay(other);
            }
        }

        private void OnTriggerExit(Collider other)
        {
            if (!enabled)
            {
                return;
            }

            if (IsObjectValid(other.gameObject))
            {
                RaiseOnTriggerExit(other);
            }
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (!enabled)
            {
                return;
            }

            if (IsObjectValid(collision.collider.gameObject) && IsVelocityCorrect(collision.relativeVelocity))
            {
                RaiseOnCollisionEnter(collision);
            }
        }

        private void OnCollisionStay(Collision collision)
        {
            if (!enabled)
            {
                return;
            }

            if (IsObjectValid(collision.collider.gameObject) && IsCollisionDelayCorrect() && IsVelocityCorrect(collision.relativeVelocity))
            {
                _lastTimeWhenCollisionStayEvent = Time.time;

                RaiseOnCollisionStay(collision);
            }
        }

        private void OnCollisionExit(Collision collision)
        {
            if (!enabled)
            {
                return;
            }

            if (IsObjectValid(collision.collider.gameObject) && IsVelocityCorrect(collision.relativeVelocity))
            {
                RaiseOnCollisionExit(collision);
            }
        }

        protected abstract void RaiseOnTriggerEnter(Collider other);
        protected abstract void RaiseOnTriggerStay(Collider other);
        protected abstract void RaiseOnTriggerExit(Collider other);
        protected abstract void RaiseOnCollisionEnter(Collision collision);
        protected abstract void RaiseOnCollisionStay(Collision collision);
        protected abstract void RaiseOnCollisionExit(Collision collision);

        protected bool IsObjectValid(GameObject obj)
        {
            if(_targetObject != null)
            {
                return obj == _targetObject;
            }
            else
            {
                bool isInMask = _collisionLayerMask.value == 0 || _collisionLayerMask == (_collisionLayerMask | (1 << obj.layer));
                bool isTagOk = string.IsNullOrEmpty(_tagFilter) || obj.CompareTag(_tagFilter);
                bool isNameOk = string.IsNullOrEmpty(_nameFilter)
                    || _matchExactName && obj.name.Equals(_nameFilter)
                    || !_matchExactName && obj.name.Contains(_nameFilter);

                return isInMask && isTagOk && isNameOk;
            }
        }

        protected bool IsVelocityCorrect (Vector3 velocity)
        {
            return velocity.sqrMagnitude > _velocityMagnitudeThreshold * _velocityMagnitudeThreshold;
        }

        protected bool IsCollisionDelayCorrect ()
        {
            return (Time.time - _lastTimeWhenCollisionStayEvent) > _delayBetweenCollisionStayEvent;
        }

        protected bool IsTriggerDelayCorrect ()
        {
            return (Time.time - _lastTimeWhenTriggerStayEvent) > _delayBetweenTriggerStayEvent;
        }
    }
}