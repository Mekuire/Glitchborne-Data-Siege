using Glitchborne.Audio;
using Glitchborne.GameInput;
using Heroicsolo.DI;
using UnityEngine;

namespace Glitchborne
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class Player : MonoBehaviour, IPlayerDamageable, IDirectionInfo, IPositionInfo, IMovingInfo, IDashingInfo, IImpulseProvider, IInjectable
    {
        [field: SerializeField] public Health Health { get; private set; }
        [field: SerializeField] public WeaponsManager WeaponsManager { get; private set; }

        [SerializeField] private TentaclesHandler _tentaclesHandler;
        [SerializeField] private EyeMovementHandler _eyeMovementHandler;
        [SerializeField] private DashEffectHandler _dashEffectHandler;
        [SerializeField] private GlitchEffectHandler _volume;

        [Inject] private UserInput _userInput;
        [Inject] private ISoundsManager _soundsManager;
        
        private GameplayCanvas _canvas;
        private Rigidbody2D _rigidbody;
        private PlayerStateMachine _stateMachine;
        private StateMachineData _stateMachineData;
        
        public PlayerConfigSO Config { get; private set; }
        public UserInput UserInput => _userInput;
        public ISoundsManager SoundsManager => _soundsManager;
        public SmoothMover Mover { get; private set; }
        public PlayerVisualsHandler VisualsHandler { get; private set; }
        public RigidbodyLayerExcluder LayerExcluder { get; private set; }
        public Vector2 Position => _rigidbody.position;
        public Rigidbody2D Rigidbody => _rigidbody;
        public Vector2 Direction => UserInput.MoveInput != Vector2.zero ? UserInput.MoveInput : WeaponsManager.AimDirection;
        public bool IsDashing => _stateMachineData.IsDashing;
        public bool IsMoving => UserInput.MoveInput != Vector2.zero || IsDashing;

        private void Update()
        {
            _stateMachine.HandleInput();
            _stateMachine.Update();

            WeaponsManager.RotateWeapon();

            //if (Input.GetKeyDown(KeyCode.Backspace)) ApplyDamage(100, Vector2.zero);
        }

        private void FixedUpdate()
        {
            _stateMachine.FixedUpdate();
        }

        private void OnDestroy()
        {
            InjectionManager.UnregisterObject<Player>();
        }
        
        public void Initialize
        (
            PlayerConfigSO config,
            GameplayCanvas gameplayCanvas
        )
        {
            Config = config;
            _canvas = gameplayCanvas;

            InjectionManager.RegisterObject(this);
        }

        public void PostInject()
        {
            // Health
            Health.Initialize(Config.MaxHealth);

            // Visuals
            _eyeMovementHandler.Initialize(Config.EyeMovementConfig, this);
            VisualsHandler = new PlayerVisualsHandler(_tentaclesHandler, _dashEffectHandler, _eyeMovementHandler, _volume);

            // Movement
            _rigidbody = GetComponent<Rigidbody2D>();
            Mover = new SmoothMover(_rigidbody, Config.SmoothSpeed);
            LayerExcluder = new RigidbodyLayerExcluder(_rigidbody);

            // State machine
            _stateMachineData = new StateMachineData();
            _stateMachine = new PlayerStateMachine(this, _stateMachineData);

            // UI
            _canvas.Initialize(Health);

            // Weapon
            WeaponsManager.Initialize(Config.WeaponsConfig, UserInput, transform, 
                this, Health, this, this, this, _canvas.WeaponUI, WeaponType.Hammer);
        }

        public void ApplyImpulse(Vector2 direction, float force)
        {
            _stateMachineData.IsDashing = false;
            Mover.ApplyImpulse(direction, force);
        }

        public void ApplyDamage(int amount, Vector3 attackerPosition)
        {
            if (_stateMachineData.CanTakeDamage == false) return;

            Health.ApplyDamage(amount);
            ApplyImpulse((transform.position - attackerPosition).normalized, Config.DamagedImpulseForce);

            _stateMachineData.CanTakeDamage = false;
        }
    }
}