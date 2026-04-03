namespace Game{
    using System;

    public interface IGameEvent{
        void Subscribe<T>(Action<T> listener);
        void Unsubscribe<T>(Action<T> listener);
        void Trigger<T>(T eventData);
    }
}