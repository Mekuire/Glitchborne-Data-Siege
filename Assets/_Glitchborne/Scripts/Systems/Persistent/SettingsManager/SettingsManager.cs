using Heroicsolo.DI;
using UnityEngine;
using UnityEngine.Audio;

namespace Glitchborne
{
    public class SettingsManager : SystemBase
    {
        [SerializeField] private AudioMixer _audioMixer;
        
        public VolumeHandler VolumeHandler { get; private set; }

        protected override void Start()
        {
            base.Start();
            
            VolumeHandler = new VolumeHandler(_audioMixer);
        }
    }
}
