using UnityEngine;
using UnityEngine.UI;
using VContainer;

namespace Game
{
    public class WinPopup : ABasePopup
    {
        [SerializeField] private GameObject[] stars;
        [SerializeField] private Button retryButton;
        [SerializeField] private Button stageButton;
        [SerializeField] private Button nextButton;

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
            nextButton.onClick.AddListener(OnNextClicked);
        }

        private void OnDestroy()
        {
            retryButton.onClick.RemoveListener(OnRetryClicked);
            stageButton.onClick.RemoveListener(OnStageClicked);
            nextButton.onClick.RemoveListener(OnNextClicked);
        }

        public void Setup(int stage, int starCount)
        {
            _currentStage = stage;
            for (int i = 0; i < stars.Length; i++)
                stars[i].SetActive(i < starCount);
        }

        private void OnRetryClicked()
        {
            _gameEvent.Trigger(new RetryLevelEvent { Stage = _currentStage });
        }

        private void OnStageClicked()
        {
            _gameEvent.Trigger(new GoToStageScreenEvent());
        }

        private void OnNextClicked()
        {
            _gameEvent.Trigger(new NextLevelEvent());
        }
    }
}
