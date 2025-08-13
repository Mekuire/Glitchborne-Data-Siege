using Cysharp.Threading.Tasks;
using Glitchborne.Pool;
using System;
using System.Threading;
using UnityEngine;
using UnityEngine.Audio;

namespace Glitchborne.Audio
{
    [RequireComponent(typeof(AudioSource))]
    public class SFXSource : MonoBehaviour
    {
        private AudioSource _audioSource;
        private CancellationToken _cancellationToken;
        private bool _isPaused;

        public void Initialize()
        {
            _audioSource = GetComponent<AudioSource>();
            _cancellationToken = destroyCancellationToken;
        }

        public void Play(AudioClip clip, Transform followTransform = null, AudioMixerGroup mixerGroup = null)
        {
            _isPaused = false;
            _audioSource.outputAudioMixerGroup = mixerGroup;
            _audioSource.PlayOneShot(clip);

            PlayClipInternal(followTransform).Forget();
        }

        public void Play(AudioResource clipResource, Transform followTransform = null, AudioMixerGroup mixerGroup = null)
        {
            _isPaused = false;
            _audioSource.outputAudioMixerGroup = mixerGroup;
            _audioSource.resource = clipResource;
            _audioSource.Play();

            PlayClipInternal(followTransform).Forget();
        }

        public void Pause()
        {
            _audioSource.Pause();
            _isPaused = true;
        }

        public void UnPause()
        {
            _audioSource.UnPause();
            _isPaused = false;
        }

        public bool CanPlayClip()
        {
            return _isPaused == false && _audioSource.isPlaying == false;
        }

        public void SetSpatialBlend(float value)
        {
            value = Mathf.Clamp01(value);
            _audioSource.spatialBlend = value;
        }
        
        public void SetMixerGroup(AudioMixerGroup group)
        {
            _audioSource.outputAudioMixerGroup = group;
        }

        private async UniTaskVoid PlayClipInternal(Transform followTransform)
        {
            try
            {
                while (_isPaused || _audioSource.isPlaying)
                {
                    if (followTransform != null)
                    {
                        transform.position = followTransform.position;
                    }

                    await UniTask.Yield(_cancellationToken);
                }

                _cancellationToken.ThrowIfCancellationRequested();
                DisableSource();
            }
            catch (OperationCanceledException)
            {
                Debug.LogWarning("Clip stopped");
            }
        }

        private void DisableSource()
        {
            transform.localPosition = Vector3.zero;
            _audioSource.Stop();
            _audioSource.resource = null;
            _audioSource.clip = null;
            gameObject.SetActive(false);
        }
    }
}
