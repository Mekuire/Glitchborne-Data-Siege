using Heroicsolo.DI;
using UnityEngine;

namespace Glitchborne.UI
{
    public class PersistentUIController : SystemBase
    {
        [SerializeField] private FadeCurtainSO _config;
        [field: SerializeField] public FadeCurtain FadeCurtain { get; private set; }

        private void Awake()
        {
            InjectionManager.RegisterObject((IFadeCurtain)FadeCurtain);

            FadeCurtain.SetLoadingScreen(_config);
        }

        protected override void OnDestroy()
        {
            InjectionManager.UnregisterObject<IFadeCurtain>();

            base.OnDestroy();
        }
    }
}
