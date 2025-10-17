using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Framework.WithDependencies.Utils
{
    public class ActivateOnSceneLoad : MonoBehaviour
    {

#if IMPORTEDPACKAGE_SCRIPTABLE_OBJECT_ARCHITECTURE
        [SerializeField] ScriptableObjectArchitecture.StringGameEvent _sceneLoaded;
#endif

        [SerializeField] GameObject _activationTarget;
        [SerializeField] List<string> _activationScenePrefixes;
        [SerializeField] List<string> _deactivationScenePrefixes;
        [SerializeField] bool _activateByDefault = false;

        private void OnEnable()
        {
#if IMPORTEDPACKAGE_SCRIPTABLE_OBJECT_ARCHITECTURE
            _sceneLoaded.AddListener(OnSceneLoaded);
#endif
        }

        private void OnDisable()
        {
#if IMPORTEDPACKAGE_SCRIPTABLE_OBJECT_ARCHITECTURE
            _sceneLoaded.RemoveListener(OnSceneLoaded);
#endif
        }

        private void OnSceneLoaded (string sceneName)
        {
            bool activationStatus = _activateByDefault;
            for(int i=0; i<_activationScenePrefixes.Count; i++)
            {
                if (sceneName.StartsWith(_activationScenePrefixes[i]))
                {
                    activationStatus = true;
                    break;
                }
            }

            for (int i = 0; i < _deactivationScenePrefixes.Count; i++)
            {
                if (sceneName.StartsWith(_deactivationScenePrefixes[i]))
                {
                    activationStatus = false;
                    break;
                }
            }

            _activationTarget.SetActive(activationStatus);
        }
    }
}