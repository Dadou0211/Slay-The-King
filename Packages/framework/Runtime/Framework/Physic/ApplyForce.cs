using UnityEngine;

namespace Framework.Physic
{
    public class ApplyForce : MonoBehaviour
    {
        enum When
        {
            Never,
            OnStart,
            OnUpdate
        }

        enum MassSettings
        {
            MassDependent,
            MassIndependent
        }

        enum ApplicationType
        {
            AddForce,
            SetVelocity
        }

        public Rigidbody TargetRigibody
        {
            get => _rigidbody;
            set
            {
                _rigidbody = value;
            }
        }

        [SerializeField]
        private Rigidbody _rigidbody;

        [SerializeField]
        private When _when = When.OnStart;

        [SerializeField]
        private MassSettings _massSettings = MassSettings.MassDependent;

        [SerializeField]
        private ApplicationType _applicationType = ApplicationType.AddForce;

        [SerializeField]
        private bool _isLocalSpace = false;

        [SerializeField]
        private bool _applyZeroAsTorque = false;

        [SerializeField]
        private bool _applyZeroAsForce = false;

        [SerializeField]
        private Vector3 _torque = Vector3.zero;

        [SerializeField]
        private Vector3 _force = Vector3.zero;

        [SerializeField]
        private Vector3 _offset = Vector3.zero;

        private void Awake()
        {
            if (null == _rigidbody)
            {
                _rigidbody = GetComponent<Rigidbody>();
            }
            if (When.OnStart == _when)
            {
                Apply(false);
            }
        }

        private void FixedUpdate()
        {
            if (When.OnUpdate == _when)
            {
                Apply(true);
            }
        }

        public void Apply(bool fromFrame)
        {
            if (_applicationType == ApplicationType.AddForce)
            {
                AddForce(fromFrame);
            } else if (_applicationType == ApplicationType.SetVelocity)
            {
                SetVelocity();
            }
        }

        private void AddForce(bool fromFrame)
        {
            ForceMode fm = GetForceMode(fromFrame);
            if (_torque != Vector3.zero)
            {
                _rigidbody.AddTorque(_torque, fm);
            }
            if (_force != Vector3.zero)
            {
                Vector3 worldSpaceForce = _isLocalSpace ? transform.TransformDirection(_force) : _force;
                if (_offset != Vector3.zero)
                {
                    _rigidbody.AddForceAtPosition(transform.position + _offset, worldSpaceForce, fm);
                }
                else
                {
                    _rigidbody.AddForce(worldSpaceForce, fm);
                }
            }
        }

        private void SetVelocity()
        {
            if (_torque != Vector3.zero || _applyZeroAsTorque)
            {
                Vector3 newAngularVelocity = _isLocalSpace ? transform.TransformDirection(_torque) : _torque;
                _rigidbody.angularVelocity = newAngularVelocity;
            }
            if (_force != Vector3.zero || _applyZeroAsForce)
            {
                Vector3 newVelocity = _isLocalSpace ? transform.TransformDirection(_force) : _force;
                _rigidbody.velocity = newVelocity;
            }
        }

        private ForceMode GetForceMode(bool timeDependent)
        {
            ForceMode fm;
            if (timeDependent) // time dependent
            {
                if (MassSettings.MassDependent == _massSettings)
                {
                    fm = ForceMode.Force;
                }
                else
                {
                    fm = ForceMode.Acceleration;
                }
            }
            else // time independent
            {
                if (MassSettings.MassDependent == _massSettings)
                {
                    fm = ForceMode.Impulse;
                }
                else
                {
                    fm = ForceMode.VelocityChange;
                }
            }
            return fm;
        }
    }
}