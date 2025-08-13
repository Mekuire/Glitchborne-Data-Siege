using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Glitchborne.UI
{
    [RequireComponent(typeof(Image))]
    public class FadeCurtain : MonoBehaviour, IFadeCurtain
    {
        private FadeCurtainSO _config;
        private Image _image;
        private Material _transitionMaterial;
        private int _fadePropertyId;
        private Tween _tween;

        public bool IsFading { get; private set; }

        public void PostInject()
        {
            _image = GetComponent<Image>();
            _image.enabled = false;
        }

        public void SetLoadingScreen(FadeCurtainSO loadingScreenSO)
        {
            if (loadingScreenSO == null)
            {
                Debug.LogError("LoadindScreen config is null", this);
                return;
            }

            _config = loadingScreenSO;
            _image.material = _config.Material;
            _transitionMaterial = _image.material;

            _fadePropertyId = Shader.PropertyToID(_config.FadePropertyName);
            _transitionMaterial.SetFloat(_fadePropertyId, _config.TransparentValue);
            _image.color = new Color(_image.color.r, _image.color.g, _image.color.b, 1f);
        }

        public async UniTask FadeIn()
        {
            _transitionMaterial.SetFloat(_fadePropertyId, _config.TransparentValue);
            Debug.Log("Fade In");

            IsFading = true;
            _image.enabled = true;

            _tween?.Kill();
            _tween = _transitionMaterial.DOFloat(_config.VisibleValue, _fadePropertyId, _config.Duration / 2f)
                .SetEase(_config.FadeInCurve)
                .SetUpdate(true);

            await _tween.WithCancellation(destroyCancellationToken);
        }

        public async UniTask FadeOut()
        {
            _transitionMaterial.SetFloat(_fadePropertyId, _config.VisibleValue);
            Debug.Log("Fade Out");

            _tween?.Kill();
            _tween = _transitionMaterial.DOFloat(_config.TransparentValue, _fadePropertyId, _config.Duration / 2f)
                .SetEase(_config.FadeOutCurve)
                .SetUpdate(true);

            await _tween.WithCancellation(destroyCancellationToken);

            _image.enabled = false;
            IsFading = false;
        }

        private void OnDisable()
        {
            _tween?.Kill();
        }
    }
}