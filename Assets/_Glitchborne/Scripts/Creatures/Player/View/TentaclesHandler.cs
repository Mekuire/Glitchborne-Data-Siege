using UnityEngine;

namespace Glitchborne
{
    public class TentaclesHandler : MonoBehaviour
    {
        [SerializeField] private Tentacle[] _tentacles;

        public void SetWaveAmplitude(float amplitude)
        {
            foreach (var tentacle in _tentacles)
            {
                tentacle.SetWaveAmplitude(amplitude);
            }
        }

        public void SetWaveFrequency(float waveFrequency)
        {
            foreach (var tentacle in _tentacles)
            {
                tentacle.SetWaveFrequency(waveFrequency);
            }
        }

        public void RestoreDefaultWaveSettings()
        {
            foreach (var tentacle in _tentacles)
            {
                tentacle.RestoreDefaultWaveSettings();
            }
        }
    }
}
