using Glitchborne;
using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Perform Boss Action", story: "Perform [Boss] action at [Moment]", category: "Action", id: "d6264aa5c34af0cf02cf384812f7a2a2")]
public partial class PerformBossAction : Action
{
    [SerializeReference] public BlackboardVariable<Boss> Boss;
    [SerializeReference] public BlackboardVariable<BossActions> Moment;

    protected override Status OnStart()
    {
        if (!Boss.Value) return Status.Uninitialized;

        switch (Moment.Value)
        {
            case BossActions.PlayerDetected:
                Boss.Value.PlayerDetected();
                break;
            case BossActions.BossDeath:
                Boss.Value.BossDead();
                break;
            default:
                throw new ArgumentOutOfRangeException();
        }
        
        return Status.Success;
    }
    
    public enum BossActions
    {
        PlayerDetected,
        BossDeath
    }
}

