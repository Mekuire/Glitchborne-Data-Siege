using Glitchborne;
using System;
using Unity.Behavior;
using UnityEngine;
using Unity.Properties;

#if UNITY_EDITOR
[CreateAssetMenu(menuName = "Behavior/Event Channels/PlayerDetected")]
#endif
[Serializable, GeneratePropertyBag]
[EventChannelDescription(name: "PlayerDetected", message: "[Enemy] detected the [Player]", category: "Events", id: "19e39ec428237b0f0d4cb80570011f45")]
public partial class PlayerDetected : EventChannelBase
{
    public delegate void PlayerDetectedEventHandler(Boss Enemy, Player Player);
    public event PlayerDetectedEventHandler Event; 

    public void SendEventMessage(Boss Enemy, Player Player)
    {
        Event?.Invoke(Enemy, Player);
    }

    public override void SendEventMessage(BlackboardVariable[] messageData)
    {
        BlackboardVariable<Boss> EnemyBlackboardVariable = messageData[0] as BlackboardVariable<Boss>;
        var Enemy = EnemyBlackboardVariable != null ? EnemyBlackboardVariable.Value : default(Boss);

        BlackboardVariable<Player> PlayerBlackboardVariable = messageData[1] as BlackboardVariable<Player>;
        var Player = PlayerBlackboardVariable != null ? PlayerBlackboardVariable.Value : default(Player);

        Event?.Invoke(Enemy, Player);
    }

    public override Delegate CreateEventHandler(BlackboardVariable[] vars, System.Action callback)
    {
        PlayerDetectedEventHandler del = (Enemy, Player) =>
        {
            BlackboardVariable<Boss> var0 = vars[0] as BlackboardVariable<Boss>;
            if(var0 != null)
                var0.Value = Enemy;

            BlackboardVariable<Player> var1 = vars[1] as BlackboardVariable<Player>;
            if(var1 != null)
                var1.Value = Player;

            callback();
        };
        return del;
    }

    public override void RegisterListener(Delegate del)
    {
        Event += del as PlayerDetectedEventHandler;
    }

    public override void UnregisterListener(Delegate del)
    {
        Event -= del as PlayerDetectedEventHandler;
    }
}

