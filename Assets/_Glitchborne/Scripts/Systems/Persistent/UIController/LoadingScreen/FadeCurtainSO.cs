using UnityEngine;

namespace Glitchborne.UI
{
    [CreateAssetMenu(fileName = "LoadingScreenSO", menuName = "SO/LoadingScreenSO")]
    public class FadeCurtainSO : ScriptableObject
    {
        [field: SerializeField] public string FadePropertyName { get; private set; } = "_Fade";
        [field: SerializeField] public Material Material { get; private set; }
        [field: SerializeField] public AnimationCurve FadeInCurve { get; private set; }
        [field: SerializeField] public AnimationCurve FadeOutCurve { get; private set; }
        [field: SerializeField, Min(0.05f)] public float Duration { get; private set; } = 0.65f;
        [field: SerializeField] public float TransparentValue { get; private set; } = 0f;
        [field: SerializeField] public float VisibleValue { get; private set; } = 1f;
    }
}
