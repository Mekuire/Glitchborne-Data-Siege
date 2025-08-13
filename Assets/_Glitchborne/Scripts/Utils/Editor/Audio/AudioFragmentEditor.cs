using Cysharp.Threading.Tasks;
using System.Threading;
using UnityEditor;
using UnityEngine;

namespace Glitchborne.Audio
{
    [CustomEditor(typeof(AudioFragmentSO))]
    public class AudioFragmentEditor : UnityEditor.Editor
    {
        private AudioSource _previewSource;
        private bool _isPlaying = false;

        private void OnEnable()
        {
            _previewSource = EditorUtility.CreateGameObjectWithHideFlags(
                "AudioPreview", HideFlags.HideAndDontSave, typeof(AudioSource)
            ).GetComponent<AudioSource>();
        }

        private void OnDisable()
        {
            if (_previewSource != null)
                DestroyImmediate(_previewSource.gameObject);
        }

        public override void OnInspectorGUI()
        {
            AudioFragmentSO fragment = (AudioFragmentSO)target;

            EditorGUI.BeginChangeCheck();

            fragment.audioClip = (AudioClip)EditorGUILayout.ObjectField("Audio Clip", fragment.audioClip, typeof(AudioClip), false);

            float clipLength = fragment.GetClipLength();

            if (clipLength > 0f)
            {
                if (fragment.audioClip != null)
                {
                    EditorGUILayout.LabelField($"Clip Length: {clipLength:F2} sec");
                    EditorGUILayout.MinMaxSlider("Time Range", ref fragment.timeRange.x, ref fragment.timeRange.y, 0f, clipLength);
                }

                fragment.timeRange = new Vector2(
                    Mathf.Clamp(fragment.timeRange.x, 0, clipLength),
                    Mathf.Clamp(fragment.timeRange.y, fragment.timeRange.x, clipLength)
                );

                fragment.loop = EditorGUILayout.Toggle("Loop Playback", fragment.loop);

                if (fragment.timeRange.x != fragment.timeRange.y)
                {
                    GUILayout.BeginHorizontal();

                    if (GUILayout.Button("Play"))
                    {
                        PlayPreview(fragment);
                    }
                    if (GUILayout.Button("Stop"))
                    {
                        StopPreview();
                    }

                    GUILayout.EndHorizontal();
                }
                else
                {
                    if (_isPlaying)
                    {
                        StopPreview();
                    }
                }
            }

            if (EditorGUI.EndChangeCheck())
            {
                EditorUtility.SetDirty(fragment);
            }
        }

        private void PlayPreview(AudioFragmentSO fragment)
        {
            if (fragment.audioClip == null || _previewSource == null)
            {
                Debug.LogWarning("Cant play preview due to Null.");
                return;
            }

            AudioClip cutClip = fragment.GetFragmentClip();

            if (cutClip == null)
            {
                Debug.LogWarning("Failed to generate audio fragment.");
                return;
            }

            StopPreview();
            _previewSource.clip = cutClip;
            _previewSource.loop = fragment.loop;
            _previewSource.Play();
            _isPlaying = true;
        }

        private void StopPreview()
        {
            if (_previewSource.isPlaying)
                _previewSource.Stop();

            _isPlaying = false;
        }
    }
}
