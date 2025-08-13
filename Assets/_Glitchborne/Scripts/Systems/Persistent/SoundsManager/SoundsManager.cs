using Heroicsolo.DI;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

namespace Glitchborne.Audio
{
    public class SoundsManager : SystemBase, ISoundsManager
    {
        [SerializeField] private SFXSource _soundFXPrefab;
        [SerializeField] private AudioMixerGroup _soundFXMixerGroup;

        private List<SFXSource> _temporarySources = new();

        private SFXSource _persistantSource;

        private void Awake()
        {
            SceneManager.sceneUnloaded += ClearSourcesList;

            SetupPersistantSource();
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();

            SceneManager.sceneUnloaded -= ClearSourcesList;
        }

        public void PlayClip(AudioClip clip, Vector2 position = default, Transform followTransform = null, AudioMixerGroup sfxGroup = null)
        {
            if (!clip)
            {
                Debug.LogError("Clip is null");
                return;
            }

            SFXSource sfxSource = GetFreeAudioSource();

            if (!followTransform)
            {
                sfxSource.transform.localPosition = position;
            }

            _temporarySources.Add(sfxSource);

            sfxSource.Play(clip, followTransform, sfxGroup ?? _soundFXMixerGroup);
        }

        public void PlayClip(AudioResource clipResource, Vector2 position = default, Transform followTransform = null, AudioMixerGroup sfxGroup = null)
        {
            if (clipResource == null)
            {
                Debug.LogError("Clip is null");
                return;
            }

            SFXSource sfxSource = GetFreeAudioSource();

            if (followTransform == null)
            {
                sfxSource.transform.localPosition = position;
            }

            _temporarySources.Add(sfxSource);

            sfxSource.Play(clipResource, followTransform, sfxGroup ?? _soundFXMixerGroup);
        }

        public void PlayPersistantClip(AudioClip clip, AudioMixerGroup mixerGroup = null)
        {
            if (_persistantSource.CanPlayClip())
            {
                _persistantSource.gameObject.SetActive(true);
                _persistantSource.Play(clip, mixerGroup: mixerGroup);
            }
        }

        public void PauseAllSounds()
        {
            _temporarySources.ForEach(source => source.Pause());
        }

        public void UnPauseAllSounds()
        {
            _temporarySources.ForEach(source => source.UnPause());
        }

        private SFXSource GetFreeAudioSource()
        {
            SFXSource freeSource = _temporarySources.Find(s => s.CanPlayClip());

            if (freeSource == null)
            {
                freeSource = Instantiate(_soundFXPrefab);
                freeSource.Initialize();
                
                _temporarySources.Add(freeSource);
            }

            freeSource.gameObject.SetActive(true);

            return freeSource;
        }

        private void SetupPersistantSource()
        {
            _persistantSource = Instantiate(_soundFXPrefab, parent: transform);
            _persistantSource.Initialize();
            _persistantSource.SetSpatialBlend(0f);
            _persistantSource.SetMixerGroup(_soundFXMixerGroup);
        }

        /// <summary>
        /// ������� ������ ���������� ����� ��������� ����� �����
        /// </summary>
        private void ClearSourcesList(Scene _)
        {
            _temporarySources.Clear();
        }
    }
}