using UnityEngine;
using UnityEngine.Events;
#if IMPORTEDPACKAGE_SCRIPTABLE_OBJECT_ARCHITECTURE
using ScriptableObjectArchitecture;
#endif

namespace Framework.VR.WithDependencies.SOArchitecture.Variables
{
    public class AssignGameObjectVariable : MonoBehaviour
    {
#if IMPORTEDPACKAGE_SCRIPTABLE_OBJECT_ARCHITECTURE
        [SerializeField]
        private GameObjectVariable _objectVariable;
#endif

        [SerializeField]
        private bool _checkOnStart;

        [SerializeField]
        private bool _checkOnEnable;

        [SerializeField]
        private UnityEvent<GameObject> _onGameObjectFound;

        [SerializeField]
        private UnityEvent<Transform> _onTransformFound;

        [SerializeField]
        private UnityEvent _onObjectNull;

        private void Start()
        {
            if (_checkOnStart)
            {
                CheckVariableAndAssign();
            }
        }

        private void OnEnable()
        {
            if (_checkOnEnable)
            {
                CheckVariableAndAssign();
            }
        }

        public void CheckVariableAndAssign()
        {
#if IMPORTEDPACKAGE_SCRIPTABLE_OBJECT_ARCHITECTURE
            if (_objectVariable != null && _objectVariable.Value != null)
            {
                _onGameObjectFound?.Invoke(_objectVariable.Value);
                _onTransformFound?.Invoke(_objectVariable.Value.transform);
                return;
            }
#endif
            _onObjectNull?.Invoke();
        }
    }
}