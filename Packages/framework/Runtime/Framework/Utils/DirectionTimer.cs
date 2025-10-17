using UnityEngine;
using UnityEngine.Events;

namespace Framework.Utils
{
    public class DirectionTimer : MonoBehaviour
    {
        [SerializeField]
        private Transform _targetToLookTransform;

        [SerializeField]
        private Transform _observerTransform;

        [SerializeField]
        [Range(0, 180)]
        private float _minThresholdDegreeToTrigger = 30f;
        private float _minThresholdDotProductToTrigger;

        [SerializeField]
        [Range(0, 180)]
        private float _maxThresholdDegreeToReset = 90f;
        private float _maxThresholdDotProductToReset;

        [SerializeField]
        private float _timeToLookAt = 2.0f;

        [SerializeField]
        private UnityEvent _onTimerReached;

        [SerializeField]
        private UnityEvent _onTimerReset;

        //[Header("Debug")]
        private float _currentDotProduct;
        private float _timer = 0.0f;
        private bool _done = false;

        private void OnValidate()
        {
            if (_maxThresholdDegreeToReset < _minThresholdDegreeToTrigger)
            {
                _maxThresholdDegreeToReset = _minThresholdDegreeToTrigger;
            }
        }

        private void OnEnable()
        {
            _done = false;
            _timer = 0.0f;
            UpdateDotProductValues();
        }

        private void UpdateDotProductValues()
        {
            _minThresholdDotProductToTrigger = Mathf.Cos(Mathf.Deg2Rad * _minThresholdDegreeToTrigger);
            _maxThresholdDotProductToReset = Mathf.Cos(Mathf.Deg2Rad * _maxThresholdDegreeToReset);
        }

        public void AssignTarget(GameObject go)
        {
            _targetToLookTransform = go.transform;
        }

        public void AssignObserver(GameObject go)
        {
            _observerTransform = go.transform;
        }

        public void ClearObserver()
        {
            _observerTransform = null;
            _done = false;
        }

        private void Update()
        {
            if (_observerTransform == null)
                return;
            Vector3 toTarget = _targetToLookTransform.position - _observerTransform.transform.position;
            toTarget.Normalize();
            Vector3 targetDirection = _observerTransform.forward;
            _currentDotProduct = Vector3.Dot(toTarget, targetDirection);
            bool isCurrentlyLookingAtTheDirection = _currentDotProduct >= _minThresholdDotProductToTrigger;
            bool isCurrentlyLookingAtAnotherDirection = _currentDotProduct < _maxThresholdDotProductToReset;
            if (!_done && isCurrentlyLookingAtTheDirection)
            {
                _timer += Time.deltaTime;

                if (_timer >= _timeToLookAt)
                {
                    _onTimerReached?.Invoke();
                    _timer = 0.0f;
                    _done = true;
                }
            }
            else if (_done && isCurrentlyLookingAtAnotherDirection)
            {
                _done = false;
                _timer = 0.0f;
                _onTimerReset?.Invoke();
            }
            else
            {
                _timer = 0.0f;
            }
        }
    }
}