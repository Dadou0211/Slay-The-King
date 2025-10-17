using UnityEngine;

namespace Framework.Utils
{
    public class SceneUtils : MonoBehaviour
    {
        public void UnloadCurrentActiveScene()
        {
            UnityEngine.SceneManagement.SceneManager.UnloadSceneAsync(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
        }

        public void UnloadScene(string sceneName)
        {
            UnityEngine.SceneManagement.SceneManager.UnloadSceneAsync(sceneName);
        }

        public void UnloadSceneOfCurrentObject()
        {
            UnloadSceneOfObject(gameObject);
        }

        public void UnloadSceneOfObject(GameObject go)
        {
            UnityEngine.SceneManagement.SceneManager.UnloadSceneAsync(gameObject.scene);
        }

        public void LoadSceneSingle(string sceneName)
        {
            UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(sceneName, UnityEngine.SceneManagement.LoadSceneMode.Single);
        }
    }
}