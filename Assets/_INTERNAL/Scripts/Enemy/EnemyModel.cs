using System;
using UnityEngine;

namespace Enemy
{
    public class EnemyModel
    {
        private readonly string _name;
        private readonly HealthSystem _healthSystem;
        private readonly EnemyAI _enemyAI;
        private readonly EnemyDamage _enemyDamage;

        public event Action<string> EnemyDied;

        public string Name => _name;
        public EnemyAI EnemyAI => _enemyAI;
        public EnemyDamage EnemyDamage => _enemyDamage;

        public EnemyModel(string name, float maxHealth, Transform player, EnemyDamage enemyDamage)
        {
            _name = name;

            _enemyDamage = enemyDamage;
            _enemyAI = new(player);

            _healthSystem = new(maxHealth);
            _healthSystem.HealthChaged += HandleChangedHealth;
            _healthSystem.EnemyDied += HandleEnemyDied;
        }

        public void Damage(float amount) => _healthSystem.Damage(amount);

        private void HandleChangedHealth(float health, float damageAmount)
        {
            Debug.Log($"{_name} took damage {damageAmount}. HP: {health}");
        }

        private void HandleEnemyDied()
        {
            Debug.Log($"{_name} died");
            EnemyDied?.Invoke(_name);
        }
    }
}