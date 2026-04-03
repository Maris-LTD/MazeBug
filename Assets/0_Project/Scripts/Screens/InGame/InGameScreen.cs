using VContainer;

namespace Game
{
    using TMPro;
    using UnityEngine;
    using UnityEngine.EventSystems;
    using UnityEngine.UI;

    public class InGameScreen : MonoBehaviour
    {
        [SerializeField] private TMP_Text stageText;
        [SerializeField] private Button pauseButton;
        [SerializeField] private float countdownDuration;
        [SerializeField] private Button hintButton;
        [SerializeField] private Button leftButton;
        [SerializeField] private Button rightButton;
        [SerializeField] private Button upButton;
        [SerializeField] private Button downButton;

        private ICountdown _countdown;
        private IGameEvent _gameEvent;
        private ManualMovementStrategy _manualMovement;
        private bool _isPaused;
        private int _currentLevel;

        [Inject]
        private void Construct(ICountdown countdown, IGameEvent gameEvent, ManualMovementStrategy manualMovement)
        {
            _countdown = countdown;
            _gameEvent = gameEvent;
            _manualMovement = manualMovement;
        }

        private void Start()
        {
            pauseButton.onClick.AddListener(OnPauseButtonClicked);
            hintButton.onClick.AddListener(OnHintButtonClicked);
            AddDirectionButton(leftButton, Vector2.left);
            AddDirectionButton(rightButton, Vector2.right);
            AddDirectionButton(upButton, Vector2.up);
            AddDirectionButton(downButton, Vector2.down);
            _gameEvent.Subscribe<LevelStartedEvent>(OnLevelStarted);
            _gameEvent.Subscribe<LevelWonEvent>(OnLevelWon);
            _gameEvent.Subscribe<GamePausedEvent>(OnGamePaused);
            _gameEvent.Subscribe<GameResumedEvent>(OnGameResumed);
            _gameEvent.Subscribe<GoToStageScreenEvent>(OnGoToStageScreen);
        }

        private void OnDestroy()
        {
            pauseButton.onClick.RemoveListener(OnPauseButtonClicked);
            hintButton.onClick.RemoveListener(OnHintButtonClicked);
            _gameEvent.Unsubscribe<LevelStartedEvent>(OnLevelStarted);
            _gameEvent.Unsubscribe<LevelWonEvent>(OnLevelWon);
            _gameEvent.Unsubscribe<GamePausedEvent>(OnGamePaused);
            _gameEvent.Unsubscribe<GameResumedEvent>(OnGameResumed);
            _gameEvent.Unsubscribe<GoToStageScreenEvent>(OnGoToStageScreen);
        }

        private void OnLevelStarted(LevelStartedEvent e)
        {
            _isPaused = false;
            _currentLevel = e.Level;
            stageText.text = $"Stage {e.Level}";
            _countdown.StartCountdown(countdownDuration, OnCountdownFinished);
        }

        private void OnLevelWon(LevelWonEvent e) { _countdown.StopCountdown(); }

        private void OnGamePaused(GamePausedEvent e) { _countdown.PauseCountdown(); }

        private void OnHintButtonClicked() { _gameEvent.Trigger(new UseHintEvent { }); }


        private void OnGameResumed(GameResumedEvent e)
        {
            _isPaused = false;
            _countdown.ResumeCountdown();
        }

        private void OnGoToStageScreen(GoToStageScreenEvent e)
        {
            _isPaused = false;
            _countdown.StopCountdown();
        }

        private void OnPauseButtonClicked()
        {
            if (_isPaused)
            {
                _isPaused = false;
                _gameEvent.Trigger(new GameResumedEvent());
            }
            else
            {
                _isPaused = true;
                _gameEvent.Trigger(new GamePausedEvent());
            }
        }

        private void OnCountdownFinished() { _gameEvent.Trigger(new LevelLostEvent { Stage = _currentLevel }); }

        private void AddDirectionButton(Button btn, Vector2 dir)
        {
            var trigger = btn.gameObject.AddComponent<EventTrigger>();

            var down = new EventTrigger.Entry { eventID = EventTriggerType.PointerDown };
            down.callback.AddListener(_ => _manualMovement.SetVirtualDirection(dir));
            trigger.triggers.Add(down);

            var up = new EventTrigger.Entry { eventID = EventTriggerType.PointerUp };
            up.callback.AddListener(_ => _manualMovement.SetVirtualDirection(Vector2.zero));
            trigger.triggers.Add(up);

            var exit = new EventTrigger.Entry { eventID = EventTriggerType.PointerExit };
            exit.callback.AddListener(_ => _manualMovement.SetVirtualDirection(Vector2.zero));
            trigger.triggers.Add(exit);
        }
    }
}