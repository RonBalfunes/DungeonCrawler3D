using UnityEngine;

namespace DungeonCrawler
{
    public class PatrolState : IState
    {
        private readonly EnemyBase _enemy;
        private readonly Transform[] _waypoints;
        private int _currentIndex;

        public PatrolState(EnemyBase enemy, Transform[] waypoints)
        {
            _enemy = enemy;
            _waypoints = waypoints;
        }

        public void Enter()
        {
            _enemy.Agent.isStopped = false;
            MoveToNextWaypoint();
        }

        public void Tick()
        {
            if (_enemy.CanDetectPlayer())
            {
                _enemy.GoToChase();
                return;
            }

            if (_waypoints.Length == 0) return;

            if (!_enemy.Agent.pathPending && _enemy.Agent.remainingDistance <= _enemy.Agent.stoppingDistance)
            {
                _currentIndex = (_currentIndex + 1) % _waypoints.Length;
                MoveToNextWaypoint();
            }
        }

        public void Exit()
        {
            _enemy.Agent.isStopped = true;
        }

        private void MoveToNextWaypoint()
        {
            if (_waypoints.Length == 0) return;
            _enemy.Agent.SetDestination(_waypoints[_currentIndex].position);
        }
    }
}
