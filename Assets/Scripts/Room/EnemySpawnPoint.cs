using UnityEngine;

namespace Adbagture.Room
{
    public class EnemySpawnPoint : MonoBehaviour
    {
        [SerializeField] private Adbagture.Enemy.Enemy _enemyPrefab;
        [SerializeField, Tooltip("방 활성화 시점 기준 스폰까지 대기 시간(초)")]
        private float _spawnDelay = 0f;

        public Adbagture.Enemy.Enemy EnemyPrefab => _enemyPrefab;
        public float SpawnDelay => _spawnDelay;
    }
}
