using DG.Tweening;
using UnityEngine;

namespace Glitchborne
{
    public class SpriteFlipper : MonoBehaviour
    {
        [SerializeField] private float flipInterval = 0.3f;

        private SpriteRenderer _sr;
        private Sequence _seq;

        private void Awake()
        {
            _sr = GetComponent<SpriteRenderer>();

            _seq = DOTween.Sequence()
                .AppendInterval(flipInterval)
                .AppendCallback(() =>
                {
                    _sr.flipX = !_sr.flipX;
                })
                .SetLoops(-1, LoopType.Restart)
                .SetLink(gameObject);
        }

        private void OnEnable()
        {
            _seq?.Play();
        }

        private void OnDisable()
        {
            _seq?.Pause();
        }
    }
}
