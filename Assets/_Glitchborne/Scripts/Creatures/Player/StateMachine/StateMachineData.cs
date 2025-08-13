using UnityEngine;

namespace Glitchborne
{
    public class StateMachineData
    {
        public Vector2 MoveInput { get; set; }
        public float Speed { get; set; }
        public bool IsMoving {  get; set; }
        public bool IsDashing { get; set; }
        public bool CanTakeDamage { get; set; }
        public MinimalTimer CanDashTimer { get; set; }
    }
}
