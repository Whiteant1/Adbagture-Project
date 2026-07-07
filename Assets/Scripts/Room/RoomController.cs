using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Adbagture.Player;

namespace Adbagture.Room
{
    [RequireComponent(typeof(Collider2D))]
    public class RoomController : MonoBehaviour
    {
        [SerializeField] private Door[] _doors;
        [SerializeField] private EnemySpawnPoint[] _enemySpawnPoints;

        private readonly List<Adbagture.Enemy.Enemy> _aliveEnemies = new List<Adbagture.Enemy.Enemy>();
        private bool _isActive;
        private bool _isCleared;
        // 스폰 대기 중 + 생존 중인 적의 합. 스폰 지연 도중 먼저 스폰된 적이 전멸해도
        // 아직 스폰되지 않은 적이 있으면 방을 클리어 처리하지 않기 위해 별도로 셈
        private int _pendingCount;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (_isActive || _isCleared)
            {
                return;
            }

            if (!other.TryGetComponent<PlayerController>(out _))
            {
                return;
            }

            if (!RoomManager.Instance.TryStartRoom(this))
            {
                return;
            }

            StartEncounter();
        }

        private void StartEncounter()
        {
            _isActive = true;
            _pendingCount = _enemySpawnPoints.Length;

            foreach (Door door in _doors)
            {
                door.Close();
            }

            foreach (EnemySpawnPoint spawnPoint in _enemySpawnPoints)
            {
                StartCoroutine(SpawnAfterDelay(spawnPoint));
            }
        }

        private IEnumerator SpawnAfterDelay(EnemySpawnPoint spawnPoint)
        {
            if (spawnPoint.SpawnDelay > 0f)
            {
                yield return new WaitForSeconds(spawnPoint.SpawnDelay);
            }

            Adbagture.Enemy.Enemy enemy = Adbagture.Enemy.EnemyManager.Instance.SpawnEnemy(spawnPoint.EnemyPrefab, spawnPoint.transform.position);
            _aliveEnemies.Add(enemy);
            enemy.OnDied += HandleEnemyDied;
        }

        private void HandleEnemyDied(Adbagture.Enemy.Enemy enemy)
        {
            enemy.OnDied -= HandleEnemyDied;
            _aliveEnemies.Remove(enemy);
            _pendingCount--;

            if (_pendingCount == 0)
            {
                ClearRoom();
            }
        }

        private void ClearRoom()
        {
            _isActive = false;
            _isCleared = true;

            foreach (Door door in _doors)
            {
                door.Open();
            }

            RoomManager.Instance.NotifyRoomCleared(this);
        }
    }
}
