using UnityEngine;
using UnityEngine.Events;

namespace Framework.InputAction
{
    public class InputActionVector2 : MonoBehaviour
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

        [Header("Event")]
        [SerializeField]
        private UnityEvent<Vector2> OnStarted;

        [SerializeField]
        private UnityEvent<Vector2> OnPerformed;

        [SerializeField]
        private UnityEvent<Vector2> OnCanceled;

        private Vector2 _valueFromInputs = Vector2.zero;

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
            _valueFromInputs = context.ReadValue<Vector2>();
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
                OnStarted?.Invoke(_valueFromInputs);
            }
            if (_eventOnCanceled)
            {
                _eventOnPerformed = false;
                _eventOnCanceled = false;
                OnCanceled?.Invoke(_valueFromInputs);
            }
            if (_eventOnPerformed)
            {
                OnPerformed?.Invoke(_valueFromInputs);
            }
        }
    }
}