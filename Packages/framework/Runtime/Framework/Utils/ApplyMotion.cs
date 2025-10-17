using UnityEngine;
using UnityEngine.Events;

namespace Framework.Physic
{
    public class ApplyMotion : MonoBehaviour
    {
        public enum MotionType
        {
            Position,
            Rotation,
            Scale
        }

        public enum WhenApply
        {
            Never,
            OnStart,
            OnUpdate,
            OnFixedUpdate
        }

        public enum ApplicationType
        {
            Disable,
            Add,
            Set
        }

        public Transform Transform { get { return _transform; } set { _transform = value;  } }
        public WhenApply When { get { return _when; } set { _when = value; } }
        public bool IsLocalSpace { get { return _isLocalSpace; } set { _isLocalSpace = value; } }
        public ApplicationType PositionType { get { return _positionType; } set { _positionType = value; } }
        public Vector3 Position { get { return _position; } set { _position = value; } }
        public ApplicationType RotationType { get { return _rotationType; } set { _rotationType = value; } }
        public Vector3 Rotation { get { return _rotation; } set { _rotation = value; } }
        public ApplicationType ScaleType { get { return _scaleType; } set { _scaleType = value; } }
        public Vector3 LocalScale { get { return _localScale; } set { _localScale = value; } }

        [Header("Events")]
        public UnityEvent<Vector3> OnApplyMotionPosition;
        public UnityEvent<Vector3> OnApplyMotionRotation;
        public UnityEvent<Vector3> OnApplyMotionLocalScale;

        [Header("Settings")]
        [SerializeField] Transform _transform;
        [SerializeField] WhenApply _when = WhenApply.OnStart;
        [SerializeField] bool _isLocalSpace = false;
        [SerializeField] ApplicationType _positionType = ApplicationType.Add;
        [SerializeField] Vector3 _position = Vector3.zero;
        [SerializeField] ApplicationType _rotationType = ApplicationType.Add;
        [SerializeField] Vector3 _rotation = Vector3.zero;
        [SerializeField] ApplicationType _scaleType = ApplicationType.Add;
        [SerializeField] Vector3 _localScale = Vector3.zero;

        private void Awake()
        {
            if (null == _transform)
            {
                _transform = transform;
            }
            if (WhenApply.OnStart == _when)
            {
                Apply(1f);
            }
        }

        private void FixedUpdate()
        {
            if(WhenApply.OnFixedUpdate == _when)
            {
                Apply(Time.fixedDeltaTime);
            }
        }

        private void Update()
        {
            if (WhenApply.OnUpdate == _when)
            {
                Apply(Time.deltaTime);
            }
        }

        public void Apply(float time)
        {
            if (ApplyPosition(time, out Vector3 deltaPosition))
            {
                OnApplyMotionPosition?.Invoke(deltaPosition);
            }

            if (ApplyRotation(time, out Vector3 deltaAngle))
            {
                OnApplyMotionRotation?.Invoke(deltaAngle);
            }

            if (ApplyScale(time, out Vector3 deltaScale))
            {
                OnApplyMotionLocalScale?.Invoke(deltaScale);
            }
        }

        private bool ApplyPosition(float time, out Vector3 delta)
        {
            Vector3 position = _isLocalSpace ? transform.TransformDirection(_position) : _position;
            switch (_positionType)
            {
                default:
                case ApplicationType.Disable:
                    delta = Vector3.zero;
                    return false;
                case ApplicationType.Add:
                    delta = position * time;
                    _transform.position += delta;
                    break;
                case ApplicationType.Set:
                    delta = position - _transform.position;
                    _transform.position = position;
                    break;
            }
            return true;
        }

        private bool ApplyRotation(float time, out Vector3 delta)
        {
            switch (_rotationType)
            {
                default:
                case ApplicationType.Disable:
                    delta = Vector3.zero;
                    return false;
                case ApplicationType.Add:
                    delta = _rotation * time;
                    _transform.Rotate(delta, _isLocalSpace ? Space.Self : Space.World);
                    break;
                case ApplicationType.Set:
                    Vector3 rotation = _isLocalSpace ? transform.TransformDirection(_rotation) : _rotation;
                    delta = rotation - _transform.eulerAngles;
                    _transform.eulerAngles = rotation;
                    break;
            }
            return true;
        }

        private bool ApplyScale(float time, out Vector3 delta)
        {
            switch (_rotationType)
            {
                default:
                case ApplicationType.Disable:
                    delta = Vector3.zero;
                    return false;
                case ApplicationType.Add:
                    delta = _localScale * time;
                    _transform.localScale += delta;
                    break;
                case ApplicationType.Set:
                    delta = _localScale - _transform.localScale;
                    _transform.localScale = _localScale;
                    break;
            }
            return true;
        }

        public void SetMotionByType (MotionType type, Vector3 value)
        {
            switch(type)
            {
                case MotionType.Position:
                    Position = value;
                    break;

                case MotionType.Rotation:
                    Rotation = value;
                    break;

                case MotionType.Scale:
                    LocalScale = value;
                    break;
            }
        }
    }
}