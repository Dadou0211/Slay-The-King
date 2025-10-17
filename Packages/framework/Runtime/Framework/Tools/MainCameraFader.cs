using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Framework.Tools
{
    [AddComponentMenu("Framework/Tools/Main Camera Fader")]
    public class MainCameraFader : MonoBehaviour
    {
        [SerializeField]
        private Action<float> _fadeFinished;

        public Action<float> FadeFinished { get { return _fadeFinished; } set { _fadeFinished = value;  } }

        [SerializeField] 
        bool _startActive = false;

        [Header("Default Settings")]
        [SerializeField] 
        Color _fadeDefaultColor = Color.black;

        [SerializeField] 
        float _fadeDefaultDuration = 3f;

        private CanvasGroup _fadeCanvasGroup;
        private Image _fadeImage;

        private IEnumerator _fadeRoutine;
        private float _currentFadeDelay;

        private void Awake()
        {
            GameObject fadeObject = new();
            fadeObject.transform.parent = Camera.main.transform;
            fadeObject.transform.localPosition = new Vector3(0, 0, 0.03f);
            fadeObject.transform.localEulerAngles = Vector3.zero;
            fadeObject.transform.name = "MainCameraFaderObject";

            Canvas fadeCanvas = fadeObject.AddComponent<Canvas>();
            fadeCanvas.renderMode = RenderMode.WorldSpace;
            fadeCanvas.sortingOrder = 100; // Make sure the canvas renders on top

            _fadeCanvasGroup = fadeObject.AddComponent<CanvasGroup>();
            _fadeCanvasGroup.interactable = false;

            _fadeImage = fadeObject.AddComponent<Image>();
            _fadeImage.color = _fadeDefaultColor;
            _fadeImage.raycastTarget = false;

            // Stretch the image
            RectTransform fadeRectTransform = fadeObject.GetComponent<RectTransform>();
            fadeRectTransform.anchorMin = new Vector2(1, 0);
            fadeRectTransform.anchorMax = new Vector2(0, 1);
            fadeRectTransform.pivot = new Vector2(0.5f, 0.5f);
            fadeRectTransform.sizeDelta = new Vector2(0.2f, 0.2f);
            fadeRectTransform.localScale = new Vector2(2f, 2f);

            if(_startActive)
            {
                _fadeCanvasGroup.alpha = 1f;              
            } else
            {
                _fadeCanvasGroup.alpha = 0f;
            }
            _fadeCanvasGroup.gameObject.SetActive(true);
        }

        public void DoFadeIn ()
        {
            DoFade(1f);
        }

        public void DoFadeOut ()
        {
            DoFade(0f);
        }

        public void DoFade(float target, float? duration = null, Color? col = null)
        {
            Color currentFadeColor = col ?? _fadeDefaultColor;
            _currentFadeDelay = duration ?? _fadeDefaultDuration;

            if (_fadeImage.color != currentFadeColor)
                _fadeImage.color = currentFadeColor;

            if (_fadeRoutine != null)
            {
                StopCoroutine(_fadeRoutine);
            }

            if (_fadeCanvasGroup != null)
            {
                _fadeRoutine = ApplyFade(_fadeCanvasGroup.alpha, target);
                StartCoroutine(_fadeRoutine);
            }
        }

        IEnumerator ApplyFade(float alphaFrom, float alphaTo)
        {
            float timeSpent = 0f;

            UpdateImageAlpha(alphaFrom);

            while (timeSpent < _currentFadeDelay)
            {
                timeSpent += Time.deltaTime;
                float fadeProgress = Mathf.Clamp01(timeSpent / _currentFadeDelay);
                float currentAlpha = Mathf.Lerp(alphaFrom, alphaTo, fadeProgress);

                UpdateImageAlpha(currentAlpha);

                yield return new WaitForEndOfFrame();
            }

            yield return new WaitForEndOfFrame();

            UpdateImageAlpha(alphaTo);

            _fadeFinished?.Invoke(alphaTo);
        }

        private void UpdateImageAlpha(float alphaValue)
        {
            if (_fadeCanvasGroup == null)
            {
                return;
            }

            if (!_fadeCanvasGroup.gameObject.activeSelf)
            {
                _fadeCanvasGroup.gameObject.SetActive(true);
            }

            _fadeCanvasGroup.alpha = alphaValue;

            if (alphaValue == 0 && _fadeCanvasGroup.gameObject.activeSelf)
            {
                _fadeCanvasGroup.gameObject.SetActive(false);
            }
        }
    }
}
