using UnityEngine;
using Adbagture.Player;

namespace Adbagture.Enemy
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class EnemyWaterBottle : Enemy
    {
        private enum State
        {
            Idle,
            Chase
        }

        [SerializeField] private float _detectionRange = 6f;
        [SerializeField] private float _attackInterval = 1f;

        private Rigidbody2D _rigidbody;
        private PlayerController _player;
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
                    if (distance > _detectionRange)
                    {
                        _state = State.Idle;
                        break;
                    }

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

            playerTransform = _player.transform;
            return true;
        }
    }
}
