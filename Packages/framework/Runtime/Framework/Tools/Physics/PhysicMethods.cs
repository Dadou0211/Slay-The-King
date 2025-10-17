using Framework.Tools.Physics;
using System;
using UnityEngine;
using UnityEngine.Events;

namespace Framework.Tools
{
    public class PhysicMethods : BasePhysicMethods
    {
        [Header("Events")]
        [SerializeField]
        private UnityEvent<System.Object> _triggerEnterEvent;

        [SerializeField]
        private UnityEvent<System.Object> _triggerStayEvent;

        [SerializeField]
        private UnityEvent<System.Object> _triggerExitEvent;

        [SerializeField]
        private UnityEvent<System.Object> _collisionEnterEvent;

        [SerializeField]
        private UnityEvent<System.Object> _collisionStayEvent;

        [SerializeField]
        private UnityEvent<System.Object> _collisionExitEvent;

        protected override void RaiseOnCollisionEnter(Collision collision)
        {
            if (!enabled) 
                return;
            _collisionEnterEvent?.Invoke(collision);
        }

        protected override void RaiseOnCollisionExit(Collision collision)
        {
            if (!enabled)
                return;
            _collisionExitEvent?.Invoke(collision);
        }

        protected override void RaiseOnCollisionStay(Collision collision)
        {
            if (!enabled)
                return;
            _collisionStayEvent?.Invoke(collision);
        }

        protected override void RaiseOnTriggerEnter(Collider other)
        {
            if (!enabled)
                return;
            _triggerEnterEvent?.Invoke(other);
        }

        protected override void RaiseOnTriggerExit(Collider other)
        {
            if (!enabled)
                return;
            _triggerExitEvent?.Invoke(other);
        }

        protected override void RaiseOnTriggerStay(Collider other)
        {
            if (!enabled)
                return;
            _triggerStayEvent?.Invoke(other);
        }
    }

}