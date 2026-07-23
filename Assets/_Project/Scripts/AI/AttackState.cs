using UnityEngine;

namespace DungeonCrawler
{
    public class AttackState : IState
    {
        private readonly EnemyBase _enemy;
        private float _attackTimer;

        public AttackState(EnemyBase enemy)
        {
            _enemy = enemy;
        }

        public void Enter()
        {
            _enemy.Agent.isStopped = true;
            _attackTimer = 0f;
        }

        public void Tick()
        {
            if (!_enemy.IsPlayerInAttackRange())
            {
                _enemy.GoToChase();
                return;
            }

            _enemy.transform.LookAt(_enemy.PlayerTransform);

            _attackTimer += Time.deltaTime;
            if (_attackTimer >= _enemy.AttackCooldown)
            {
                _attackTimer = 0f;
                PerformAttack();
            }
        }

        public void Exit()
        {
            _enemy.Agent.isStopped = false;
        }

        private void PerformAttack()
        {
            if (_enemy.PlayerTransform.TryGetComponent(out IDamageable damageable))
                damageable.TakeDamage(_enemy.AttackDamage);
        }
    }
}
