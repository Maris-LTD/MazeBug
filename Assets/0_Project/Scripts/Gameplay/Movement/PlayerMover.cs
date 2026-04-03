using System.Collections.Generic;
using UnityEngine;
using VContainer;

namespace Game
{
    public class PlayerMover : MonoBehaviour
    {
        [SerializeField] private float lerpSpeed = 12f;

        private ManualMovementStrategy _manual;
        private AutoMovementStrategy _auto;
        private IMovementStrategy _current;
        private IGameEvent _gameEvent;
        private GameplayState _gameState;
        private MazeData _mazeData;

        public Vector2Int LogicalPosition { get; private set; }

        [Inject]
        public void Construct(ManualMovementStrategy manual
            , AutoMovementStrategy auto
            , GameplayState gameState
            , IGameEvent gameEvent)
        {
            _manual = manual;
            _auto = auto;
            _gameState = gameState;
            _gameEvent = gameEvent;
            _auto.OnPathCompleted = SwitchToManual;
        }

        public void Initialize(MazeData data, Vector2Int startPos)
        {
            _mazeData = data;
            LogicalPosition = startPos;
            transform.position = new Vector3(startPos.x, startPos.y);
            SwitchToManual();
        }

        public System.Action OnSwitchedToManual;

        private void SwitchToManual()
        {
            _current = _manual;
            OnSwitchedToManual?.Invoke();
        }

        public void SwitchToAuto(List<Vector2Int> path)
        {
            _auto.SetPath(path);
            _current = _auto;
        }

        private void Update()
        {
            if (_mazeData == null || _current == null) return;
            if (_gameState.StateType != GameStateType.Playing) return;
            if (_current == _auto && _manual.HasInput)
                SwitchToManual();

            var next = _current.TryGetNextPosition(LogicalPosition, _mazeData);
            if (next.HasValue)
                LogicalPosition = next.Value;

            var direction = new Vector3(LogicalPosition.x, LogicalPosition.y) - transform.position;
            direction.z = 0;
            if (direction.sqrMagnitude > 0.001f)
                transform.rotation = Quaternion.Lerp(
                    transform.rotation,
                    Quaternion.LookRotation(Vector3.forward, direction),
                    Time.deltaTime * lerpSpeed
                );

            transform.position = Vector3.Lerp(
                transform.position,
                new Vector3(LogicalPosition.x, LogicalPosition.y),
                Time.deltaTime * lerpSpeed
            );

            if (Vector3.Distance(transform.position, new Vector3(_mazeData.GoalPosition.x, _mazeData.GoalPosition.y)) <
                0.1f)
            {
                _gameEvent.Trigger(new PlayerReachedGoalEvent());
            }
        }
    }
}