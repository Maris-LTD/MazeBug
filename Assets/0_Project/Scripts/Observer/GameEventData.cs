namespace Game
{
    public struct StageClickedEvent
    {
        public int Stage;
    }

    public struct LevelStartedEvent
    {
        public int Level;
    }

    public struct LevelWonEvent
    {
        public int Stage;
        public int Stars;
    }

    public struct LevelLostEvent
    {
        public int Stage;
    }

    public struct GamePausedEvent
    {
    }

    public struct GameResumedEvent
    {
    }

    public struct RetryLevelEvent
    {
        public int Stage;
    }

    public struct NextLevelEvent
    {
    }

    public struct GoToStageScreenEvent
    {
    }

    public struct UseHintEvent
    {
    }

    public struct PlayerReachedGoalEvent
    {
    }
}