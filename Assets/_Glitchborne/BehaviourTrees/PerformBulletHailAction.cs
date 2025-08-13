using Glitchborne;
using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Perform Bullet Hail", story: "Perform [BulletHail] at [Position]", category: "Action", id: "d55835d7d23201fde9492dda3cbeb0d2")]
public partial class PerformBulletHailAction : Action
{
    [SerializeReference] public BlackboardVariable<BulletsHail> BulletHail;
    [SerializeReference] public BlackboardVariable<Transform> Position;
    [SerializeReference] public BlackboardVariable<float> Gap;

    protected override Status OnStart()
    {
        if (BulletHail.Value == null || Position.Value == null)
        {
            LogFailure("Bullet hail cant be started.");
            return Status.Failure;
        }

        BulletHail.Value.SetBulletHail(Position.Value, Gap.Value);
        BulletHail.Value.StartBulletHail();

        return Status.Success;
    }
}

