namespace Game
{
    public interface ICountdown
    {
        public void StartCountdown(float duration, System.Action onCountdownFinished);
        public void PauseCountdown();
        public void ResumeCountdown();
        public void StopCountdown();
        public float GetRemainingTime();
        public float GetFillAmount();
    }
}