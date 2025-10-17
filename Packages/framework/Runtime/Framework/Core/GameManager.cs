using UnityEngine;
using UnityEngine.Events;

namespace Framework.Core
{
    [AddComponentMenu("Framework/Core/GameManager")]
    public class GameManager : MonoBehaviour
    {
        private float _delayTimeToLeave = 0;
        private bool _paused = false;

        [SerializeField]
        private UnityEvent _onGameStarting;

        [SerializeField]
        private UnityEvent _onGamePausing;

        [SerializeField]
        private UnityEvent _onGameResuming;

        [SerializeField]
        private UnityEvent _onGameLeaving;

        private void Start()
        {
            _onGameStarting?.Invoke();
        }

        private void Update()
        {
            if (_delayTimeToLeave > 0)
            {
                _delayTimeToLeave -= Time.deltaTime;
                if (_delayTimeToLeave <= 0.0f)
                {
                    InternalLeave();
                }
            }
        }

        public void Pause()
        {
            if (_paused)
                return;
            IsPaused = true;
            _onGamePausing?.Invoke();
        }

        public void Resume()
        {
            if (!_paused)
                return;
            IsPaused = false;
            _onGameResuming?.Invoke();
        }

        public bool IsPaused { get { return _paused; } private set { _paused = value;  } }

        public void Leave(float delay)
        {
            bool quitIsAlreadyPlanified = _delayTimeToLeave > 0;
            if (quitIsAlreadyPlanified)
                return;
            _onGameLeaving?.Invoke();
            if (delay > 0.0f)
            {
                _delayTimeToLeave = delay;
                return;
            }
            InternalLeave();
        }

        private void InternalLeave()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}