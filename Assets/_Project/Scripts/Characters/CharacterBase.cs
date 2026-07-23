using UnityEngine;

namespace DungeonCrawler
{
    [RequireComponent(typeof(CharacterController))]
    public abstract class CharacterBase : MonoBehaviour, IDamageable
    {
        [SerializeField] protected StatsSystem _stats = new();

        public bool IsAlive => _stats.IsAlive;
        public StatsSystem Stats => _stats;

        protected virtual void Awake()
        {
            _stats.Initialize();
        }

        public virtual void TakeDamage(float amount)
        {
            _stats.TakeDamage(amount);

            if (!IsAlive)
                Die();
        }

        public virtual void Die()
        {
        }
    }
}
