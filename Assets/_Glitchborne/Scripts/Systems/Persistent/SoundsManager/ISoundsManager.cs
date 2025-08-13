using Heroicsolo.DI;
using UnityEngine;
using UnityEngine.Audio;

namespace Glitchborne.Audio
{
    public interface ISoundsManager : ISystem
    {
        void PlayClip(AudioClip clip, Vector2 position = default, Transform parent = null, AudioMixerGroup sfxGroup = null);
        void PlayClip(AudioResource clip, Vector2 position = default, Transform parent = null, AudioMixerGroup sfxGroup = null);
        void PlayPersistantClip(AudioClip clip, AudioMixerGroup mixerGroup = null);
        void PauseAllSounds();
        void UnPauseAllSounds();
    }
}