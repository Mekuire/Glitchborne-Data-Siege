using Heroicsolo.DI;
using System;
using System.Collections;
using UnityEngine.Events;

namespace Glitchborne.Events
{
    public class EventsManager : SystemBase, IEventsManager
    {
        private Hashtable _eventHash = new();

        // Register a listener for an event
        public void RegisterListener<T>(EventType eventType, UnityAction<T> listener)
        {
            UnityEvent<T> thisEvent = null;

            string eventKey = GetEventKey<T>(eventType);

            if (_eventHash.ContainsKey(eventKey))
            {
                thisEvent = (UnityEvent<T>)_eventHash[eventKey];
                thisEvent.AddListener(listener);
                _eventHash[eventType] = thisEvent;
            }
            else
            {
                thisEvent = new UnityEvent<T>();
                thisEvent.AddListener(listener);
                _eventHash.Add(eventKey, thisEvent);
            }
        }

        public void RegisterListener<T1, T2>(EventType eventType, UnityAction<T1, T2> listener)
        {
            UnityEvent<T1, T2> thisEvent = null;

            string eventKey = GetEventKey<T1, T2>(eventType);

            if (_eventHash.ContainsKey(eventKey))
            {
                thisEvent = (UnityEvent<T1, T2>)_eventHash[eventKey];
                thisEvent.AddListener(listener);
                _eventHash[eventType] = thisEvent;
            }
            else
            {
                thisEvent = new UnityEvent<T1, T2>();
                thisEvent.AddListener(listener);
                _eventHash.Add(eventKey, thisEvent);
            }
        }

        public void RegisterListener(EventType eventType, UnityAction listener)
        {
            UnityEvent thisEvent = null;

            if (_eventHash.ContainsKey(eventType))
            {
                thisEvent = (UnityEvent)_eventHash[eventType];
                thisEvent.AddListener(listener);
                _eventHash[eventType] = thisEvent;
            }
            else
            {
                thisEvent = new UnityEvent();
                thisEvent.AddListener(listener);
                _eventHash.Add(eventType, thisEvent);
            }
        }

        // Unregister a listener for an event
        public void UnregisterListener<T>(EventType eventType, UnityAction<T> listener)
        {
            UnityEvent<T> thisEvent = null;
            string eventKey = GetEventKey<T>(eventType);
            if (_eventHash.ContainsKey(eventKey))
            {
                thisEvent = (UnityEvent<T>)_eventHash[eventKey];
                thisEvent.RemoveListener(listener);
                _eventHash[eventType] = thisEvent;
            }
        }

        public void UnregisterListener<T1, T2>(EventType eventType, UnityAction<T1, T2> listener)
        {
            UnityEvent<T1, T2> thisEvent = null;
            string eventKey = GetEventKey<T1, T2>(eventType);
            if (_eventHash.ContainsKey(eventKey))
            {
                thisEvent = (UnityEvent<T1, T2>)_eventHash[eventKey];
                thisEvent.RemoveListener(listener);
                _eventHash[eventType] = thisEvent;
            }
        }

        public void UnregisterListener(EventType eventType, UnityAction listener)
        {
            UnityEvent thisEvent = null;

            if (_eventHash.ContainsKey(eventType))
            {
                thisEvent = (UnityEvent)_eventHash[eventType];
                thisEvent.RemoveListener(listener);
                _eventHash[eventType] = thisEvent;
            }
        }

        // Trigger an event (calls all listeners associated with this event)
        public void TriggerEvent<T>(EventType eventType, T value)
        {
            UnityEvent<T> thisEvent = null;
            string eventKey = GetEventKey<T>(eventType);
            if (_eventHash.ContainsKey(eventKey))
            {
                thisEvent = (UnityEvent<T>)_eventHash[eventKey];
                thisEvent.Invoke(value);
            }
        }

        public void TriggerEvent<T1, T2>(EventType eventType, T1 value1, T2 value2)
        {
            UnityEvent<T1, T2> thisEvent = null;
            string eventKey = GetEventKey<T1, T2>(eventType);
            if (_eventHash.ContainsKey(eventKey))
            {
                thisEvent = (UnityEvent<T1, T2>)_eventHash[eventKey];
                thisEvent.Invoke(value1, value2);
            }
        }

        public void TriggerEvent(EventType eventType)
        {
            UnityEvent thisEvent = null;

            if (_eventHash.ContainsKey(eventType))
            {
                thisEvent = (UnityEvent)_eventHash[eventType];
                thisEvent.Invoke();
            }
        }

        private string GetEventKey<T>(EventType eventType)
        {
            Type type = typeof(T);
            string key = $"{type}{eventType}";
            return key;
        }

        private string GetEventKey<T1, T2>(EventType eventType)
        {
            Type type1 = typeof(T1);
            Type type2 = typeof(T2);
            string key = $"{type1}{type2}{eventType}"; 
            return key;
        }
    }
}