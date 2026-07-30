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
        private static readonly int AttackTrigger = Animator.StringToHash("Attack");

        [SerializeField] protected float _maxHealth = 10f;
        [SerializeField] protected float _moveSpeed = 2f;
        [SerializeField] protected float _attackPower = 1f;
        [SerializeField] protected ItemData _dropItemData;
        [SerializeField, Range(0f, 1f), Tooltip("처치 시 _dropItemData를 드랍할 확률(0~1). 1이면 항상 드랍, 0이면 드랍 안 함")]
        protected float _dropChance = 1f;
        [SerializeField, Tooltip("체크하면 EnemyManager가 일반 몬스터용이 아닌 보스 전용 체력바 프리팹으로 생성함")]
        private bool _isBoss;

        protected float _currentHealth;

        private PlayerController _player;
        private Animator _animator;

        public event Action<Enemy> OnDied;

        public float MoveSpeed => _moveSpeed;
        public float AttackPower => _attackPower;
        public float CurrentHealth => _currentHealth;
        public float MaxHealth => _maxHealth;
        public bool IsBoss => _isBoss;

        protected virtual void Awake()
        {
            _currentHealth = _maxHealth;
            _animator = GetComponent<Animator>();
        }

        // 공격 모션 재생(Attack Trigger). MeleeEnemy는 장판 예고 시작 시점에, RangedEnemy는 투사체 발사 시점에 호출.
        // Animator가 없는 몬스터(EnemyDummy 등)는 조용히 무시됨 - Idle 애니메이션은 컨트롤러의 기본 상태로만 표현되고
        // 별도 파라미터가 필요 없어 Attack Trigger 하나만 있으면 됨(Attack 상태 종료 시 Exit Time으로 자동 복귀).
        protected void PlayAttackAnimation()
        {
            if (_animator != null)
            {
                _animator.SetTrigger(AttackTrigger);
            }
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

            if (_dropItemData != null && UnityEngine.Random.value < _dropChance)
            {
                ItemManager.Instance.SpawnItemPickup(_dropItemData, transform.position);
            }

            OnDied?.Invoke(this);
            Destroy(gameObject);
        }
    }
}
