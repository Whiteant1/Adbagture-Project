using System;
using UnityEngine;
using Adbagture.Common;
using Adbagture.Item;
using Adbagture.Player;

namespace Adbagture.Enemy
{
    [RequireComponent(typeof(Collider2D))]
    public abstract class Enemy : MonoBehaviour, IHealthProvider
    {
        [SerializeField] protected float _maxHealth = 10f;
        [SerializeField] protected float _moveSpeed = 2f;
        [SerializeField] protected float _attackPower = 1f;
        [SerializeField] protected ItemData _dropItemData;

        protected float _currentHealth;

        private PlayerController _player;

        public event Action<Enemy> OnDied;

        public float MoveSpeed => _moveSpeed;
        public float AttackPower => _attackPower;
        public float CurrentHealth => _currentHealth;
        public float MaxHealth => _maxHealth;

        protected virtual void Awake()
        {
            _currentHealth = _maxHealth;
        }

        // 플레이어를 추적/조준해야 하는 하위 클래스(MeleeEnemy, RangedEnemy 등)가 공통으로 쓰는 지연 캐싱 조회.
        // Singleton<T>.Instance와 동일한 방식: PlayerController가 Singleton이 아니므로 처음 필요할 때 씬에서 한 번만 찾아 캐싱.
        protected bool TryGetPlayer(out Transform playerTransform)
        {
            if (_player == null)
            {
                _player = FindFirstObjectByType<PlayerController>();
            }

            if (_player == null)
            {
                playerTransform = null;
                return false;
            }

            playerTransform = _player.transform;
            return true;
        }

        public virtual void TakeDamage(float amount)
        {
            _currentHealth -= amount;
            Debug.Log($"{name}이(가) {amount} 피해를 받음 (남은 체력: {_currentHealth}/{_maxHealth})");

            if (_currentHealth <= 0f)
            {
                Die();
            }
        }

        protected virtual void Die()
        {
            Debug.Log($"{name} 처치됨");

            if (_dropItemData != null)
            {
                ItemManager.Instance.SpawnItemPickup(_dropItemData, transform.position);
            }

            OnDied?.Invoke(this);
            Destroy(gameObject);
        }
    }
}
