namespace Glitchborne
{
    public abstract class MovementState : IState
    {
        protected readonly Player _player;
        protected IStateSwitcher StateSwitcher;
        protected StateMachineData Data;

        public MovementState(IStateSwitcher stateSwitcher, Player player, StateMachineData data)
        {
            _player = player;
            Data = data;
            StateSwitcher = stateSwitcher;
            Data.CanDashTimer = MinimalTimer.Start(0f);
            Data.CanTakeDamage = true;
        }

        public virtual void Enter()
        {
            _player.Health.OnTakeDamage.AddListener(SwitchToDamagedState);
            _player.Health.OnDead.AddListener(SwitchToDeathState);
        }

        public virtual void HandleInput()
        {
            Data.MoveInput = _player.UserInput.MoveInput;
        }

        public virtual void Update()
        {
        }


        public virtual void FixedUpdate()
        {
            _player.Mover.Move(Data.MoveInput * Data.Speed);
        }

        public virtual void Exit()
        {
            _player.Health.OnTakeDamage.RemoveListener(SwitchToDamagedState);
            _player.Health.OnDead.RemoveListener(SwitchToDeathState);
        }

        private void SwitchToDamagedState()
        {
            StateSwitcher.SwitchState<DamageTakenState>();
        }

        private void SwitchToDeathState()
        {
            StateSwitcher.SwitchState<DeathState>();
        }
    }
}
