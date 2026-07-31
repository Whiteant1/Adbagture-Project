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
        [SerializeField, Tooltip("_telegraphPrefab의 스프라이트/Collider2D 모양에 곱해지는 크기 배율(기본 1,1 = 프리팹에 그려진 원본 크기 그대로)")]
        private Vector2 _attackAreaScale = Vector2.one;
        [SerializeField] protected float _telegraphDuration = 0.5f;
        [SerializeField] private float _attackInterval = 1.5f;
        [SerializeField, Tooltip("공격 전 정지 시 표시하고 실제 데미지 판정 모양으로도 쓰이는 장판. 스프라이트 모양이 곧 공격 범위이므로 반드시 지정해야 함(비워두면 항상 빗나감)")]
        private AttackAreaTelegraph _telegraphPrefab;

        protected Rigidbody2D _rigidbody;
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
                    OnTelegraphTick();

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
            OnMove(direction);
        }

        // 실제로 이동한 방향(정규화된 벡터)을 매 이동 틱마다 알려주는 훅. 기본은 아무 것도 하지 않음(제자리
        // 유지형 스프라이트는 방향 표시가 필요 없음). 이동 방향으로 몸체를 회전시키고 싶은 몬스터는
        // 오버라이드(EnemyScissors 참고) - 장판 회전(GetTelegraphRotation)은 이 몬스터 자신의 transform.rotation과
        // 무관하게 플레이어 방향으로 별도 계산되고, Instantiate(..., parent)에 전달하는 회전은 항상 월드 기준으로
        // 적용되므로 몸체를 회전시켜도 부채꼴 범위 계산/판정에는 영향을 주지 않음.
        protected virtual void OnMove(Vector2 direction)
        {
        }

        private void StartTelegraph()
        {
            _state = State.Telegraph;
            _telegraphEndTime = Time.time + _telegraphDuration;
            PlayAttackAnimation();

            if (_telegraphPrefab != null)
            {
                Transform parent = GetTelegraphParent();
                _activeTelegraph = Instantiate(_telegraphPrefab, GetTelegraphSpawnPosition(), GetTelegraphRotation(), parent);

                if (parent != null)
                {
                    // 몬스터 자신의 자식으로 생성되면 몬스터 스케일(예: 스프라이트 크기 조정용 2배 등)이 곱해지므로,
                    // 그만큼 나눠서 실제 월드 크기가 항상 _attackAreaScale과 정확히 일치하도록 함
                    Vector3 parentScale = parent.lossyScale;
                    _activeTelegraph.transform.localScale = new Vector3(
                        _attackAreaScale.x / parentScale.x,
                        _attackAreaScale.y / parentScale.y,
                        1f);
                }
                else
                {
                    // 부모 없이 월드에 바로 생성되면(예: 플레이어 위치를 노리는 스킬샷형 공격) 보정 없이 그대로 적용
                    _activeTelegraph.transform.localScale = new Vector3(_attackAreaScale.x, _attackAreaScale.y, 1f);
                }

                _activeTelegraph.PlayGrowthAnimation(_telegraphDuration);
            }
        }

        // 장판이 생성될 위치. 기본은 몬스터 자기 자신의 위치(제자리 공격). 플레이어 위치를 노리는 스킬샷형
        // 공격(예: 점프 슬램)이 필요한 몬스터는 이 메서드를 오버라이드해서 공격 시작 시점의 목표 위치를 반환.
        protected virtual Vector3 GetTelegraphSpawnPosition()
        {
            return transform.position;
        }

        // 장판의 부모 Transform. 기본은 몬스터 자신(제자리에서 함께 스케일/위치가 맞물림). 플레이어 위치처럼
        // 몬스터와 무관한 고정 좌표에 생성해야 하는 경우 null을 반환하도록 오버라이드(월드에 바로 생성됨).
        protected virtual Transform GetTelegraphParent()
        {
            return transform;
        }

        // 장판의 회전(월드 기준). 기본은 무회전(원형처럼 방향이 의미 없는 모양 전용). 부채꼴처럼 방향성이
        // 있는 모양은 공격 시작 시점의 플레이어 방향으로 회전시키도록 오버라이드(예: EnemyScissors) -
        // 그웬 Q처럼 시전 시점에 고정되고 이후 플레이어를 따라 돌지 않는 스킬샷형 판정이 됨.
        protected virtual Quaternion GetTelegraphRotation()
        {
            return Quaternion.identity;
        }

        // 장판이 노출되는 동안(State.Telegraph) 매 FixedUpdate 틱마다 호출됨. 기본은 제자리에 멈춰
        // 있어야 하므로 속도를 0으로 고정(Dynamic Rigidbody2D라 충돌로 밀려날 수 있어 매 틱 강제).
        // 목표 지점으로 뛰어들며 공격하는 몬스터는 이 메서드를 오버라이드해서 이동을 대신 구현.
        protected virtual void OnTelegraphTick()
        {
            _rigidbody.linearVelocity = Vector2.zero;
        }

        private void ExecuteAttack()
        {
            // 판정에 _activeTelegraph의 모양(Collider2D)이 필요하므로 파괴하기 전에 먼저 판정한다.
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

        // 장판(_activeTelegraph)이 떠 있는 도중 몬스터가 죽으면(예: 도약 슬램 중 플레이어에게 처치당함)
        // ExecuteAttack이 실행되지 않아 HandleTelegraphAfterAttack이 호출될 기회가 없으므로, 장판이 파괴되지
        // 않고 씬에 그대로 남는 버그가 있었음 - 죽는 시점에 직접 정리.
        protected override void Die()
        {
            if (_activeTelegraph != null)
            {
                Destroy(_activeTelegraph.gameObject);
                _activeTelegraph = null;
            }

            base.Die();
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
