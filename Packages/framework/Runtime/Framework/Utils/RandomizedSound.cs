using System.Collections.Generic;
using UnityEngine;

namespace Framework.Utils
{
    public class RandomizedSound : MonoBehaviour
    {
        [SerializeField]
        private bool _forceVolumeOnStart = false;

        [SerializeField]
        private float _forcedVolume = 1f;

        [SerializeField]
        private List<AudioSource> _audioSources;

        private void Awake()
        {
            if (null == _audioSources)
            {
                _audioSources = new List<AudioSource>();
            }
            if (_audioSources.Count == 0)
            {
                AudioSource[] audioInChildren = GetComponentsInChildren<AudioSource>();
                if (audioInChildren.Length > 0)
                {
                    _audioSources.AddRange(audioInChildren);
                }
            }
            if (_forceVolumeOnStart)
            {
                SetVolume(_forcedVolume);
            }
        }

        public void SetVolume(float volume)
        {
            foreach (AudioSource oneAudioSource in _audioSources)
            {
                oneAudioSource.volume = volume;
            }
        }

        public void Play()
        {
            if (null != _audioSources && _audioSources.Count > 0)
            {
                int randomizedIndex = UnityEngine.Random.Range(0, _audioSources.Count);
                _audioSources[randomizedIndex].Play();
            }
        }
    }
}