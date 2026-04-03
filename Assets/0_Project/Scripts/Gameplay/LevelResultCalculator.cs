namespace Game
{
    public class LevelResultCalculator : ICalculateLevelResult
    {
        public int Calculate(float fillAmount)
        {
            if (fillAmount > 0.75f) return 3;
            if (fillAmount > 0.5f) return 2;
            if (fillAmount > 0.25f) return 1;
            return 0;
        }
    }
}
