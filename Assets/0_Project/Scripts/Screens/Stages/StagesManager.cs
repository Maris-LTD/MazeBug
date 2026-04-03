using UIS;
using UnityEngine;
using UnityEngine.UI;
using VContainer;

namespace Game
{
    public class StagesManager : MonoBehaviour
    {
        [SerializeField] private Scroller stagesScroller;
        [SerializeField] private int stageRowHeight;
        [SerializeField] private int totalStages = 999;
        [SerializeField] private int stagesPerRow = 4;
        [SerializeField] private Button resetButton;

        private IStageProgressService _progressService;
        private IGameEvent _gameEvent;
        private int _totalRows;

        [Inject]
        public void Construct(IStageProgressService progressService, IGameEvent gameEvent)
        {
            _progressService = progressService;
            _gameEvent = gameEvent;
        }

        void Start()
        {
            _totalRows = Mathf.CeilToInt((float)totalStages / stagesPerRow);

            stagesScroller.OnFill += OnFillItem;
            stagesScroller.OnHeight += OnHeightItem;
            stagesScroller.InitData(_totalRows, false);
            stagesScroller.ScrollTo(_totalRows - _progressService.GetLastUnlockedStage() / stagesPerRow + 1);

            resetButton.onClick.AddListener(OnResetButtonClick);
            _gameEvent.Subscribe<StageClickedEvent>(OnStageClicked);
            _gameEvent.Subscribe<GoToStageScreenEvent>(OnGoToStageScreen);
        }

        private void OnDestroy()
        {
            _gameEvent.Unsubscribe<StageClickedEvent>(OnStageClicked);
            _gameEvent.Unsubscribe<GoToStageScreenEvent>(OnGoToStageScreen);
        }

        private void OnStageClicked(StageClickedEvent e)
        {
            gameObject.SetActive(false);
        }

        private void OnGoToStageScreen(GoToStageScreenEvent e)
        {
            gameObject.SetActive(true);
            RefreshScroller();
        }
        
        private void RefreshScroller(){
            stagesScroller.RefreshViews(_totalRows);
            stagesScroller.InitData(_totalRows);
            stagesScroller.ScrollTo(_totalRows - _progressService.GetLastUnlockedStage() / stagesPerRow + 1);
        }

        void OnFillItem(int index, GameObject item)
        {
            var rowIndex = _totalRows - 1 - index;
            var stageRow = item.GetComponent<StageRow>();
            stageRow.Construct(_gameEvent);
            stageRow.SetUp(rowIndex, totalStages, _progressService, rowIndex % 2 == 0);
        }

        int OnHeightItem(int index) => stageRowHeight;
    
        private void OnResetButtonClick(){
            _progressService.ResetProgress();
            stagesScroller.ScrollTo(_totalRows - 1);
        }
    }
}
