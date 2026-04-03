using UnityEngine;
using VContainer;

namespace Game
{
    public class GameplayController : MonoBehaviour
    {
        [SerializeField] private int startWidth = 5;
        [SerializeField] private int startHeight = 5;
        [SerializeField] private float holeProbability = 0.8f;
        [SerializeField] private Transform levelRoot;
        [SerializeField] private Transform goalTransform;
        [SerializeField] private GameObject hintMarkerPrefab;
        [SerializeField] private Transform hintRoot;

        private IMazeGenerator _mazeGenerator;
        private IPathfinder _pathfinder;
        private PlayerMover _playerMover;
        private IGameEvent _gameEvent;
        private GameplayState _gameplayState;
        private ICountdown _countdown;
        private ICalculateLevelResult _calculateLevelResult;
        private IStageProgressService _progressService;
        private IPoolManager _pool;

        private MazeData _currentMaze;
        private int _levelIndex;
        private int _width;
        private int _height;

        [Inject]
        public void Construct(IMazeGenerator mazeGenerator
            , IPathfinder pathfinder
            , PlayerMover playerMover
            , IGameEvent gameEvent
            , GameplayState gameplayState
            , ICountdown countdown
            , ICalculateLevelResult calculateLevelResult
            , IStageProgressService progressService
            , IPoolManager pool)
        {
            _mazeGenerator = mazeGenerator;
            _pathfinder = pathfinder;
            _playerMover = playerMover;
            _gameEvent = gameEvent;
            _gameplayState = gameplayState;
            _countdown = countdown;
            _calculateLevelResult = calculateLevelResult;
            _progressService = progressService;
            _pool = pool;
            _playerMover.OnSwitchedToManual = ClearHintMarkers;
            _gameEvent.Subscribe<StageClickedEvent>(OnStageClicked);
            _gameEvent.Subscribe<LevelLostEvent>(OnLevelLost);
            _gameEvent.Subscribe<GamePausedEvent>(OnGamePaused);
            _gameEvent.Subscribe<GameResumedEvent>(OnGameResumed);
            _gameEvent.Subscribe<RetryLevelEvent>(OnRetryLevel);
            _gameEvent.Subscribe<NextLevelEvent>(OnNextLevel);
            _gameEvent.Subscribe<GoToStageScreenEvent>(OnGoToStageScreen);
            _gameEvent.Subscribe<UseHintEvent>(ActivateHint);
            _gameEvent.Subscribe<PlayerReachedGoalEvent>(OnPlayerReachedGoal);
        }

        private void OnDestroy()
        {
            _gameEvent.Unsubscribe<StageClickedEvent>(OnStageClicked);
            _gameEvent.Unsubscribe<LevelLostEvent>(OnLevelLost);
            _gameEvent.Unsubscribe<GamePausedEvent>(OnGamePaused);
            _gameEvent.Unsubscribe<GameResumedEvent>(OnGameResumed);
            _gameEvent.Unsubscribe<RetryLevelEvent>(OnRetryLevel);
            _gameEvent.Unsubscribe<NextLevelEvent>(OnNextLevel);
            _gameEvent.Unsubscribe<GoToStageScreenEvent>(OnGoToStageScreen);
            _gameEvent.Unsubscribe<UseHintEvent>(ActivateHint);
            _gameEvent.Unsubscribe<PlayerReachedGoalEvent>(OnPlayerReachedGoal);
        }

        private void Start()
        {
            _width = startWidth;
            _height = startHeight;
            _levelIndex = 0;
        }

        private void OnStageClicked(StageClickedEvent e)
        {
            _levelIndex = e.Stage;
            StartLevel();
        }

        private void OnLevelLost(LevelLostEvent e) { _gameplayState.StateType = GameStateType.GameOver; }

        private void OnGamePaused(GamePausedEvent e) { _gameplayState.StateType = GameStateType.Paused; }

        private void OnGameResumed(GameResumedEvent e) { _gameplayState.StateType = GameStateType.Playing; }

        private void OnRetryLevel(RetryLevelEvent e)
        {
            _levelIndex = e.Stage;
            StartLevel();
        }

        private void OnNextLevel(NextLevelEvent e) { NextLevel(); }

        private void OnGoToStageScreen(GoToStageScreenEvent e)
        {
            _gameplayState.StateType = GameStateType.None;
            _currentMaze = null;
        }

        private void OnPlayerReachedGoal(PlayerReachedGoalEvent e)
        {
            var stars = _calculateLevelResult.Calculate(_countdown.GetFillAmount());
            _progressService.SetStarCount(_levelIndex, stars);
            _gameplayState.StateType = GameStateType.GameWon;
            _gameEvent.Trigger(new LevelWonEvent { Stage = _levelIndex, Stars = stars });
        }

        private void ActivateHint(UseHintEvent e)
        {
            if (_currentMaze == null) return;
            var path = _pathfinder.FindPath(_playerMover.LogicalPosition, _currentMaze.GoalPosition, _currentMaze);
            if (path.Count == 0) return;
            ClearHintMarkers();
            foreach (var pos in path)
                _pool.Get(hintMarkerPrefab, new Vector3(pos.x, pos.y), Quaternion.identity, hintRoot);
            _playerMover.SwitchToAuto(path);
        }

        private void ClearHintMarkers()
        {
            _pool.ReturnAll(hintMarkerPrefab);
        }

        private void StartLevel()
        {
            ClearHintMarkers();
            _currentMaze = _mazeGenerator.Generate(_levelIndex, _width, _height, holeProbability, levelRoot);
            _playerMover.Initialize(_currentMaze, Vector2Int.zero);
            goalTransform.position = new Vector3(_currentMaze.GoalPosition.x, _currentMaze.GoalPosition.y);
            _gameplayState.StateType = GameStateType.Playing;
            _gameEvent.Trigger(new LevelStartedEvent { Level = _levelIndex });
        }

        private void NextLevel()
        {
            _levelIndex++;
            StartLevel();
        }
    }
}