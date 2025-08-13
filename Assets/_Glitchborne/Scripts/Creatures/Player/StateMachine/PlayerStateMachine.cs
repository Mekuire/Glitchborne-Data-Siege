using System.Collections.Generic;

namespace Glitchborne
{
    public class PlayerStateMachine : StateMachine
    {
        public PlayerStateMachine(Player player, StateMachineData data)
        {
            _states = new List<IState>()
            {
                new IdlingState(this, player, data),
                new MovingState(this, player, data),
                new DashingState(this, player, data),
                new DamageTakenState(this, player, data),
                new DeathState(this, player, data)
            };

            _currentState = _states[0];
            _currentState.Enter();
        }
    }
}
