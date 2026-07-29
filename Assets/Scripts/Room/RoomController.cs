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
        [SerializeField] private Transform _floorVisual;
        [SerializeField] private GameObject _stairs;

        // 문 방향에 맞춰 방 전체(DungeonGenerator가 인스턴스화한 루트)가 회전해도, 방향성 없는
        // 바닥 타일 아트는 항상 정방향으로 보이도록 DungeonGenerator가 역회전시키는 대상.
        // 벽 타일맵은 문 뚫린 위치가 실제 연결 방향과 맞아야 하므로 이 대상에서 제외하고 방과 함께 회전시킨다.
        public Transform FloorVisual => _floorVisual;

        // FloorVisual과 동일한 이유로 노출 - 계단도 방향성 없는 아트라 방이 회전해도
        // DungeonGenerator가 이 오브젝트의 회전만 되돌려 항상 정방향으로 보이게 함.
        public GameObject Stairs => _stairs;

        private readonly List<Adbagture.Enemy.Enemy> _aliveEnemies = new List<Adbagture.Enemy.Enemy>();
        private bool _isActive;
        private bool _isCleared;
        // 스폰 대기 중 + 생존 중인 적의 합. 스폰 지연 도중 먼저 스폰된 적이 전멸해도
        // 아직 스폰되지 않은 적이 있으면 방을 클리어 처리하지 않기 위해 별도로 셈
        private int _pendingCount;

        // 프로시저럴 던전 생성 시(DungeonGenerator) 인스턴스화 직후 door 배열을 주입하기 위한 런타임 초기화.
        // 인스펙터에서 미리 배치된 방(_doors를 직접 연결한 경우)은 호출할 필요 없음.
        public void Initialize(Door[] doors)
        {
            _doors = doors;
        }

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

            // 스폰 포인트가 없는 방(Start/Tent 등)은 죽일 적이 없어 HandleEnemyDied가 호출될 일이
            // 없으므로, 여기서 즉시 클리어 처리하지 않으면 문이 영구히 닫힌 채로 남는다.
            if (_pendingCount == 0)
            {
                ClearRoom();
                return;
            }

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

            // 보스 방처럼 클리어 후 다음 층으로 가는 계단이 있는 방에만 연결되어 있음(그 외 방은 비워둠).
            if (_stairs != null)
            {
                _stairs.SetActive(true);
            }

            RoomManager.Instance.NotifyRoomCleared(this);
        }
    }
}
