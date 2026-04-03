namespace Game{
    public interface IStageProgressService
    {
        int GetLastUnlockedStage();
        int GetStarCount(int stage);
        void SetStarCount(int stage, int stars);
        bool IsUnlocked(int stage);
        void ResetProgress();
    }
}