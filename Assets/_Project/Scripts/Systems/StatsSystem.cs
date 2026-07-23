using System;
using UnityEngine;

namespace DungeonCrawler
{
    [Serializable]
    public class StatsSystem
    {
        [SerializeField] private float _maxHealth = 100f;
        [SerializeField] private float _strength = 10f;
        [SerializeField] private float _defense = 5f;
        [SerializeField] private float _moveSpeed = 5f;

        private float _currentHealth;

        public float MaxHealth => _maxHealth;
        public float CurrentHealth => _currentHealth;
        public float Strength => _strength;
        public float Defense => _defense;
        public float MoveSpeed => _moveSpeed;
        public bool IsAlive => _currentHealth > 0f;

        public event Action<float, float> OnHealthChanged;
        public event Action OnDied;

        public void Initialize()
        {
            _currentHealth = _maxHealth;
        }

        public void TakeDamage(float amount)
        {
            if (!IsAlive) return;

            _currentHealth = Mathf.Max(0f, _currentHealth - amount);
            OnHealthChanged?.Invoke(_currentHealth, _maxHealth);

            if (!IsAlive)
                OnDied?.Invoke();
        }

        public void Heal(float amount)
        {
            if (!IsAlive) return;

            _currentHealth = Mathf.Min(_maxHealth, _currentHealth + amount);
            OnHealthChanged?.Invoke(_currentHealth, _maxHealth);
        }
    }
}
