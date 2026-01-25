using System;
using UnityEngine;

namespace Enemy
{
    public class HealthSystem
    {
        private readonly float _maxHealth;
        private float _currentHealth;

        public event Action<float, float> HealthChaged;
        public event Action EnemyDied;

        public HealthSystem(float maxHealth)
        {
            _currentHealth = maxHealth;
            _maxHealth = maxHealth;
        }

        public void Damage(float amount)
        {
            if (amount < 0)
                return;

            _currentHealth -= amount;
            HealthChaged?.Invoke(_currentHealth, amount);

            if (_currentHealth <= 0)
                Die();

            Debug.Log($"Damaged {amount}. Health System");
        }

        private void Die()
        {
            EnemyDied?.Invoke();
        }
    }
}