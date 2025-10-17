using System.Collections.Generic;
using UnityEngine;

namespace Framework.VR.WithDependencies.SOArchitecture.Variables
{
    public abstract class AbstractCollectionWrapper<T> : MonoBehaviour
    {
        private List<T> _valuesOnAwake;

        [SerializeField]
        private bool _resetValueOnStop = true;

#if IMPORTEDPACKAGE_SCRIPTABLE_OBJECT_ARCHITECTURE
        [SerializeField]
        private ScriptableObjectArchitecture.Collection<T> _var;

        private void Awake()
        {
            if (null == _var)
            {
                return;
            }
            _valuesOnAwake = new List<T>();
            foreach (var oneItem in _var)
            {
                _valuesOnAwake.Add(oneItem);
            }
        }
#endif

        private void OnDestroy()
        {
            if (_resetValueOnStop)
            {
                ResetValue();
            }
        }

        public void ResetValue()
        {
#if IMPORTEDPACKAGE_SCRIPTABLE_OBJECT_ARCHITECTURE
            if (null == _var)
            {
                return;
            }
            _var.Clear();
            foreach (var oneItem in _valuesOnAwake)
            {
                _var.Add(oneItem);
            }
            _valuesOnAwake.Clear();
#endif
        }

        public void Add(T value)
        {
#if IMPORTEDPACKAGE_SCRIPTABLE_OBJECT_ARCHITECTURE
            if (null != _var)
            {
                _var.Add(value);
            }
#endif
        }
    }
}