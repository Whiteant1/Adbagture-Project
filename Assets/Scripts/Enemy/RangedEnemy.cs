using UnityEngine;

namespace Adbagture.Enemy
{
    [RequireComponent(typeof(Rigidbody2D))]
    public abstract class RangedEnemy : Enemy
    {
        private enum State
        {
            Idle,
            Chase,
            Attack,
            Retreat
        }

        [SerializeField] private float _detectionRange = 8f;
        [SerializeField] private float _attackRange = 5f;
        [SerializeField] private float _attackInterval = 1.5f;
        [SerializeField, Tooltip("사거리 안/밖 여부(추적↔후퇴 전환)를 다시 판단하는 주기(초) - 값을 키우면 플레이어가 사거리 경계에 걸쳐 있을 때 매 틱 방향이 뒤바뀌는 예민한 반응이 느려짐(반응속도 저하)")]
        private float _rangeDecisionInterval = 0.3f;
        [SerializeField] private EnemyProjectile _projectilePrefab;

        private Rigidbody2D _rigidbody;
        private State _state = State.Idle;
        private float _nextAttackTime;
        private float _nextRangeDecisionTime;
        private bool _isWithinAttackRange;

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

            if (_state == State.Idle)
            {
                if (distance <= _detectionRange)
                {
                    _state = State.Chase;
                }
                return;
            }

            // 탐지 후에는 MeleeEnemy와 동일하게 Idle로 돌아가지 않고 Chase/Attack/Retreat 사이만 순환함
            // (은신 등 별도 기믹 도입 전까지 사거리 안팎을 오가며 계속 교전).
            // 사거리 안/밖 여부는 매 틱 새로 재는 대신 _rangeDecisionInterval마다만 갱신 - 플레이어가
            // 사거리 경계에 딱 걸쳐 있을 때 거리값이 미세하게 오가는 것만으로 Chase/Retreat가 프레임마다
            // 뒤바뀌던 반응을 완화함(그 사이엔 마지막으로 판단한 결과를 그대로 유지).
            if (Time.time >= _nextRangeDecisionTime)
            {
                _isWithinAttackRange = distance <= _attackRange;
                _nextRangeDecisionTime = Time.time + _rangeDecisionInterval;
            }

            if (!_isWithinAttackRange)
            {
                _state = State.Chase;
                MoveTowards(playerTransform.position);
                return;
            }

            if (Time.time >= _nextAttackTime)
            {
                _state = State.Attack;
                FireAt(playerTransform.position);
                return;
            }

            // 공격 쿨타임 중에는 사거리 가장 바깥으로 후퇴(다음 공격까지 최대한 거리를 벌림)
            _state = State.Retreat;
            MoveAwayFrom(playerTransform.position);
        }

        private void MoveTowards(Vector3 targetPosition)
        {
            Vector2 direction = ((Vector2)targetPosition - _rigidbody.position).normalized;
            _rigidbody.MovePosition(_rigidbody.position + direction * (_moveSpeed * Time.fixedDeltaTime));
        }

        private void MoveAwayFrom(Vector3 targetPosition)
        {
            Vector2 direction = (_rigidbody.position - (Vector2)targetPosition).normalized;
            _rigidbody.MovePosition(_rigidbody.position + direction * (_moveSpeed * Time.fixedDeltaTime));
        }

        private void FireAt(Vector3 targetPosition)
        {
            _nextAttackTime = Time.time + _attackInterval;
            PlayAttackAnimation();
            LaunchAttack(targetPosition);
        }

        // 실제 공격 효과 생성. 기본은 직선으로 날아가는 EnemyProjectile이지만, 시한폭탄처럼 다른 투사체
        // 거동(목표 지점까지 날아가 떨어진 뒤 지연 폭발 등)이 필요한 몬스터는 이 메서드를 오버라이드.
        protected virtual void LaunchAttack(Vector3 targetPosition)
        {
            Vector2 direction = ((Vector2)targetPosition - _rigidbody.position).normalized;
            EnemyProjectile projectile = Instantiate(_projectilePrefab, transform.position, Quaternion.identity);
            projectile.Init(direction, _attackPower);

            Debug.Log($"{name}이(가) Player를 향해 투사체 발사 ({_attackPower} 피해)");
        }
    }
}
