using System;
using UnityEngine;
using Adbagture.Common;
using Adbagture.Item;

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

        public event Action<Enemy> OnDied;

        public float MoveSpeed => _moveSpeed;
        public float AttackPower => _attackPower;
        public float CurrentHealth => _currentHealth;
        public float MaxHealth => _maxHealth;

        protected virtual void Awake()
        {
            _currentHealth = _maxHealth;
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
