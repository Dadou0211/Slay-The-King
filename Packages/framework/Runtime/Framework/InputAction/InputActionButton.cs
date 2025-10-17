using UnityEngine;
using UnityEngine.Events;

namespace Framework.InputAction
{
    public class InputActionButton : MonoBehaviour
    {
        public enum When
        {
            None,
            Update,
            FixedUpdate,
            LateUpdate
        }

        [SerializeField]
        private When _when = When.Update;

        [SerializeField]
        private UnityEvent OnStarted;

        [SerializeField]
        private UnityEvent OnPerformed;

        [SerializeField]
        private UnityEvent OnCanceled;

        private bool _eventOnStarted = false;
        private bool _eventOnPerformed = false;
        private bool _eventOnCanceled = false;

        public void OnInputAction(UnityEngine.InputSystem.InputAction.CallbackContext context)
        {
            if (context.started)
            {
                _eventOnStarted = true;
            }
            else if (context.performed)
            {
                _eventOnPerformed = true;
            }
            else if (context.canceled)
            {
                _eventOnCanceled = true;
            }
        }

        private void Update()
        {
            if (_when != When.Update)
            {
                return;
            }
            CheckAndTrigger();
        }

        private void LateUpdate()
        {
            if (_when != When.LateUpdate)
            {
                return;
            }
            CheckAndTrigger();
        }

        private void FixedUpdate()
        {
            if (_when != When.FixedUpdate)
            {
                return;
            }
            CheckAndTrigger();
        }

        private void CheckAndTrigger()
        {
            if (_eventOnStarted)
            {
                _eventOnStarted = false;
                OnStarted?.Invoke();
            }
            if (_eventOnPerformed)
            {
                _eventOnPerformed = false;
                OnPerformed?.Invoke();
            }
            if (_eventOnCanceled)
            {
                _eventOnCanceled = false;
                OnCanceled?.Invoke();
            }
        }
    }
}