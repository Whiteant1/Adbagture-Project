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
            Chase,
            Telegraph
        }

        [SerializeField] private float _detectionRange = 6f;
        [SerializeField, Tooltip("이 거리 안에 들어오면 추적을 멈추고 장판 예고를 시작함(탐지용 사거리)")]
        private float _attackRange = 1.5f;
        [SerializeField, Tooltip("_telegraphPrefab의 스프라이트/PolygonCollider2D 모양에 곱해지는 크기 배율(기본 1,1 = 프리팹에 그려진 원본 크기 그대로)")]
        private Vector2 _attackAreaScale = Vector2.one;
        [SerializeField] private float _telegraphDuration = 0.5f;
        [SerializeField] private float _attackInterval = 1.5f;
        [SerializeField, Tooltip("공격 전 정지 시 표시하고 실제 데미지 판정 모양으로도 쓰이는 장판. 스프라이트 모양이 곧 공격 범위이므로 반드시 지정해야 함(비워두면 항상 빗나감)")]
        private AttackAreaTelegraph _telegraphPrefab;

        private Rigidbody2D _rigidbody;
        private State _state = State.Idle;
        private float _nextAttackTime;
        private float _telegraphEndTime;
        private AttackAreaTelegraph _activeTelegraph;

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
                    // 원거리처럼 사거리 밖이면 접근만 함. 원거리와 달리 사거리 안에 들어와도 물러나지 않고
                    // 멈춰서 공격 타이밍을 기다림(멀어지지 않음).
                    if (distance > _attackRange)
                    {
                        MoveTowards(playerTransform.position);
                        return;
                    }

                    if (Time.time >= _nextAttackTime)
                    {
                        StartTelegraph();
                    }
                    break;

                case State.Telegraph:
                    // 빨간 장판으로 공격 범위를 예고하는 동안은 제자리에 멈춰 있어야 함.
                    // Dynamic Rigidbody2D라 플레이어/다른 몬스터와 부딪히면 속도가 남아 밀려날 수 있어 매 틱 강제로 0으로 고정.
                    _rigidbody.linearVelocity = Vector2.zero;

                    if (Time.time >= _telegraphEndTime)
                    {
                        ExecuteAttack();
                    }
                    break;
            }
        }

        private void MoveTowards(Vector3 targetPosition)
        {
            Vector2 direction = ((Vector2)targetPosition - _rigidbody.position).normalized;
            _rigidbody.MovePosition(_rigidbody.position + direction * (_moveSpeed * Time.fixedDeltaTime));
        }

        private void StartTelegraph()
        {
            _state = State.Telegraph;
            _telegraphEndTime = Time.time + _telegraphDuration;
            PlayAttackAnimation();

            if (_telegraphPrefab != null)
            {
                _activeTelegraph = Instantiate(_telegraphPrefab, transform.position, Quaternion.identity, transform);
                // 자식으로 생성돼 몬스터 자신의 스케일(예: 스프라이트 크기 조정용 2배 등)이 곱해지므로,
                // 그만큼 나눠서 실제 월드 크기가 항상 _attackAreaScale과 정확히 일치하도록 함
                Vector3 parentScale = transform.lossyScale;
                _activeTelegraph.transform.localScale = new Vector3(
                    _attackAreaScale.x / parentScale.x,
                    _attackAreaScale.y / parentScale.y,
                    1f);
                _activeTelegraph.PlayGrowthAnimation(_telegraphDuration);
            }
        }

        private void ExecuteAttack()
        {
            // 판정에 _activeTelegraph의 모양(PolygonCollider2D)이 필요하므로 파괴하기 전에 먼저 판정한다.
            PerformAttack();

            if (_activeTelegraph != null)
            {
                HandleTelegraphAfterAttack(_activeTelegraph);
                _activeTelegraph = null;
            }

            _nextAttackTime = Time.time + _attackInterval;
            _state = State.Chase;
        }

        // 공격 판정이 끝난 뒤 장판을 어떻게 처리할지 결정하는 훅. 기본은 예고 임무가 끝났으니 즉시 파괴.
        // 물웅덩이처럼 판정 후에도 자리에 남아 지속 피해를 줘야 하는 몬스터는 오버라이드해서 대체 처리(예: DamageZone 부착).
        protected virtual void HandleTelegraphAfterAttack(AttackAreaTelegraph telegraph)
        {
            Destroy(telegraph.gameObject);
        }

        // 공격 판정 본체. 돌진/범위 공격 등 기믹이 있는 몬스터는 이 메서드를 오버라이드해서 구현.
        // 반환값은 실제로 Player를 맞췄는지 여부 - 상태이상처럼 "명중 시에만" 추가로 적용해야 하는 하위 클래스가 참고
        protected virtual bool PerformAttack()
        {
            if (!TryGetPlayer(out Transform playerTransform))
            {
                return false;
            }

            if (_activeTelegraph == null || !_activeTelegraph.Contains(playerTransform.position))
            {
                Debug.Log($"{name}의 공격이 빗나감 (Player가 장판 범위를 벗어남)");
                return false;
            }

            PlayerHealth playerHealth = playerTransform.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(_attackPower);
                Debug.Log($"{name}이(가) Player를 공격함 ({_attackPower} 피해)");
            }

            return true;
        }
    }
}
