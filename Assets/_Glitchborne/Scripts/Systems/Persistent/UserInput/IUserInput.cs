using Heroicsolo.DI;
using System;
using UnityEngine;

namespace Glitchborne.GameInput
{
    public interface IUserInput : ISystem
    {
        public Vector2 MoveInput { get; }
        public Vector2 AimInput { get; }
        public bool AttackPressed { get; }
        public bool DashPressed { get; }
        public bool InteractPressed { get; }

        public bool AttackWasPressed { get; }
        public bool AttackWasReleased { get; }

        public bool DashWasPressed { get; }

        event Action InteractWasReleased;
    }
}

