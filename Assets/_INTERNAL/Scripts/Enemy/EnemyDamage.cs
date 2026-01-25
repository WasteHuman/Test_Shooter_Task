using Opsive.UltimateCharacterController.Traits;
using UnityEngine;

namespace Enemy
{
    public class EnemyDamage
    {
        private readonly float _damage;
        private readonly float _attackInterval;
        private readonly float _attackRadius;
        private float _lastAttackTime;

        private readonly Transform _player;
        private readonly Transform _enemy;

        public EnemyDamage(float damage, float attackInterval, float attackRadius, Transform player, Transform enemy)
        {
            _damage = damage;
            _attackInterval = attackInterval;
            _attackRadius = attackRadius;

            _player = player;
            _enemy = enemy;
        }

        public void TryTakeDamage()
        {
            if (_player == null)
                return;

            float distance = Vector3.Distance(_enemy.position, _player.position);

            if(distance <= _attackRadius && Time.time >= _lastAttackTime + _attackInterval)
            {
                var playerHealth = _player.GetComponent<CharacterHealth>();
                playerHealth.Damage(_damage);
                _lastAttackTime = Time.time;
                Debug.Log($"Player damaged on {_damage}/Current health {playerHealth.Value}. Enemy Damage");
            }
        }
    }
}