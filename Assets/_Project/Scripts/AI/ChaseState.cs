using UnityEngine;

namespace DungeonCrawler
{
    public class ChaseState : IState
    {
        private readonly EnemyBase _enemy;
        private readonly float _loseRange;

        public ChaseState(EnemyBase enemy, float loseRange = 15f)
        {
            _enemy = enemy;
            _loseRange = loseRange;
        }

        public void Enter()
        {
            _enemy.Agent.isStopped = false;
        }

        public void Tick()
        {
            if (_enemy.PlayerTransform == null)
            {
                _enemy.GoToReturn();
                return;
            }

            float distance = Vector3.Distance(_enemy.transform.position, _enemy.PlayerTransform.position);

            if (distance > _loseRange)
            {
                _enemy.GoToReturn();
                return;
            }

            if (_enemy.IsPlayerInAttackRange())
            {
                _enemy.GoToAttack();
                return;
            }

            _enemy.Agent.SetDestination(_enemy.PlayerTransform.position);
        }

        public void Exit()
        {
            _enemy.Agent.isStopped = true;
        }
    }
}
