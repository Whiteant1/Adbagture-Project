using System.Collections.Generic;
using UnityEngine;
using Adbagture.Player;

namespace Adbagture.Room
{
    [RequireComponent(typeof(Collider2D))]
    public class RoomController : MonoBehaviour
    {
        [SerializeField] private Door[] _doors;
        [SerializeField] private Transform[] _enemySpawnPoints;

        private readonly List<Adbagture.Enemy.Enemy> _aliveEnemies = new List<Adbagture.Enemy.Enemy>();
        private bool _isActive;
        private bool _isCleared;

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

            foreach (Door door in _doors)
            {
                door.Close();
            }

            foreach (Transform spawnPoint in _enemySpawnPoints)
            {
                Adbagture.Enemy.Enemy enemy = Adbagture.Enemy.EnemyManager.Instance.SpawnEnemy(spawnPoint.position);
                _aliveEnemies.Add(enemy);
                enemy.OnDied += HandleEnemyDied;
            }
        }

        private void HandleEnemyDied(Adbagture.Enemy.Enemy enemy)
        {
            enemy.OnDied -= HandleEnemyDied;
            _aliveEnemies.Remove(enemy);

            if (_aliveEnemies.Count == 0)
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
