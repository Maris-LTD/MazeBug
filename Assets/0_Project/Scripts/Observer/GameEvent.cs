namespace Game
{
    using System;
    using System.Collections.Generic;

    public class GameEvent : IGameEvent
    {
        private readonly Dictionary<Type, Delegate> _listeners = new();

        public void Subscribe<T>(Action<T> listener)
        {
            var type = typeof(T);
            if (_listeners.TryGetValue(type, out var existing))
                _listeners[type] = Delegate.Combine(existing, listener);
            else
                _listeners[type] = listener;
        }

        public void Unsubscribe<T>(Action<T> listener)
        {
            var type = typeof(T);
            if (_listeners.TryGetValue(type, out var existing))
            {
                var updated = Delegate.Remove(existing, listener);
                if (updated == null)
                    _listeners.Remove(type);
                else
                    _listeners[type] = updated;
            }
        }

        public void Trigger<T>(T eventData)
        {
            if (_listeners.TryGetValue(typeof(T), out var existing))
                ((Action<T>)existing)?.Invoke(eventData);
        }
    }
}