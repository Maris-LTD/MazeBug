using System;
using UnityEngine;
using VContainer;

namespace Game
{
    using UniRx;

    public class CountdownController : ICountdown
    {
        private readonly CountdownBar _countdownBar;
        
        private float _countdownDuration;
        private float _elapsedTime;
        private IDisposable _countdownDisposable;
        private Action _countdownFinishedCallback;

        [Inject]
        public CountdownController(CountdownBar countdownBar) { _countdownBar = countdownBar; }

        public void StartCountdown(float duration, Action onCountdownFinished)
        {
            _countdownDuration = duration;
            _countdownFinishedCallback = onCountdownFinished;
            Reset();

            _countdownDisposable = Observable.Interval(TimeSpan.FromSeconds(1)).Subscribe(_ => { Tick(); });
        }
        
        public void PauseCountdown()
        {
            _countdownDisposable?.Dispose();
        }
        
        public void ResumeCountdown()
        {
            _countdownDisposable = Observable.Interval(TimeSpan.FromSeconds(1)).Subscribe(_ => { Tick(); });
        }

        public void StopCountdown()
        {
            _countdownDisposable?.Dispose();
        }
        
        public float GetRemainingTime()
        {
            return Mathf.Max(0, _countdownDuration - _elapsedTime);
        }

        public float GetFillAmount()
        {
            if (_countdownDuration <= 0) return 0;
            return Mathf.Clamp01((_countdownDuration - _elapsedTime) / _countdownDuration);
        }

        private void Tick()
        {
            _elapsedTime += 1;
            float fillAmount = (_countdownDuration - _elapsedTime) / _countdownDuration;
            _countdownBar.SetFillAmount(fillAmount);
            if (_elapsedTime >= _countdownDuration)
            {
                _countdownFinishedCallback?.Invoke();
                _countdownDisposable?.Dispose();
            }
        }

        private void Reset()
        {
            _countdownBar.SetFillAmount(1f);
            _elapsedTime = 0;
            _countdownDisposable?.Dispose();
        }
    }
}