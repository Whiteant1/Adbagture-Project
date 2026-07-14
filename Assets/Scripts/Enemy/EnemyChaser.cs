using UnityEngine;
using Adbagture.Player;

namespace Adbagture.Enemy
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class EnemyChaser : Enemy
    {
        private enum State
        {
            Idle,
            Chase,
            Attack
        }

        [SerializeField] private float _detectionRange = 6f;
        [SerializeField] private float _attackRange = 1.2f;
        [SerializeField] private float _attackInterval = 1f;

        private Rigidbody2D _rigidbody;
        private PlayerController _player;
        private PlayerHealth _playerHealth;
        private State _state = State.Idle;
        private float _nextAttackTime;

        protected override void Awake()
        {
            base.Awake();
            _rigidbody = GetComponent<Rigidbody2D>();
        }

        private void FixedUpdate()
        {
            if (!TryGetPlayer(out Transform playerTransform))
            {
                return;
            }

            float distance = Vector2.Distance(_rigidbody.position, playerTransform.position);

            switch (_state)
            {
                case State.Idle:
                    if (distance <= _detectionRange)
                    {
                        _state = State.Chase;
                    }
                    break;

                case State.Chase:
                    // 공격 사거리 안이면 즉시 Attack으로, 탐지 범위 밖으로 벗어나면 Idle로 복귀 (같은 값이라 왕복 떨림 없음)
                    if (distance <= _attackRange)
                    {
                        _state = State.Attack;
                        break;
                    }

                    if (distance > _detectionRange)
                    {
                        _state = State.Idle;
                        break;
                    }

                    MoveTowards(playerTransform.position);
                    break;

                case State.Attack:
                    if (distance > _attackRange)
                    {
                        _state = State.Chase;
                        break;
                    }

                    TryAttack();
                    break;
            }
        }

        private void MoveTowards(Vector3 targetPosition)
        {
            Vector2 direction = ((Vector2)targetPosition - _rigidbody.position).normalized;
            _rigidbody.MovePosition(_rigidbody.position + direction * (_moveSpeed * Time.fixedDeltaTime));
        }

        private void TryAttack()
        {
            if (Time.time < _nextAttackTime)
            {
                return;
            }

            _nextAttackTime = Time.time + _attackInterval;
            _playerHealth.TakeDamage(_attackPower);
            Debug.Log($"{name}이(가) Player를 공격함 ({_attackPower} 피해)");
        }

        private bool TryGetPlayer(out Transform playerTransform)
        {
            // Singleton.Instance와 동일한 방식: Awake 실행 순서에 관계없이 처음 필요할 때 씬에서 찾아 캐싱
            if (_player == null)
            {
                _player = FindFirstObjectByType<PlayerController>();
            }

            if (_player == null)
            {
                playerTransform = null;
                return false;
            }

            if (_playerHealth == null)
            {
                _playerHealth = _player.GetComponent<PlayerHealth>();
            }

            playerTransform = _player.transform;
            return true;
        }
    }
}
