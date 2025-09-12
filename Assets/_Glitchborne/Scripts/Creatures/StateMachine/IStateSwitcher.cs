namespace Glitchborne
{
    public interface IStateSwitcher
    {
        void SwitchState<T>() where T : IState;
    }
}

