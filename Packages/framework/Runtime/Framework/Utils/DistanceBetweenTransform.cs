using UnityEngine;
using UnityEngine.Events;

namespace Framework.Utils
{

    public class DistanceBetweenTransform : MonoBehaviour
    {
        public enum CalculationMode
        {
            Start,
            OnEnable,
            Update,
            FixedUpdate,
            LateUpdate,
            Manual
        }

        [SerializeField]
        private Transform _transformA;

        [SerializeField]
        private Transform _transformB;

        [SerializeField]
        private CalculationMode _calculationMode = CalculationMode.Update;

        [SerializeField]
        private float _threshold = 0.1f;

        [SerializeField]
        private float _minTimeBetweenCheck = 0.5f;

        [SerializeField]
        private UnityEvent<float> _onDistanceChanged;

        private float _lastDistance;
        private float _elapsedTime;

        public void SetGameObjectA(GameObject _a)
        {
            SetTransformA(_a.transform);
        }

        public void SetTransformA(Transform _a)
        {
            _transformA = _a;
        }

        public void SetGameObjectB(GameObject _b)
        {
            SetTransformB(_b.transform);
        }

        public void SetTransformB(Transform _b)
        {
            _transformB = _b;
        }

        private void Start()
        {
            if (_calculationMode == CalculationMode.Start)
            {
                CalculateDistance();
            }
        }

        private void OnEnable()
        {
            if (_calculationMode == CalculationMode.OnEnable)
            {
                CalculateDistance();
            }
        }

        private void Update()
        {
            if (_calculationMode == CalculationMode.Update)
            {
                _elapsedTime += Time.deltaTime;
                if (_elapsedTime >= _minTimeBetweenCheck)
                {
                    CalculateDistanceWithThreshold();
                    _elapsedTime = 0f;
                }
            }
        }

        private void FixedUpdate()
        {
            if (_calculationMode == CalculationMode.FixedUpdate)
            {
                _elapsedTime += Time.fixedDeltaTime;
                if (_elapsedTime >= _minTimeBetweenCheck)
                {
                    CalculateDistanceWithThreshold();
                    _elapsedTime = 0f;
                }
            }
        }

        private void LateUpdate()
        {
            if (_calculationMode == CalculationMode.LateUpdate)
            {
                _elapsedTime += Time.deltaTime;
                if (_elapsedTime >= _minTimeBetweenCheck)
                {
                    CalculateDistanceWithThreshold();
                    _elapsedTime = 0f;
                }
            }
        }

        public void CalculateDistance()
        {
            if (_transformA == null || _transformB == null) return;

            float currentDistance = Vector3.Distance(_transformA.position, _transformB.position);
            _lastDistance = currentDistance;
            _onDistanceChanged?.Invoke(currentDistance);
        }

        private void CalculateDistanceWithThreshold()
        {
            if (_transformA == null || _transformB == null) return;

            float currentDistance = Vector3.Distance(_transformA.position, _transformB.position);

            if (Mathf.Abs(currentDistance - _lastDistance) > _threshold)
            {
                _lastDistance = currentDistance;
                _onDistanceChanged?.Invoke(currentDistance);
            }
        }
    }

}