using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

namespace Framework.Utils
{
    public class SceneManagerEvent : MonoBehaviour
    {
        public UnityEvent<string> OnSceneLoadedEvent;

        public UnityEvent<string> OnSceneUnloadedEvent;


        private void OnEnable()
        {
            SceneManager.sceneLoaded += OnSceneLoaded;
            SceneManager.sceneUnloaded += OnSceneUnloaded;
        }

        private void OnDisable()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            OnSceneLoadedEvent?.Invoke(scene.name);
        }

        private void OnSceneUnloaded(Scene scene)
        {
            OnSceneUnloadedEvent?.Invoke(scene.name);
        }
    }
}