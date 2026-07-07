using UnityEngine;
using Adbagture.Common;
using Adbagture.UI;

namespace Adbagture.Enemy
{
    public class EnemyManager : Singleton<EnemyManager>
    {
        [SerializeField] private Enemy _enemyPrefab;
        [SerializeField] private HealthBarUI _healthBarPrefab;
        [SerializeField] private Transform _worldSpaceCanvas;
        [SerializeField] private Vector3 _healthBarOffset = new(0f, 1f, 0f);
        [SerializeField] private Vector3 _testSpawnPosition;

        public Enemy SpawnEnemy(Vector3 position)
        {
            return SpawnEnemy(_enemyPrefab, position);
        }

        public Enemy SpawnEnemy(Enemy prefab, Vector3 position)
        {
            Enemy enemy = Instantiate(prefab, position, Quaternion.identity);
            HealthBarUI.Create(_healthBarPrefab, _worldSpaceCanvas, enemy.transform, enemy, _healthBarOffset);
            return enemy;
        }

        [ContextMenu("Spawn Enemy")]
        private void SpawnEnemyFromInspector()
        {
            SpawnEnemy(_testSpawnPosition);
        }
    }
}
