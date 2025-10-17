using Framework.Tools;
using System;
using System.Collections;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Framework.Core
{
    public class SceneManagerWithFade : SceneManager
    {
        private MainCameraFader _screenFader;

        [Header("Fade Settings")]

        [SerializeField]
        private float _delayBeforeFading = 0f;

        [SerializeField]
        private float _fadeDuration = 1f;

        [SerializeField]
        private float _delayBeforeFadingOut = 3f;

        [SerializeField]
        private float _fadeOutDuration = 1f;

        public void FadeThenLoadSceneAdditive(string sceneName)
        {
            StartCoroutine(FadeThenReplaceScene(null, sceneName, null));
        }

        public void FadeThenReplaceSceneAdditive(string sceneName)
        {
            StartCoroutine(FadeThenReplaceScene(LastLoadedAdditiveSceneName, sceneName, null));
        }

        private IEnumerator FadeThenReplaceScene(string sceneNameToUnload, string sceneNameToLoad, System.Action<string> callback)
        {
            UnityEngine.Debug.Log("[SceneManagerWithFade] FadeThenReplaceScene - SceneManager.sceneCount:" + UnityEngine.SceneManagement.SceneManager.sceneCount);
            if (string.IsNullOrEmpty(GetFullSceneName(sceneNameToLoad)))
            {
                UnityEngine.Debug.LogError($"[SceneManagerWithFade] FadeThenReplaceScene - the scene {sceneNameToLoad} doesn't exist.");
                yield break;
            }

            if (_screenFader == null)
            {
                _screenFader = FindObjectOfType<MainCameraFader>();
            }

            if (_screenFader != null)
            {
                if (_delayBeforeFading > 0)
                {
                    yield return new WaitForSeconds(_delayBeforeFading);
                }
                if (_fadeDuration > 0)
                {
                    _screenFader.DoFade(1f, _fadeDuration);
                    yield return new WaitForSeconds(_fadeDuration);
                }
            }
            if (!string.IsNullOrEmpty(sceneNameToUnload) && !string.IsNullOrEmpty(GetFullSceneName(sceneNameToUnload)))
            {
                UnloadScene(sceneNameToUnload, (sceneName) =>
                {
                    Stopwatch stopWatch = new Stopwatch();
                    stopWatch.Start();
                    UnityEngine.Debug.Log($"[SceneManagerWithFade] FadeThenReplaceScene - Resources.UnloadUnusedAssets() starts");
                    LightmapSettings.lightmaps = null;
                    Resources.UnloadUnusedAssets();
                    stopWatch.Stop();
                    TimeSpan ts = stopWatch.Elapsed;
                    string elapsedTime = String.Format("{0:00}:{1:00}:{2:00}.{3:00}",
                       ts.Hours, ts.Minutes, ts.Seconds,
                       ts.Milliseconds / 10);
                    UnityEngine.Debug.Log($"[SceneManagerWithFade] FadeThenReplaceScene - Resources.UnloadUnusedAssets() ends {elapsedTime} ");
                    LoadSceneAdditiveWithFadeOut(sceneNameToLoad, callback);
                });
            }
            else
            {
                LoadSceneAdditiveWithFadeOut(sceneNameToLoad, callback);
            }
        }

        private void LoadSceneAdditiveWithFadeOut(string sceneNameToLoad, Action<string> callback)
        {
            LoadSceneAdditive(sceneNameToLoad, (sceneName) =>
            {
                StartCoroutine(FadeAndCallback(sceneName, callback));
            });
        }

        private IEnumerator FadeAndCallback(string sceneName, Action<string> callback)
        {
            if (_screenFader != null)
            {
                if (_delayBeforeFadingOut > 0)
                {
                    yield return new WaitForSeconds(_delayBeforeFadingOut);
                }
                _screenFader.DoFade(0f, _fadeOutDuration);
            }
            callback?.Invoke(sceneName);
        }
    }
}