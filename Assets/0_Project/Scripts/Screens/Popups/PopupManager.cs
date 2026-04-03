using UnityEngine;
using VContainer;

namespace Game
{
    public class PopupManager : MonoBehaviour
    {
        private IGameEvent _gameEvent;
        private WinPopup _winPopup;
        private LosePopup _losePopup;
        private PausePopup _pausePopup;

        private int _currentStage;

        [Inject]
        private void Construct(IGameEvent gameEvent, WinPopup winPopup, LosePopup losePopup, PausePopup pausePopup)
        {
            _gameEvent = gameEvent;
            _winPopup = winPopup;
            _losePopup = losePopup;
            _pausePopup = pausePopup;
        }

        private void Start()
        {
            _gameEvent.Subscribe<LevelStartedEvent>(OnLevelStarted);
            _gameEvent.Subscribe<LevelWonEvent>(OnLevelWon);
            _gameEvent.Subscribe<LevelLostEvent>(OnLevelLost);
            _gameEvent.Subscribe<GamePausedEvent>(OnGamePaused);
            _gameEvent.Subscribe<GameResumedEvent>(OnGameResumed);
            _gameEvent.Subscribe<GoToStageScreenEvent>(OnGoToStageScreen);
        }

        private void OnDestroy()
        {
            _gameEvent.Unsubscribe<LevelStartedEvent>(OnLevelStarted);
            _gameEvent.Unsubscribe<LevelWonEvent>(OnLevelWon);
            _gameEvent.Unsubscribe<LevelLostEvent>(OnLevelLost);
            _gameEvent.Unsubscribe<GamePausedEvent>(OnGamePaused);
            _gameEvent.Unsubscribe<GameResumedEvent>(OnGameResumed);
            _gameEvent.Unsubscribe<GoToStageScreenEvent>(OnGoToStageScreen);
        }

        private void OnLevelStarted(LevelStartedEvent e)
        {
            _currentStage = e.Level;
            _pausePopup.Setup(_currentStage);
            HideAll();
        }

        private void OnLevelWon(LevelWonEvent e)
        {
            HideAll();
            _winPopup.Setup(e.Stage, e.Stars);
            _winPopup.Show();
        }

        private void OnLevelLost(LevelLostEvent e)
        {
            HideAll();
            _losePopup.Setup(e.Stage);
            _losePopup.Show();
        }

        private void OnGamePaused(GamePausedEvent e)
        {
            _pausePopup.Show();
        }

        private void OnGameResumed(GameResumedEvent e)
        {
            _pausePopup.Hide();
        }

        private void OnGoToStageScreen(GoToStageScreenEvent e)
        {
            HideAll();
        }

        private void HideAll()
        {
            _winPopup.Hide();
            _losePopup.Hide();
            _pausePopup.Hide();
        }
    }
}
