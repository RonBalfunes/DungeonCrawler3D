using UnityEngine;
using UnityEngine.AI;

namespace DungeonCrawler
{
    [RequireComponent(typeof(NavMeshAgent))]
    public abstract class EnemyBase : CharacterBase
    {
        [SerializeField] protected float _detectionRange = 10f;
        [SerializeField] protected float _fieldOfViewAngle = 90f;
        [SerializeField] protected float _attackRange = 2f;
        [SerializeField] protected float _attackDamage = 10f;
        [SerializeField] protected float _attackCooldown = 1.5f;

        protected NavMeshAgent _agent;
        protected StateMachine _stateMachine;
        protected Transform _playerTransform;
        protected Vector3 _startPosition;

        protected IState _patrolState;
        protected IState _chaseState;
        protected IState _attackState;
        protected IState _returnState;

        public NavMeshAgent Agent => _agent;
        public Transform PlayerTransform => _playerTransform;
        public Vector3 StartPosition => _startPosition;
        public float AttackRange => _attackRange;
        public float AttackDamage => _attackDamage;
        public float AttackCooldown => _attackCooldown;

        protected override void Awake()
        {
            base.Awake();
            _agent = GetComponent<NavMeshAgent>();
            _stateMachine = new StateMachine();
        }

        protected virtual void Start()
        {
            _startPosition = transform.position;
            _playerTransform = GameObject.FindWithTag("Player")?.transform;
            _agent.speed = _stats.MoveSpeed;
            InitializeStates();
        }

        protected abstract void InitializeStates();

        protected virtual void Update()
        {
            if (!IsAlive) return;
            _stateMachine.Update();
        }

        public void GoToPatrol() => _stateMachine.ChangeState(_patrolState);
        public void GoToChase() => _stateMachine.ChangeState(_chaseState);
        public void GoToAttack() => _stateMachine.ChangeState(_attackState);
        public void GoToReturn() => _stateMachine.ChangeState(_returnState);

        public bool CanDetectPlayer()
        {
            if (_playerTransform == null) return false;

            float distance = Vector3.Distance(transform.position, _playerTransform.position);
            if (distance > _detectionRange) return false;

            Vector3 directionToPlayer = (_playerTransform.position - transform.position).normalized;
            float angle = Vector3.Angle(transform.forward, directionToPlayer);
            return angle <= _fieldOfViewAngle * 0.5f;
        }

        public bool IsPlayerInAttackRange()
        {
            if (_playerTransform == null) return false;
            return Vector3.Distance(transform.position, _playerTransform.position) <= _attackRange;
        }

        public override void Die()
        {
            _agent.enabled = false;
            EventBus.Publish(new EnemyDiedEvent { Enemy = this });
            Destroy(gameObject, 2f);
        }
    }
}
