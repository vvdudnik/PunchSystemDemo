using System;
using UnityEngine;
using Zenject;

namespace App.Logic
{
    public class GlobalAudioService : IInitializable, IDisposable
    {
        private readonly AudioClip _backgroundClip;
        private readonly GameObject _audioObject;
        private readonly AudioSource _audioSource;

        public GlobalAudioService(AudioClip backgroundClip)
        {
            _backgroundClip = backgroundClip;

            _audioObject = new GameObject("[Global Audio]");
            UnityEngine.Object.DontDestroyOnLoad(_audioObject);

            _audioSource = _audioObject.AddComponent<AudioSource>();
            _audioSource.loop = true;
            _audioSource.playOnAwake = false;
        }

        public void Initialize()
        {
            if (_backgroundClip == null)
            {
                Debug.LogWarning("[GlobalAudioService] Background clip is not assigned.");
                return;
            }

            _audioSource.clip = _backgroundClip;
            if (!_audioSource.isPlaying)
            {
                _audioSource.Play();
            }
        }

        public void Dispose()
        {
            if (_audioSource != null && _audioSource.isPlaying)
            {
                _audioSource.Stop();
            }

            if (_audioObject != null)
            {
                UnityEngine.Object.Destroy(_audioObject);
            }
        }
    }
}