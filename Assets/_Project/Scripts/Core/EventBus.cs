using System;
using System.Collections.Generic;

namespace DungeonCrawler
{
    public static class EventBus
    {
        private static readonly Dictionary<Type, Delegate> _events = new();

        public static void Subscribe<T>(Action<T> callback)
        {
            Type type = typeof(T);
            if (_events.ContainsKey(type))
                _events[type] = Delegate.Combine(_events[type], callback);
            else
                _events[type] = callback;
        }

        public static void Unsubscribe<T>(Action<T> callback)
        {
            Type type = typeof(T);
            if (_events.ContainsKey(type))
            {
                _events[type] = Delegate.Remove(_events[type], callback);
                if (_events[type] == null)
                    _events.Remove(type);
            }
        }

        public static void Publish<T>(T eventData)
        {
            Type type = typeof(T);
            if (_events.TryGetValue(type, out Delegate handler))
                ((Action<T>)handler)?.Invoke(eventData);
        }
    }
}
