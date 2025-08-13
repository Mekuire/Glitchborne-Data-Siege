using UnityEngine;

namespace Glitchborne.Audio
{
    [CreateAssetMenu(fileName = "AudioFragmentSO", menuName = "SO/Audio/AudioFragmentSO")]
    public class AudioFragmentSO : ScriptableObject
    {
        public AudioClip audioClip;
        public Vector2 timeRange;
        public bool loop = false;

        public float GetClipLength()
        {
            return audioClip ? audioClip.length : 0f;
        }

        /// <summary>
        /// Создает новый AudioClip с заданным фрагментом исходного клипа.
        /// </summary>
        public AudioClip GetFragmentClip()
        {
            if (audioClip == null)
            {
                Debug.LogError("Ошибка: переданный аудиоклип = null");
                return null;
            }

            int frequency = audioClip.frequency;
            int channels = audioClip.channels;
            int totalSamples = audioClip.samples * channels;

            // Вычисляем начальный сэмпл и количество сэмплов
            float startTime = timeRange.x;
            float duration = timeRange.y - timeRange.x;
            int startSample = Mathf.FloorToInt(startTime * frequency * channels);
            int sampleCount = Mathf.FloorToInt(duration * frequency * channels);

            // Проверяем, чтобы startSample и sampleCount находились в допустимых пределах
            if (startSample < 0 || startSample >= totalSamples)
            {
                Debug.LogError($"Ошибка: startSample ({startSample}) выходит за границы аудиоданных ({totalSamples})");
                return null;
            }

            if (sampleCount <= 0)
            {
                Debug.LogError($"Ошибка: sampleCount ({sampleCount}) некорректное значение.");
                return null;
            }

            // Обрезаем sampleCount, чтобы не выйти за границы
            if (startSample + sampleCount > totalSamples)
            {
                sampleCount = totalSamples - startSample;
            }

            float[] data = new float[totalSamples];
            audioClip.GetData(data, 0);

            float[] cutData = new float[sampleCount];
            System.Array.Copy(data, startSample, cutData, 0, sampleCount);

            // Создаём новый аудиоклип и загружаем в него нарезанные данные
            AudioClip newClip = AudioClip.Create("CutClip", sampleCount / channels, channels, frequency, false);
            newClip.SetData(cutData, 0);

            return newClip;
        }
    }
}
