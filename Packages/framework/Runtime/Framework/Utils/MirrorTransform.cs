using UnityEngine;

namespace Framework.Utils
{
    public class MirrorTransform : MonoBehaviour
    {
        public enum When
        {
            None,
            Update,
            FixedUpdate,
            LateUpdate
        }

        public enum MirrorType
        {
            None,
            Global,
            Local
        }

        public enum FrozenAxes
        {
            None,
            X,
            Y,
            Z,
            XY,
            YZ,
            XZ

        }

        [SerializeField]
        private When _when = When.Update;

        [SerializeField]
        private Transform _targetToMirror;

        [SerializeField]
        private Transform _targetToApply;

        [SerializeField]
        private MirrorType _mirrorPositionType = MirrorType.Global;

        [SerializeField]
        private MirrorType _mirrorRotationType = MirrorType.Global;

        [SerializeField]
        private bool _mirrorLocalScale = false;

        [Header("Frozen Axes")]
        [SerializeField]
        private FrozenAxes _frozenAxesPosition = FrozenAxes.None;

        [SerializeField]
        private FrozenAxes _frozenAxesRotation = FrozenAxes.None;

        [SerializeField]
        private FrozenAxes _frozenAxesScale = FrozenAxes.None;

        private void Awake()
        {
            if (null == _targetToMirror)
            {
                enabled = false;
            }
            if (null == _targetToApply)
            {
                _targetToApply = transform;
            }
        }

        public void SetTargetToMirror(Transform newTarget)
        {
            _targetToMirror = newTarget;
        }

        public void SetTargetToApply(Transform newTarget)
        {
            _targetToApply = newTarget;
        }

        public void SetWhen(When newWhen)
        {
            _when = newWhen;
        }

        private void Update()
        {
            if (When.Update != _when)
            {
                return;
            }
            Mirror();
        }

        private void FixedUpdate()
        {
            if (When.FixedUpdate != _when)
            {
                return;
            }
            Mirror();
        }

        private void LateUpdate()
        {
            if (When.LateUpdate != _when)
            {
                return;
            }
            Mirror();
        }

        private void Mirror()
        {
            if (MirrorType.None != _mirrorPositionType)
            {
                Vector3 positionBeforeMirroring = MirrorType.Local == _mirrorPositionType ? _targetToApply.localPosition : _targetToApply.position;
                MirrorPosition(_mirrorPositionType);
                if (FrozenAxes.None != _frozenAxesPosition)
                {
                    FreezeAxesPosition(positionBeforeMirroring);
                }
            }
            if (MirrorType.None != _mirrorRotationType)
            {
                Vector3 rotationBeforeMirroring = MirrorType.Local == _mirrorRotationType ? _targetToApply.localEulerAngles : _targetToApply.eulerAngles;
                MirrorRotation(_mirrorRotationType);
                if (FrozenAxes.None != _frozenAxesRotation)
                {
                    FreezeAxesRotation(rotationBeforeMirroring);
                }
            }
            if (_mirrorLocalScale)
            {
                Vector3 scaleBeforeMirroring = _targetToApply.localScale;
                MirrorLocalScale();
                if (FrozenAxes.None != _frozenAxesScale)
                {
                    FreezeAxesScale(scaleBeforeMirroring);
                }
            }
        }

        private void MirrorPosition(MirrorType mirrorPositionType)
        {
            switch (mirrorPositionType)
            {
                case MirrorType.None:
                    break;
                case MirrorType.Global:
                    _targetToApply.position = _targetToMirror.position;
                    break;
                case MirrorType.Local:
                    _targetToApply.localPosition = _targetToMirror.localPosition;
                    break;
                default:
                    break;
            }
        }

        private void MirrorRotation(MirrorType mirrorRotationType)
        {
            switch (mirrorRotationType)
            {
                case MirrorType.None:
                    break;
                case MirrorType.Global:
                    _targetToApply.rotation = _targetToMirror.rotation;
                    break;
                case MirrorType.Local:
                    _targetToApply.localRotation = _targetToMirror.localRotation;
                    break;
                default:
                    break;
            }
        }

        private void MirrorLocalScale()
        {
            _targetToApply.localScale = _targetToMirror.localScale;
        }

        private void FreezeAxesPosition(Vector3 positionBeforeMirroring)
        {
            Vector3 newPosition = MirrorType.Local == _mirrorPositionType ? _targetToApply.localPosition : _targetToApply.position;
            switch (_frozenAxesPosition)
            {
                case FrozenAxes.None:
                    break;
                case FrozenAxes.X:
                    newPosition.x = positionBeforeMirroring.x;
                    break;
                case FrozenAxes.Y:
                    newPosition.y = positionBeforeMirroring.y;
                    break;
                case FrozenAxes.Z:
                    newPosition.z = positionBeforeMirroring.z;
                    break;
                case FrozenAxes.XY:
                    newPosition.x = positionBeforeMirroring.x;
                    newPosition.y = positionBeforeMirroring.y;
                    break;
                case FrozenAxes.YZ:
                    newPosition.y = positionBeforeMirroring.y;
                    newPosition.z = positionBeforeMirroring.z;
                    break;
                case FrozenAxes.XZ:
                    newPosition.x = positionBeforeMirroring.x;
                    newPosition.z = positionBeforeMirroring.z;
                    break;
                default:
                    break;
            }
            if (MirrorType.Local == _mirrorPositionType)
            {
                _targetToApply.localPosition = newPosition;
            }
            else
            {
                _targetToApply.position = positionBeforeMirroring;
            }
        }

        private void FreezeAxesRotation(Vector3 rotationBeforeMirroring)
        {
            Vector3 newRotation = MirrorType.Local == _mirrorRotationType ? _targetToApply.localEulerAngles : _targetToApply.eulerAngles;
            switch (_frozenAxesRotation)
            {
                case FrozenAxes.None:
                    break;
                case FrozenAxes.X:
                    newRotation.x = rotationBeforeMirroring.x;
                    break;
                case FrozenAxes.Y:
                    newRotation.y = rotationBeforeMirroring.y;
                    break;
                case FrozenAxes.Z:
                    newRotation.z = rotationBeforeMirroring.z;
                    break;
                case FrozenAxes.XY:
                    newRotation.x = rotationBeforeMirroring.x;
                    newRotation.y = rotationBeforeMirroring.y;
                    break;
                case FrozenAxes.YZ:
                    newRotation.y = rotationBeforeMirroring.y;
                    newRotation.z = rotationBeforeMirroring.z;
                    break;
                case FrozenAxes.XZ:
                    newRotation.x = rotationBeforeMirroring.x;
                    newRotation.z = rotationBeforeMirroring.z;
                    break;
                default:
                    break;
            }
            if (MirrorType.Local == _mirrorRotationType)
            {
                _targetToApply.localEulerAngles = newRotation;
            }
            else
            {
                _targetToApply.eulerAngles = newRotation;
            }
        }

        private void FreezeAxesScale(Vector3 scaleBeforeMirroring)
        {
            Vector3 newScale = _targetToApply.localScale;
            switch (_frozenAxesRotation)
            {
                case FrozenAxes.None:
                    break;
                case FrozenAxes.X:
                    newScale.x = scaleBeforeMirroring.x;
                    break;
                case FrozenAxes.Y:
                    newScale.y = scaleBeforeMirroring.y;
                    break;
                case FrozenAxes.Z:
                    newScale.z = scaleBeforeMirroring.z;
                    break;
                case FrozenAxes.XY:
                    newScale.x = scaleBeforeMirroring.x;
                    newScale.y = scaleBeforeMirroring.y;
                    break;
                case FrozenAxes.YZ:
                    newScale.y = scaleBeforeMirroring.y;
                    newScale.z = scaleBeforeMirroring.z;
                    break;
                case FrozenAxes.XZ:
                    newScale.x = scaleBeforeMirroring.x;
                    newScale.z = scaleBeforeMirroring.z;
                    break;
                default:
                    break;
            }
            _targetToApply.localScale = newScale;
        }
    }
}