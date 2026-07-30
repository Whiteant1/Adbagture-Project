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
        [SerializeField, Tooltip("보스는 대부분 스프라이트/스케일이 일반 몬스터보다 훨씬 커서 _healthBarOffset(기본 1)만으로는 체력바가 보스 자신의 스프라이트에 가려짐 - 보스 전용으로 더 큰 오프셋을 따로 지정")]
        private Vector3 _bossHealthBarOffset = new(0f, 3f, 0f);
        [SerializeField] private Vector3 _testSpawnPosition;

        public Enemy SpawnEnemy(Vector3 position)
        {
            return SpawnEnemy(_enemyPrefab, position);
        }

        public Enemy SpawnEnemy(Enemy prefab, Vector3 position)
        {
            Enemy enemy = Instantiate(prefab, position, Quaternion.identity);
            HealthBarUI healthBarPrefab = enemy.IsBoss && _bossHealthBarPrefab != null ? _bossHealthBarPrefab : _healthBarPrefab;
            Vector3 offset = enemy.IsBoss ? _bossHealthBarOffset : _healthBarOffset;
            HealthBarUI.Create(healthBarPrefab, _worldSpaceCanvas, enemy.transform, enemy, offset);
            return enemy;
        }

        [ContextMenu("Spawn Enemy")]
        private void SpawnEnemyFromInspector()
        {
            SpawnEnemy(_testSpawnPosition);
        }
    }
}
