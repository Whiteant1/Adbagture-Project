using UnityEngine;
using Adbagture.Player;

namespace Adbagture.Enemy
{
    [RequireComponent(typeof(Rigidbody2D))]
    public abstract class MeleeEnemy : Enemy
    {
        private enum State
        {
            Idle,
            Chase
        }

        [SerializeField] private float _detectionRange = 6f;
        [SerializeField] private float _attackInterval = 1f;

        private Rigidbody2D _rigidbody;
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
                    // 탐지 범위를 벗어나도 Idle로 복귀하지 않고 계속 추적함(한 번 발견하면 놓치지 않음).
                    // 추후 은신 기믹 등 외부 트리거가 추적을 끊고 싶을 때만 State.Idle로 되돌리는 방식으로 확장 예정.
                    MoveTowards(playerTransform.position);
                    break;
            }
        }

        private void MoveTowards(Vector3 targetPosition)
        {
            Vector2 direction = ((Vector2)targetPosition - _rigidbody.position).normalized;
            _rigidbody.MovePosition(_rigidbody.position + direction * (_moveSpeed * Time.fixedDeltaTime));
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            TryDealContactDamage(collision.collider);
        }

        private void OnCollisionStay2D(Collision2D collision)
        {
            TryDealContactDamage(collision.collider);
        }

        private void TryDealContactDamage(Collider2D other)
        {
            if (Time.time < _nextAttackTime)
            {
                return;
            }

            PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();
            if (playerHealth == null)
            {
                return;
            }

            _nextAttackTime = Time.time + _attackInterval;
            playerHealth.TakeDamage(_attackPower);
            Debug.Log($"{name}이(가) Player와 접촉해 공격함 ({_attackPower} 피해)");
        }
    }
}
