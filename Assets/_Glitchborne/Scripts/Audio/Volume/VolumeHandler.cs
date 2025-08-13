using UnityEngine;
using UnityEngine.Audio;

namespace Glitchborne
{
    public class VolumeHandler
    {
        public float CurrentMusicVolume { get; private set; } = 10;
        public float CurrentSFXVolume { get; private set; } = 10;
        public float CurrentAmbientVolume { get; private set; } = 10;
        
        private const string MUSIC_VOLUME_KEY = "MusicVolume";
        private const string SFX_VOLUME_KEY = "SoundFXVolume";
        private const string AMBIENT_VOLUME_KEY = "AmbientVolume";
        
        private readonly AudioMixer _audioMixer;

        public VolumeHandler(AudioMixer audioMixer)
        {
            _audioMixer = audioMixer;
        }

        public void ChangeMusicVolume(float value)
        {
            CurrentMusicVolume = value;
            ChangeVolume(MUSIC_VOLUME_KEY, value);
        }

        public void ChangeSFXVolume(float value)
        {
            CurrentSFXVolume = value;
            ChangeVolume(SFX_VOLUME_KEY, value);
        }
        
        public void ChangeAmbientVolume(float value)
        {
            CurrentAmbientVolume = value;
            ChangeVolume(AMBIENT_VOLUME_KEY, value);
        }

        private void ChangeVolume(string key, float value)
        {
            value = value == 0 ? 0.0001f : value;

            _audioMixer.SetFloat(key, (Mathf.Log10(value) * 20f) - 20f);
        }
    }
}