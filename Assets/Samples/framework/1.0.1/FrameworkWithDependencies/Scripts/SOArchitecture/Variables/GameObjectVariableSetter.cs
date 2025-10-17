using ScriptableObjectArchitecture;
using UnityEngine;

namespace Framework.VR.WithDependencies.SOArchitecture.Variables
{
    public class GameObjectVariableSetter : MonoBehaviour
    {
#if IMPORTEDPACKAGE_SCRIPTABLE_OBJECT_ARCHITECTURE
        [SerializeField] private GameObjectVariable _gameobjectVariable;
#endif

        [SerializeField] private GameObject _referencedGameobject;
        [SerializeField] private bool _setOnStart;
        [SerializeField] private bool _setOnEnable;

        private void Start()
        {
            if (_setOnStart)
            {
                SetReference();
            }
        }

        private void OnEnable()
        {
            if (_setOnEnable)
            {
                SetReference();
            }
        }

        private void SetReference()
        {
#if IMPORTEDPACKAGE_SCRIPTABLE_OBJECT_ARCHITECTURE
            _gameobjectVariable.Value = _referencedGameobject;
#endif
        }
    }
}