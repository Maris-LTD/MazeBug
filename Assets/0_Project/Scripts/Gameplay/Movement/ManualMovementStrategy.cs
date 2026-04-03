using UnityEngine;
using UnityEngine.InputSystem;

namespace Game
{
    public class ManualMovementStrategy : IMovementStrategy, System.IDisposable
    {
        private readonly InputAction _actions;
        private Vector2 _prevDir;
        private float _repeatTimer;

        private const float InitialDelay = 0.2f;
        private const float RepeatInterval = 0.1f;

        public bool HasInput { get; private set; }

        private Vector2 _virtualDir;

        public void SetVirtualDirection(Vector2 dir) { _virtualDir = dir; }

        public ManualMovementStrategy()
        {
            _actions = new InputAction(type: InputActionType.Value);
            _actions.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/w")
            .With("Down", "<Keyboard>/s")
            .With("Left", "<Keyboard>/a")
            .With("Right", "<Keyboard>/d")
            .With("Up", "<Keyboard>/upArrow")
            .With("Down", "<Keyboard>/downArrow")
            .With("Left", "<Keyboard>/leftArrow")
            .With("Right", "<Keyboard>/rightArrow");
            
            _actions.Enable();
            _actions.performed += OnMovePerformed;
        }

        private void OnMovePerformed(InputAction.CallbackContext context)
        {
            var raw = context.ReadValue<Vector2>();
            var dir = SnapToCardinal(raw);
            HasInput = dir != Vector2.zero || _virtualDir != Vector2.zero;
        }

        public void Dispose()
        {
            _actions.Dispose();
        }

        public Vector2Int? TryGetNextPosition(Vector2Int currentPos, MazeData data)
        {
            var raw = _actions.ReadValue<Vector2>();
            var kbDir = SnapToCardinal(raw);
            var dir = kbDir != Vector2.zero ? kbDir : SnapToCardinal(_virtualDir);
            HasInput = dir != Vector2.zero;

            if (!HasInput)
            {
                _prevDir = Vector2.zero;
                _repeatTimer = 0;
                return null;
            }

            bool isNewDir = dir != _prevDir;
            _prevDir = dir;

            if (isNewDir)
            {
                _repeatTimer = InitialDelay;
                return TryMove(currentPos, dir, data);
            }

            _repeatTimer -= Time.deltaTime;
            if (_repeatTimer <= 0)
            {
                _repeatTimer += RepeatInterval;
                return TryMove(currentPos, dir, data);
            }

            return null;
        }

        private Vector2Int? TryMove(Vector2Int pos, Vector2 dir, MazeData data)
        {
            var next = pos + new Vector2Int(Mathf.RoundToInt(dir.x), Mathf.RoundToInt(dir.y));
            if (!data.IsInBounds(next)) return null;
            if (data.HasWall(pos, next)) return null;
            return next;
        }

        private Vector2 SnapToCardinal(Vector2 v)
        {
            if (v.sqrMagnitude < 0.25f) return Vector2.zero;
            if (Mathf.Abs(v.x) >= Mathf.Abs(v.y))
                return new Vector2(Mathf.Sign(v.x), 0);
            return new Vector2(0, Mathf.Sign(v.y));
        }
    }
}
