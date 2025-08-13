using Heroicsolo.DI;
using UnityEngine;

namespace Glitchborne
{
    public interface IMusicManager : ISystem
    {
        void PlayMusic(AudioClip newMusic, float transitionDuration, float secondClipTransitionDelay);
        void PlayMusicWithTransitionClip(AudioClip newMusic, AudioClip transitionClip, float transitionDuration, float transitionClipDelay, float secondClipTransitionDuration, float delayBetweenClips);
        void PauseMusic(float durationTime);
        void UnPauseMusic(float durationTime);
        void StopAllMusic(float duration);
    }
}

