using UnityEngine;

namespace Framework.Utils
{
    public class FollowTarget : MonoBehaviour
    {
        public enum FollowType
        {
            None,
            Transform,
            Physic
        }

        [SerializeField]
        private FollowType _followType = FollowType.Transform;

        [SerializeField]
        private Transform _targetToFollow;

        [SerializeField]
        private float _followSpeed = 1f;

        [SerializeField]
        private Transform _transformToMove;

        [SerializeField]
        private Rigidbody _bodyToMove;

        private Vector3 _delta;

        private void Awake()
        {
            if (null == _transformToMove)
            {
                _transformToMove = transform;
            }
            if (null == _bodyToMove)
            {
                _bodyToMove = GetComponent<Rigidbody>();
            }
            if (FollowType.Physic == _followType)
            {
                if (null == _bodyToMove)
                {
                    _followType = FollowType.None;
                } else
                {
                    _transformToMove = _bodyToMove.transform;
                }
            }
        }

        public void SetTarget(Transform newTarget)
        {
            _targetToFollow = newTarget;
        }

        public void SetFollowType(FollowType newFollowType)
        {
            _followType = newFollowType;
        }

        private void Update()
        {
            if (null == _targetToFollow)
            {
                return;
            }
            if (FollowType.Transform != _followType)
            {
                return;
            }
            Vector3 newPos = GetNewPositionAndUpdateDelta();
            _transformToMove.position = newPos;
        }

        private void FixedUpdate()
        {
            if (null == _targetToFollow)
            {
                return;
            }
            if (FollowType.Physic != _followType)
            {
                return;
            }
            GetNewPositionAndUpdateDelta();
            _bodyToMove.velocity = _delta * _followSpeed;
        }

        private Vector3 GetNewPositionAndUpdateDelta()
        {
            _delta = _targetToFollow.position - _transformToMove.position;
            Vector3 newPos = _targetToFollow.position;
            if (_delta.magnitude > 0.001f)
            {
                newPos = Vector3.Lerp(transform.position, _targetToFollow.position, 90f * Time.deltaTime * _followSpeed);
            }
            return newPos;
        }

        public Vector3 GetDelta()
        {
            return _delta;
        }
    }
}