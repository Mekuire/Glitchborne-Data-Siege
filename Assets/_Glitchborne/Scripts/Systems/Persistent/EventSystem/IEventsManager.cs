using Heroicsolo.DI;
using UnityEngine.Events;

namespace Glitchborne.Events
{
    public interface IEventsManager : ISystem
    {
        void RegisterListener(EventType eventType, UnityAction listener);
        void RegisterListener<T>(EventType eventType, UnityAction<T> listener);
        void RegisterListener<T1, T2>(EventType eventType, UnityAction<T1, T2> listener);

        void UnregisterListener(EventType eventType, UnityAction listener);
        void UnregisterListener<T>(EventType eventType, UnityAction<T> listener);
        void UnregisterListener<T1, T2>(EventType eventType, UnityAction<T1, T2> listener);

        void TriggerEvent(EventType eventType);
        void TriggerEvent<T>(EventType eventType, T value);
        void TriggerEvent<T1, T2>(EventType eventType, T1 value1, T2 value2);
    }
}