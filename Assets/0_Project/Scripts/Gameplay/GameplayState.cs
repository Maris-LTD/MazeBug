namespace Game{
    public enum GameStateType{
        None,
        Playing,
        Paused,
        GameOver,
        GameWon
    }
    
    public class GameplayState{
        public GameStateType StateType;
    }
}