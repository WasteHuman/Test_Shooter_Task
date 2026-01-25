using UnityEngine;
using UnityEngine.AI;

namespace Enemy
{
    public class EnemyAI
    {
        private readonly Transform _player;
        private NavMeshAgent _agent;

        public EnemyAI(Transform player) => _player = player;

        public void SetNavMeshAgent(NavMeshAgent agent) => _agent = agent;

        public void ChaseThePlayer()
        {
            if (_player != null && _agent != null)
                _agent.SetDestination(_player.position);
        }
    }
}