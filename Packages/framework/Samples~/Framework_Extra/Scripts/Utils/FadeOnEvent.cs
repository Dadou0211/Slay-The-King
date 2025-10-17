using Framework.Tools;
using System.Collections;
using UnityEngine;

namespace Framework.WithDependencies.Utils
{
    public class FadeOnEvent : MonoBehaviour
    {
#if IMPORTEDPACKAGE_SCRIPTABLE_OBJECT_ARCHITECTURE
        [Header("Event")]
        [SerializeField] ScriptableObjectArchitecture.GameEventBase _eventToListen;
        [SerializeField] ScriptableObjectArchitecture.GameEventBase _eventToFireOnFade;
#endif

        [Header("Fade Settings")]
        [SerializeField] float _delayBeforeFading = 2f;
        [SerializeField] float _fadeDuration = 3f;
        [SerializeField] float _delayBeforeFadingOut = 3f;

        private MainCameraFader _screenFader;
        private bool _isFading = false;

        private void Awake()
        {
            _screenFader = FindObjectOfType<MainCameraFader>();
#if IMPORTEDPACKAGE_SCRIPTABLE_OBJECT_ARCHITECTURE
            _eventToListen.AddListener(OnEventRaised);
#endif
        }

        private void OnEventRaised ()
        {
            if (_screenFader != null && !_isFading)
            {
                _isFading = true;
                StartCoroutine(DelayedFadeIn(_delayBeforeFading));
            }
        }

        private IEnumerator DelayedFadeIn (float delay)
        {
            yield return new WaitForSeconds(delay);
            _screenFader.FadeFinished += OnFadeFinished;
            _screenFader.DoFade(1f, _fadeDuration);
        }

        private void OnFadeFinished (float _)
        {
            _isFading = false;
#if IMPORTEDPACKAGE_SCRIPTABLE_OBJECT_ARCHITECTURE
            if(_eventToFireOnFade)
            {
                _eventToFireOnFade.Raise();
            }
#endif
            if (_screenFader != null)
            {
                _screenFader.FadeFinished -= OnFadeFinished;
                StartCoroutine(DelayedFadeOut(_delayBeforeFadingOut));
            }
        }

        private IEnumerator DelayedFadeOut (float delay)
        {
            yield return new WaitForSeconds(delay);
            if (_screenFader != null)
            {
                _screenFader.DoFade(0f, _fadeDuration);
            }   
        }
    }
}
