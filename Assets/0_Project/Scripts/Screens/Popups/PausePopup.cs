using UnityEngine;
using UnityEngine.UI;
using VContainer;

namespace Game
{
    public class PausePopup : ABasePopup
    {
        [SerializeField] private Button retryButton;
        [SerializeField] private Button stageButton;
        [SerializeField] private Button resumeButton;

        private IGameEvent _gameEvent;
        private int _currentStage;

        [Inject]
        private void Construct(IGameEvent gameEvent)
        {
            _gameEvent = gameEvent;
        }

        private void Start()
        {
            retryButton.onClick.AddListener(OnRetryClicked);
            stageButton.onClick.AddListener(OnStageClicked);
            resumeButton.onClick.AddListener(OnResumeClicked);
        }

        private void OnDestroy()
        {
            retryButton.onClick.RemoveListener(OnRetryClicked);
            stageButton.onClick.RemoveListener(OnStageClicked);
            resumeButton.onClick.RemoveListener(OnResumeClicked);
        }

        public void Setup(int stage)
        {
            _currentStage = stage;
        }

        private void OnRetryClicked()
        {
            _gameEvent.Trigger(new RetryLevelEvent { Stage = _currentStage });
        }

        private void OnStageClicked()
        {
            _gameEvent.Trigger(new GoToStageScreenEvent());
        }

        private void OnResumeClicked()
        {
            _gameEvent.Trigger(new GameResumedEvent());
        }
    }
}
