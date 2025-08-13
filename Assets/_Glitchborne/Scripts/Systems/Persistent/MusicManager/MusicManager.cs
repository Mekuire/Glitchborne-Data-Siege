using Cysharp.Threading.Tasks;
using DG.Tweening;
using Glitchborne.Extensions;
using Heroicsolo.DI;
using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.Audio;

namespace Glitchborne.Audio
{
    public class MusicManager : SystemBase, IMusicManager
    {
        [SerializeField] private AudioMixerGroup _musicMixerGroup;
        
        private List<AudioSource> _audioSources = new();

        private CancellationTokenSource _cts;

        private void Awake()
        {
            for (int i = 0; i < 3; i++)
            {
                AudioSource source = gameObject.AddComponent<AudioSource>();

                if (_musicMixerGroup)
                {
                    source.outputAudioMixerGroup = _musicMixerGroup;
                }

                source.playOnAwake = false;
                source.loop = true;

                _audioSources.Add(source);
            }

            ResetCancellationTokenSource();
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();

            DisposeCurrentOperation();
        }

        public void PlayMusic(AudioClip newMusic, float transitionDuration = 1f, float fadeInDelay = 0.3f)
        {
            ResetCancellationTokenSource();
            PlayMusicInternal(newMusic, transitionDuration, fadeInDelay).Forget();
        }

        public void PlayMusicWithTransitionClip(AudioClip newMusic, AudioClip transitionClip, float fadeOutTime, float transitionClipDelay, float fadeInTime, float delayBetweenClips)
        {
            ResetCancellationTokenSource();
            PlayMusicWithTransitionInternal(newMusic, transitionClip, fadeOutTime, transitionClipDelay, fadeInTime, delayBetweenClips).Forget();
        }

        public void StopAllMusic(float duration)
        {
            ResetCancellationTokenSource();
            StopAllMusicInternal(duration).Forget();
        }

        public void PauseMusic(float durationTime = 0f)
        {
            ResetCancellationTokenSource();
            PauseMusicInternal(durationTime).Forget();
        }

        public void UnPauseMusic(float durationTime = 0f)
        {
            ResetCancellationTokenSource();
            UnPauseMusicInternal(durationTime).Forget();
        }

        private async UniTask PlayMusicInternal(AudioClip newMusic, float transitionDuration, float fadeInDelay)
        {
            CancellationToken token = _cts.Token;

            AudioSource currentSource = GetAudioSource();
            AudioSource newSource = currentSource == _audioSources[0] ? _audioSources[1] : _audioSources[0];

            newSource.loop = true;
            newSource.clip = newMusic;
            newSource.volume = 0f;
            newSource.Play();

            await UniTask.Delay(TimeSpan.FromSeconds(fadeInDelay), cancellationToken: token);

            await UniTask.WhenAll
            (
                ChangeVolumeSmoothly(currentSource, 0f, transitionDuration, token),
                ChangeVolumeSmoothly(newSource, 1f, transitionDuration, token)
            );

            currentSource.Stop();
        }

        private async UniTask PlayMusicWithTransitionInternal(AudioClip newMusic, AudioClip transitionClip, float fadeOutTime, float transitionClipDelay, float fadeInTime, float delayBetweenClips)
        {
            CancellationToken token = _cts.Token;

            AudioSource currentSource = GetAudioSource();
            AudioSource transitionSource = _audioSources.GetRandomElementExcept(currentSource);
            AudioSource newSource = _audioSources.GetRandomElementExcept(currentSource, transitionSource);

            ChangeVolumeSmoothly(currentSource, 0f, fadeOutTime, token).Forget();

            await UniTask.Delay(TimeSpan.FromSeconds(transitionClipDelay), cancellationToken: token);

            transitionSource.clip = transitionClip;
            transitionSource.loop = false;
            transitionSource.volume = 1f;
            transitionSource.Play();

            await UniTask.Delay(TimeSpan.FromSeconds(delayBetweenClips), cancellationToken: token);

            newSource.clip = newMusic;
            newSource.loop = true;
            newSource.volume = 0f;
            newSource.Play();

            await ChangeVolumeSmoothly(newSource, 1f, fadeInTime, token);

            currentSource.Stop();
            transitionSource.Stop();
        }

        private async UniTask PauseMusicInternal(float durationTime)
        {
            await MakeSourcesTransition(0f, durationTime);
            foreach (var source in _audioSources) source.Pause();
        }

        private async UniTask UnPauseMusicInternal(float durationTime)
        {
            foreach (var source in _audioSources) source.UnPause();
            await MakeSourcesTransition(1f, durationTime);
        }

        private async UniTask StopAllMusicInternal(float duration)
        {
            await MakeSourcesTransition(0f, duration);
            foreach (var source in _audioSources) source.Stop();
        }

        private async UniTask MakeSourcesTransition(float targetValue, float duration)
        {
            CancellationToken token = _cts.Token;

            await UniTask.WhenAll
            (
                ChangeVolumeSmoothly(_audioSources[0], targetValue, duration, token),
                ChangeVolumeSmoothly(_audioSources[1], targetValue, duration, token),
                ChangeVolumeSmoothly(_audioSources[2], targetValue, duration, token)
            );
        }

        private async UniTask ChangeVolumeSmoothly(AudioSource source, float targetVolume, float duration, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();

            await source.DOFade(targetVolume, duration).SetUpdate(true).WithCancellation(token);
        }

        private AudioSource GetAudioSource()
        {
            foreach (var source in _audioSources)
            {
                if (source.isPlaying)
                {
                    return source;
                }
            }
            return _audioSources[0];
        }

        /// <summary>
        /// ���������� ������� CancellationTokenSource: ���� �� ����������, �������� ������� �������� � ������ �����.
        /// </summary>
        private void ResetCancellationTokenSource()
        {
            if (_cts != null)
            {
                DisposeCurrentOperation();
            }
            _cts = new CancellationTokenSource();
        }

        private void DisposeCurrentOperation()
        {
            _cts?.Cancel();
            _cts?.Dispose();
        }
    }
}
