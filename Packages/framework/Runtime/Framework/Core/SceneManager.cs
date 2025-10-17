using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using System.Linq;
using System.Diagnostics;
using System;
using UnityEditor;
using System.Collections;

namespace Framework.Core
{
    [AddComponentMenu("Framework/Core/SceneManager")]
    public class SceneManager : MonoBehaviour
    {
        private string _sceneToLoad;
        private float _delayTimeToLoadScene = 0;
        private LoadSceneMode _loadSceneMode;

        [SerializeField]
        private UnityEvent<string> OnSceneLoading;

        [SerializeField]
        private UnityEvent<string> OnSceneLoaded;

        [SerializeField]
        private UnityEvent<string> OnSceneUnloading;

        [SerializeField]
        private UnityEvent<string> OnSceneUnloaded;

        private static string SCENENAME_EXTRADATA_SPERATOR = "#";

        public string LastLoadedAdditiveSceneName { get; private set; }

        private static List<string> _availableSceneList;

        [RuntimeInitializeOnLoadMethod]
        private static void InitStaticAvailableScenesList()
        {
            _availableSceneList = GetAvailableScenes();
        }

        private void Update()
        {
            if (_delayTimeToLoadScene > 0)
            {
                _delayTimeToLoadScene -= Time.deltaTime;
                if (_delayTimeToLoadScene <= 0.0f)
                {
                    LoadScene(_sceneToLoad, _loadSceneMode, null);
                }
            }
        }

        public void DelayedLoadScene(string sceneName, float delay, bool additive)
        {
            _delayTimeToLoadScene = delay;
            _sceneToLoad = sceneName;
            _loadSceneMode = additive ? LoadSceneMode.Additive : LoadSceneMode.Single;
        }

        public void LoadScene(string sceneName, System.Action<string> callback)
        {
            LoadScene(sceneName, LoadSceneMode.Single, callback);
        }

        public void LoadSceneAdditive(string sceneName, System.Action<string> callback)
        {
            LoadScene(sceneName, LoadSceneMode.Additive, callback);
        }

        private void LoadScene(string sceneName, LoadSceneMode mode, System.Action<string> callback)
        {
            OnSceneLoading?.Invoke(sceneName);
            string fullSceneName = GetFullSceneName(sceneName);
            if (LoadSceneMode.Additive == mode)
            {
                LastLoadedAdditiveSceneName = fullSceneName;
            }
            Stopwatch stopWatch = new Stopwatch();
            stopWatch.Start();
            UnityEngine.Debug.Log($"[SceneManager] LoadScene {sceneName} starts");
            var asyncOperation = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(fullSceneName, mode);
            asyncOperation.completed += (asyncOp) =>
            {
                stopWatch.Stop();
                TimeSpan ts = stopWatch.Elapsed;
                string elapsedTime = String.Format("{0:00}:{1:00}:{2:00}.{3:00}",
                    ts.Hours, ts.Minutes, ts.Seconds,
                    ts.Milliseconds / 10);
                UnityEngine.Debug.Log($"[SceneManager] LoadScene {sceneName} ends {elapsedTime} ");
                var newScene = UnityEngine.SceneManagement.SceneManager.GetSceneByName(fullSceneName);
                UnityEngine.SceneManagement.SceneManager.SetActiveScene(newScene);
                OnSceneLoaded?.Invoke(sceneName);
                callback?.Invoke(sceneName);
            };           
        }

        public void UnloadScene(string sceneName, System.Action<string> callback)
        {           
            OnSceneUnloading?.Invoke(sceneName);
            string fullSceneName = GetFullSceneName(sceneName);
            if (LastLoadedAdditiveSceneName == fullSceneName)
            {
                LastLoadedAdditiveSceneName = null;
            }
            Stopwatch stopWatch = new Stopwatch();
            stopWatch.Start();
            UnityEngine.Debug.Log($"[SceneManager] UnloadScene {sceneName} starts");
            var asyncOperation = UnityEngine.SceneManagement.SceneManager.UnloadSceneAsync(fullSceneName, UnloadSceneOptions.UnloadAllEmbeddedSceneObjects);
            asyncOperation.completed += (asyncOp) =>
            {
                stopWatch.Stop();
                TimeSpan ts = stopWatch.Elapsed;
                string elapsedTime = String.Format("{0:00}:{1:00}:{2:00}.{3:00}",
                   ts.Hours, ts.Minutes, ts.Seconds,
                   ts.Milliseconds / 10);
                UnityEngine.Debug.Log($"[SceneManager] UnloadScene {sceneName} ends {elapsedTime} ");
                OnSceneUnloaded?.Invoke(sceneName);
                callback?.Invoke(sceneName);
            };
        }

        public string GetFullSceneName(string sceneName)
        {
            string sceneNameWithoutExtraData = GetSceneNameWithoutExtraData(sceneName);
            return DoesSceneExist(sceneNameWithoutExtraData) ? sceneNameWithoutExtraData : GetSceneFromEndName(sceneNameWithoutExtraData);
        }

        public static string GetSceneNameWithoutExtraData(string sceneName)
        {
            string sceneNameWithoutExtraData = sceneName;
            if (null != sceneNameWithoutExtraData)
            {
                int extraDataCharPos = sceneName.IndexOf(SCENENAME_EXTRADATA_SPERATOR);
                if (extraDataCharPos >= 0)
                {
                    sceneNameWithoutExtraData = sceneName.Substring(0, extraDataCharPos);
                }
            }
            return sceneNameWithoutExtraData;
        }

        public static string GetExtraData(string sceneName)
        {
            string extraData = string.Empty;
            if (null != sceneName)
            {
                int extraDataCharPos = sceneName.IndexOf(SCENENAME_EXTRADATA_SPERATOR);
                if (extraDataCharPos >= 0)
                {
                    extraData = sceneName.Substring(extraDataCharPos + SCENENAME_EXTRADATA_SPERATOR.Length);
                }
            }
            return extraData;
        }

        public static Scene GetActiveScene ()
        {
            return UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        }

        private static bool DoesSceneExist(string name)
        {
            if (string.IsNullOrEmpty(name))
                return false;
            return _availableSceneList.Contains(name);
        }
          
        public static List<string> GetAvailableScenes()
        {
            List<string> scenes = new();
            for (int i = 0; i < UnityEngine.SceneManagement.SceneManager.sceneCountInBuildSettings; i++)
            {
                var scenePath = SceneUtility.GetScenePathByBuildIndex(i);
                var lastSlash = scenePath.LastIndexOf("/");
                var sceneName = scenePath.Substring(lastSlash + 1, scenePath.LastIndexOf(".") - lastSlash - 1);
                scenes.Add(sceneName);
            }
            return scenes;
        }

        private static string GetSceneFromEndName(string end)
        {
            List<string> existingScenes = _availableSceneList.Where(sceneName => sceneName.EndsWith(end)).ToList();
            return existingScenes.Count > 0 ? existingScenes[0] : string.Empty;
        }
    }
}