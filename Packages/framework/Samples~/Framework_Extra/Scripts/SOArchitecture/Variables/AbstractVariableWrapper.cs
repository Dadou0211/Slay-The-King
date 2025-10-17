using System;
using System.Reflection;
using UnityEngine;
using UnityEngine.Events;

namespace Framework.VR.WithDependencies.SOArchitecture.Variables
{
    public abstract class AbstractVariableWrapper<T, TEvent> : MonoBehaviour where TEvent : UnityEvent<T>
    {
        [SerializeField]
        private bool _raiseOnStart = true;

        private T _valueOnAwake;

        [SerializeField]
        private bool _resetValueOnStop = true;

        private TEvent _event;

#if IMPORTEDPACKAGE_SCRIPTABLE_OBJECT_ARCHITECTURE
        [SerializeField]
        private ScriptableObjectArchitecture.BaseVariable<T, TEvent> _var;

        private void Awake()
        {
            if (null == _var)
            {
                return;
            }
            _valueOnAwake = _var.Value;
            Type baseVariableType = typeof(ScriptableObjectArchitecture.BaseVariable<T, TEvent>);
#pragma warning disable S3011 // Won't work if the name of the meber  will change 
            FieldInfo field = baseVariableType.GetField("_event", BindingFlags.NonPublic | BindingFlags.Instance);
#pragma warning restore S3011
            if (null == field)
            {
                Debug.LogError("[AbstractVariableWrapper] Please update the name of the new member of the event for BaseVariable");
                return;
            }
            var eventObj = field.GetValue(_var);
            if (null == eventObj)
            {
                Debug.LogError("[AbstractVariableWrapper] Please refactor it to have the new type for the event member");
                return;
            }
            if (eventObj is TEvent)
            {
                _event = (TEvent)eventObj;
            }
        }
#endif

        private void Start()
        {
            if (_raiseOnStart)
            {
                Raise();
            }
        }

        private void OnDestroy()
        {
            if (_resetValueOnStop)
            {
                ResetValue();
            }
        }

        public void Raise()
        {
#if IMPORTEDPACKAGE_SCRIPTABLE_OBJECT_ARCHITECTURE
            if (null != _event)
            {
                _event.Invoke(_var.Value);
            }
#endif
        }

        public void ResetValue()
        {
#if IMPORTEDPACKAGE_SCRIPTABLE_OBJECT_ARCHITECTURE
            if (null != _var)
            {
                _var.Value = _valueOnAwake;
            }
#endif
        }

        public void SetValue(T value)
        {
#if IMPORTEDPACKAGE_SCRIPTABLE_OBJECT_ARCHITECTURE
            if (null != _var)
            {
                _var.Value = value;
            }
#endif
        }
    }
}