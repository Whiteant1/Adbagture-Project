using UnityEngine;
using Adbagture.Common;
using Adbagture.UI;

namespace Adbagture.Enemy
{
    public class EnemyManager : Singleton<EnemyManager>
    {
        [SerializeField] private Enemy _enemyPrefab;
        [SerializeField] private HealthBarUI _healthBarPrefab;
        [SerializeField, Tooltip("Enemy.IsBoss가 체크된 몬스터를 스폰할 때 대신 사용하는 체력바 프리팹(스프라이트만 다르고 구조/크기는 _healthBarPrefab과 동일). 비워두면 보스도 일반 체력바로 대체됨")]
        private HealthBarUI _bossHealthBarPrefab;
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
            HealthBarUI healthBarPrefab = enemy.IsBoss && _bossHealthBarPrefab != null ? _bossHealthBarPrefab : _healthBarPrefab;
            HealthBarUI.Create(healthBarPrefab, _worldSpaceCanvas, enemy.transform, enemy, _healthBarOffset);
            return enemy;
        }

        [ContextMenu("Spawn Enemy")]
        private void SpawnEnemyFromInspector()
        {
            SpawnEnemy(_testSpawnPosition);
        }
    }
}
