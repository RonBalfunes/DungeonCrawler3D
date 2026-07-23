namespace DungeonCrawler
{
    public class ReturnState : IState
    {
        private readonly EnemyBase _enemy;

        public ReturnState(EnemyBase enemy)
        {
            _enemy = enemy;
        }

        public void Enter()
        {
            _enemy.Agent.isStopped = false;
            _enemy.Agent.SetDestination(_enemy.StartPosition);
        }

        public void Tick()
        {
            if (_enemy.CanDetectPlayer())
            {
                _enemy.GoToChase();
                return;
            }

            if (!_enemy.Agent.pathPending && _enemy.Agent.remainingDistance <= _enemy.Agent.stoppingDistance)
                _enemy.GoToPatrol();
        }

        public void Exit() { }
    }
}
