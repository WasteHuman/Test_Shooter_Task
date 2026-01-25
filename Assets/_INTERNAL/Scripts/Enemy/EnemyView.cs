using Opsive.UltimateCharacterController.Traits;
using System;
using UnityEngine;
using UnityEngine.AI;

namespace Enemy
{
    [RequireComponent(typeof(NavMeshAgent))]
    [RequireComponent(typeof(AttributeManager))]
    public class EnemyView : MonoBehaviour
    {
        private EnemyModel _model;
        private Health _health;

        public string Name => _model.Name;

        public event Action<string> EnemyDeathEvent;

        private void OnDestroy() => _health.OnDeathEvent.RemoveListener(HandleEnemyDeathEvent);

        private void Start()
        {
            _health = GetComponent<Health>();
            _health.OnDeathEvent.AddListener(HandleEnemyDeathEvent);
        }

        private void Update()
        {
            _model?.EnemyAI.ChaseThePlayer();
            _model?.EnemyDamage.TryTakeDamage();
        }

        private void HandleEnemyDeathEvent(Vector3 position, Vector3 normal, GameObject source) => EnemyDeathEvent?.Invoke(Name);

        public void BindModel(EnemyModel model)
        {
            _model = model;
            _model.EnemyAI.SetNavMeshAgent(GetComponent<NavMeshAgent>());
        }

        public void Damage(float amount) => _model.Damage(amount);
    }
}