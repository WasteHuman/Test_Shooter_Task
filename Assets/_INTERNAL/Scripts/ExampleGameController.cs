using Enemy;
using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.Camera;
using Scripts.Player;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Scripts
{
    public class ExampleGameController : MonoBehaviour
    {
        [Header("Player settings")]
        [SerializeField] private int _itemIndex;
        [SerializeField] private CameraController _cameraController;
        [SerializeField] private CharacterView _characterView;

        [Space(5), Header("Enemy settings")]
        [SerializeField] private EnemyView _enemyViewPrefab;
        [SerializeField] private Transform _enemySpawnPoint;
        [SerializeField] private int _enemyCount;
        [SerializeField] private List<string> _namesForEnemy = new();
        [SerializeField] private float _maxEnemyHealth;
        [SerializeField] private bool _allowEnemySpawn = false;

        private readonly Dictionary<string, EnemyView> _enemies = new();

        private void OnDestroy()
        {
            foreach(var enemy in _enemies.Values)
            {
                enemy.EnemyDeathEvent -= HandleEnemyDeathEvent;
            }
        }

        private void Awake()
        {
            Application.targetFrameRate = 60;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
        }

        private void Start()
        {
            if (_characterView == null) return;

            var model = new CharacterModel(_characterView.gameObject, _itemIndex);
            var viewModel = new CharacterViewModel(model);

            _characterView.BindViewModel(viewModel);

            if(_allowEnemySpawn)
            {
                for (int i = 0; i < _enemyCount; i++)
                {
                    var enemyView = ObjectPool.Instantiate(_enemyViewPrefab, _enemySpawnPoint);

                    var enemyDamage = new EnemyDamage(25f, 0.5f, 2f, _characterView.transform, enemyView.transform);
                    var enemyModel = new EnemyModel(_namesForEnemy[i], _maxEnemyHealth, _characterView.transform, enemyDamage);
                    _enemies[_namesForEnemy[i]] = enemyView;

                    enemyView.BindModel(enemyModel);
                    enemyView.EnemyDeathEvent += HandleEnemyDeathEvent;
                }
            }
        }

        public void HandleEnemyDeathEvent(string name)
        {
            foreach(var enemy in _enemies.ToList())
            {
                if(enemy.Key == name)
                {
                    _enemies.Remove(enemy.Key);
                    Debug.Log($"Enemy died {enemy.Key}/Enemy count {_enemies.Count}");
                }
            }

            if (_enemies.Count == 0)
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        public void HandlePlayerDeathEvent() => SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}