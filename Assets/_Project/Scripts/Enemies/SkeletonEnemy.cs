using UnityEngine;

namespace DungeonCrawler
{
    public class SkeletonEnemy : EnemyBase
    {
        [SerializeField] private Transform[] _waypoints;

        protected override void InitializeStates()
        {
            _patrolState = new PatrolState(this, _waypoints);
            _chaseState = new ChaseState(this);
            _attackState = new AttackState(this);
            _returnState = new ReturnState(this);

            _stateMachine.ChangeState(_patrolState);
        }
    }
}
