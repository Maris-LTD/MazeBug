using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game
{
    public class AutoMovementStrategy : IMovementStrategy
    {
        private List<Vector2Int> _path;
        private int _pathIndex;
        private float _moveTimer;
        private bool _completedFired;

        private const float MoveInterval = 0.25f;

        public bool IsFinished => _path == null || _pathIndex >= _path.Count;
        public Action OnPathCompleted;

        public void SetPath(List<Vector2Int> path)
        {
            _path = path;
            _pathIndex = 0;
            _moveTimer = 0f;
            _completedFired = false;
        }

        public Vector2Int? TryGetNextPosition(Vector2Int currentPos, MazeData data)
        {
            if (IsFinished)
            {
                FireCompleted();
                return null;
            }

            _moveTimer -= Time.deltaTime;
            if (_moveTimer > 0) return null;

            _moveTimer = MoveInterval;
            var next = _path[_pathIndex++];

            if (IsFinished) FireCompleted();

            return next;
        }

        private void FireCompleted()
        {
            if (_completedFired) return;
            _completedFired = true;
            OnPathCompleted?.Invoke();
        }
    }
}
