using UnityEngine.Events;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Framework.Utils.Mecanism
{
    public class LookAtTarget : MonoBehaviour
    {
        [Header("Rotation events")]
        public UnityEvent RotationStartedEvent = new();
        public UnityEvent RotationStoppedEvent = new();
        public UnityEvent HasReachedMaximumAngle;
        public UnityEvent HasReachedMinimumAngle;

        [Header("Target events")]
        public UnityEvent<Transform> TargetAcquiredEvent = new();
        public UnityEvent TargetLostEvent = new();

        public float MinAngle => _rotationMinMax.x;
        public float MaxAngle => _rotationMinMax.y;

        public Vector3 MinAngleVector => _minVector;
        public Vector3 MaxAngleVector => _maxVector;
        public float AngleLimit => MaxAngle - MinAngle;
        public Vector3 TargetPosition => _previousTargetPosition;
        public Vector3 RotationAxis => _rotationAxis;

        public Transform Target
        {
            get => _target;
            set
            {
                if (value == _target) return;

                _target = value;
                if(_target != null)
                {
                    TargetAcquiredEvent?.Invoke(_target);
                    enabled = true;
                }
                else
                {
                    TargetLostEvent?.Invoke();
                    enabled = false;
                }
            }
        }

        public bool IsMoving
        {
            get => _isMoving;
            private set
            {
                if (_isMoving == value) return;

                _isMoving = value;
                if (_isMoving)
                    RotationStartedEvent?.Invoke();
                else
                    RotationStoppedEvent?.Invoke();
            }
        }

        [Header("Components")]
        [SerializeField] Transform _target;
        [SerializeField] Transform _rotator;

        [Header("Rotation")]
        [SerializeField] float _rotationSpeed;
        [SerializeField] Vector2 _rotationMinMax;
        [SerializeField] Vector3 _rotationAxis = Vector3.forward;

        private bool _isMoving;
        private float _targetAngle = 0f;
        private float _smoothedAngle = 0f;
        private float _previousAngle = 0f;
        private bool _isAtMinimum = false;
        private bool _isAtMaximum = false;

        private Vector3 _previousTargetPosition = Vector3.zero;
        private float _distanceToTarget = 0f;
        private Vector3 _minVector;
        private Vector3 _maxVector;

        private const float c_deltaAngle = 0.1f;

        private void Awake()
        {
            // Mainly for inspector visualization
            _minVector = Quaternion.AngleAxis(MinAngle, _rotationAxis) * Vector3.forward;
            _maxVector = Quaternion.AngleAxis(MaxAngle, _rotationAxis) * Vector3.forward;

            _minVector = transform.TransformDirection(_minVector);
            _maxVector = transform.TransformDirection(_maxVector);
        }

        private void Update()
        {
            if (!Target)
            {
                enabled = false;
                return;
            }

            _distanceToTarget = Vector3.Distance(transform.position, Target.position);

            Vector3 localTargetPosition = ProjectOnRotationPlane(Target.position);

            _targetAngle = Vector3.SignedAngle(Vector3.forward, localTargetPosition, _rotationAxis);
            _smoothedAngle = Mathf.Lerp(_smoothedAngle, _targetAngle, Time.deltaTime * _rotationSpeed);

            if(_smoothedAngle > MaxAngle && !_isAtMaximum) 
            {
                _isAtMaximum = true;
                HasReachedMaximumAngle?.Invoke();
            }
            else if(_smoothedAngle > MaxAngle && _isAtMaximum)
            {
                _isAtMaximum = false;
            }

            if(_smoothedAngle < MinAngle && !_isAtMinimum)
            {
                _isAtMinimum = true;
                HasReachedMinimumAngle?.Invoke();
            }
            else if(_smoothedAngle > MinAngle && _isAtMinimum)
            {
                _isAtMinimum = false;
            }

            // Clamp
            _targetAngle = Mathf.Clamp(_targetAngle, MinAngle, MaxAngle);
            _smoothedAngle = Mathf.Clamp(_smoothedAngle, MinAngle, MaxAngle);

            _previousTargetPosition = localTargetPosition;

            if (_previousAngle != _smoothedAngle)
            {
                IsMoving = true;
                _previousAngle = _smoothedAngle;
            }
            else
            {
                IsMoving = false;
            }

            _rotator.localEulerAngles = _rotationAxis * _smoothedAngle;
        }

        private Vector3 ProjectOnRotationPlane(Vector3 worldPosition)
        {
            Vector3 localPosition = transform.InverseTransformPoint(worldPosition);

            Plane rotatorPlane = new Plane(_rotationAxis, Vector3.zero);
            localPosition = rotatorPlane.ClosestPointOnPlane(localPosition);

            return localPosition;
        }

        public void SetTarget(GameObject target)
        {
            if(target != null)
                Target = target.transform;
            else
                Target = null;
        }

        public void ClearTarget ()
        {
            Target = null;
        }
    }

#if UNITY_EDITOR
    [CustomEditor(typeof(LookAtTarget))]
    public class LookAtTargetEditor : Editor
    {
        private LookAtTarget _target;

        private void OnEnable()
        {
            _target = (LookAtTarget)target;
        }

        private void OnSceneGUI()
        {
            if(_target != null)
            {
                Vector3 worldAxis = _target.transform.TransformDirection(_target.RotationAxis);
                Handles.DrawWireArc(_target.transform.position,
                    worldAxis, 
                    _target.MinAngleVector, 
                    _target.AngleLimit, 1f);
                Vector3 worldPosition = _target.transform.TransformPoint(_target.TargetPosition);
                Handles.DrawLine(_target.transform.position, worldPosition);
            }
        }
    }
#endif
}