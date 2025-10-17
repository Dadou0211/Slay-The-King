using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Events;

namespace Framework.Utils
{
    public class Timer : MonoBehaviour
    {
        public UnityEvent OnTick;
        public UnityEvent OnTimerEnd;

        [SerializeField] bool _playOnStart = false;
        [SerializeField] bool _playOnEnable = false;
        [SerializeField] bool _loop = false;

        [Header("Settings")]
        [SerializeField] float _totalTimerDuration = 5f;
        [SerializeField] float _tickSpan = 1f;

        [Header("Time")]
        [SerializeField] bool _useFixedUpdate = false;

        private bool _isRunning = false;
        private float _currentTime = -1f;
        private float _lastTick = -1f;

        private void OnEnable()
        {
            _isRunning = false;
            _currentTime = _totalTimerDuration;
            _lastTick = _totalTimerDuration;

            if(_playOnEnable && _playOnStart)
            {
                UnityEngine.Debug.LogWarning("[Timer] Both PlayOnEnable and PlayOnStart are set to true. This is undesired");
            }

            if (_playOnEnable) _isRunning = true;
        }

        private void Start()
        {
            if (_playOnStart) _isRunning = true;
        }

        private void Update()
        {
            if (_useFixedUpdate || !_isRunning) return;

            DecrementTimer(Time.deltaTime);
        }

        private void FixedUpdate()
        {
            if (!_useFixedUpdate || !_isRunning) return;

            DecrementTimer(Time.fixedDeltaTime);
        }

        private void DecrementTimer (float delta)
        {
            _currentTime -= delta;

            if (_lastTick - _currentTime > _tickSpan)
            {
                OnTick?.Invoke();
                _lastTick = _currentTime;
            }

            if (_currentTime <= 0f)
            {
                OnTimerEnd?.Invoke();

                _currentTime = _lastTick = _totalTimerDuration;
                if (!_loop)
                {
                    _isRunning = false;
                }
       
            }
        }

        #region public

        public void StartTimer ()
        {
            _isRunning = true;
        }

        public void StartTimer(float duration)
        {
            _currentTime = _totalTimerDuration = duration;
            StartTimer();
        }

        public void PauseTimer ()
        {
            _isRunning = false;
        }

        public void StopTimer ()
        {
            _isRunning = false;
            _currentTime = _lastTick = _totalTimerDuration;
        }

        #endregion
    }
}
