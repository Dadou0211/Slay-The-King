using UnityEngine;
using UnityEngine.Events;

namespace Framework.Tools
{
    public class EventMethods : MonoBehaviour
    {
        [SerializeField]
        private UnityEvent _awakeEvent;

        [SerializeField]
        private UnityEvent _enableEvent;

        [SerializeField]
        private UnityEvent _startEvent;

        [SerializeField]
        private UnityEvent _disableEvent;

        [SerializeField]
        private UnityEvent _destroyEvent;

        [SerializeField]
        private UnityEvent _appLostFocusEvent;

        [SerializeField]
        private UnityEvent _appGetFocusEvent;

        void Awake()
        {
            _awakeEvent?.Invoke();
        }

        private void OnEnable()
        {
            _enableEvent?.Invoke();
        }

        private void Start()
        {
            _startEvent?.Invoke();
        }

        private void OnDisable()
        {
            _disableEvent?.Invoke();
        }

        private void OnDestroy()
        {
            _destroyEvent?.Invoke();
        }

        private void OnApplicationFocus(bool focus)
        {
            if (focus)
            {
                _appGetFocusEvent?.Invoke();
            } else
            {
                _appLostFocusEvent?.Invoke();
            }
        }
    }
}