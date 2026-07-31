using UnityEngine;
using Adbagture.Player;

namespace Adbagture.Enemy
{
    // 다른 몬스터(MeleeEnemy/RangedEnemy)와 달리 플레이어를 추적하지 않고 무작위 방향으로 배회하다가,
    // 쿨타임마다 구르기(빠른 이동)/점프(플레이어 위치로 도약 후 착지 범위 피해) 스킬 중 하나를 무작위로 사용함.
    // 플레이어와의 접촉 데미지는 평소에도 항상 적용되고, 구르기 중에는 배율만큼 더 세짐(점프 도약 중에는 제외 -
    // 착지 시 장판 판정으로 별도 처리하므로 중복 피해 방지).
    [RequireComponent(typeof(Rigidbody2D))]
    public class EnemySoccerBall : Enemy
    {
        private enum State
        {
            Wander,
            Roll,
            Jump
        }

        private static readonly int IsRollingParam = Animator.StringToHash("IsRolling");
        private static readonly int JumpTrigger = Animator.StringToHash("Jump");

        [SerializeField, Tooltip("무작위 배회 방향을 새로 고르는 주기(초)")]
        private float _wanderDirectionChangeInterval = 2f;
        [SerializeField, Tooltip("구르기/점프 스킬을 무작위로 하나 사용하는 주기(초) - 배회 중일 때만 카운트됨")]
        private float _skillCooldown = 4f;

        [Header("구르기(Roll)")]
        [SerializeField, Tooltip("구르기 중 이동속도 배율(_moveSpeed에 곱해짐)")]
        private float _rollSpeedMultiplier = 3f;
        [SerializeField, Tooltip("구르기 지속 시간(초)")]
        private float _rollDuration = 1f;
        [SerializeField, Tooltip("구르기 중 플레이어와 접촉했을 때 접촉 데미지에 곱해지는 배율")]
        private float _rollDamageMultiplier = 2f;

        [Header("점프(Jump)")]
        [SerializeField, Tooltip("점프 스킬 사용 시 플레이어 위치에 소환되는 판정용 장판 프리팹(빨간 장판) - 비워두면 장판/피해 없이 도약만 함")]
        private AttackAreaTelegraph _jumpTelegraphPrefab;
        [SerializeField, Tooltip("_jumpTelegraphPrefab의 스프라이트/Collider2D 원본 크기에 곱해지는 배율")]
        private Vector2 _jumpAreaScale = Vector2.one;
        [SerializeField, Tooltip("도약을 시작해 착지하기까지 걸리는 시간(초) - 장판도 이 시간 동안 노출된 뒤 착지와 동시에 판정됨")]
        private float _jumpDuration = 0.6f;

        [Header("접촉 데미지")]
        [SerializeField, Tooltip("플레이어와 접촉 시 재히트까지 최소 간격(초) - 서로 밀착된 채 여러 틱 겹쳐도 매 프레임 피해가 들어가지 않도록 방지")]
        private float _contactDamageInterval = 1f;
        [SerializeField, Range(0f, 1f), Tooltip("피격(접촉 데미지/점프 착지) 시 ZipperTangle 상태이상이 걸릴 확률")]
        private float _zipperTangleChance = 0.7f;

        private Rigidbody2D _rigidbody;
        private Animator _ownAnimator;
        private State _state = State.Wander;
        private Vector2 _wanderDirection;
        private float _nextWanderDirectionChangeTime;
        private float _nextSkillTime;
        private float _rollEndTime;
        private float _jumpStartTime;
        private float _jumpEndTime;
        private Vector2 _jumpStartPosition;
        private Vector2 _jumpTargetPosition;
        private AttackAreaTelegraph _activeJumpTelegraph;
        private float _nextContactDamageTime;

        protected override void Awake()
        {
            base.Awake();
            _rigidbody = GetComponent<Rigidbody2D>();
            _ownAnimator = GetComponent<Animator>();
            PickRandomWanderDirection();
            _nextSkillTime = Time.time + _skillCooldown;
        }

        private void FixedUpdate()
        {
            switch (_state)
            {
                case State.Wander:
                    UpdateWander();
                    break;

                case State.Roll:
                    UpdateRoll();
                    break;

                case State.Jump:
                    UpdateJump();
                    break;
            }
        }

        private void UpdateWander()
        {
            if (Time.time >= _nextWanderDirectionChangeTime)
            {
                PickRandomWanderDirection();
            }

            if (Time.time >= _nextSkillTime)
            {
                StartRandomSkill();
                return;
            }

            _rigidbody.MovePosition(_rigidbody.position + _wanderDirection * (_moveSpeed * Time.fixedDeltaTime));
        }

        private void UpdateRoll()
        {
            _rigidbody.MovePosition(_rigidbody.position + _wanderDirection * (_moveSpeed * _rollSpeedMultiplier * Time.fixedDeltaTime));

            if (Time.time >= _rollEndTime)
            {
                EndRoll();
            }
        }

        private void UpdateJump()
        {
            float t = _jumpDuration > 0f ? Mathf.Clamp01((Time.time - _jumpStartTime) / _jumpDuration) : 1f;
            _rigidbody.MovePosition(Vector2.Lerp(_jumpStartPosition, _jumpTargetPosition, t));

            if (Time.time >= _jumpEndTime)
            {
                LandJump();
            }
        }

        private void PickRandomWanderDirection()
        {
            _wanderDirection = Random.insideUnitCircle.normalized;
            _nextWanderDirectionChangeTime = Time.time + _wanderDirectionChangeInterval;
        }

        private void StartRandomSkill()
        {
            _nextSkillTime = Time.time + _skillCooldown;

            if (Random.value < 0.5f)
            {
                StartRoll();
            }
            else
            {
                StartJump();
            }
        }

        private void StartRoll()
        {
            _state = State.Roll;
            _rollEndTime = Time.time + _rollDuration;
            PickRandomWanderDirection();
            _ownAnimator?.SetBool(IsRollingParam, true);
        }

        private void EndRoll()
        {
            _state = State.Wander;
            _ownAnimator?.SetBool(IsRollingParam, false);
            PickRandomWanderDirection();
        }

        // 플레이어를 찾을 수 없으면(씬에 없는 등) 스킬을 건너뛰고 계속 배회함.
        private void StartJump()
        {
            if (!TryGetPlayer(out Transform playerTransform))
            {
                return;
            }

            _state = State.Jump;
            _jumpStartPosition = _rigidbody.position;
            // 도약 목표는 스킬 시작 시점의 플레이어 위치로 고정됨(스킬샷처럼 도약 도중엔 추적하지 않음).
            _jumpTargetPosition = playerTransform.position;
            _jumpStartTime = Time.time;
            _jumpEndTime = Time.time + _jumpDuration;
            _ownAnimator?.SetTrigger(JumpTrigger);

            if (_jumpTelegraphPrefab != null)
            {
                _activeJumpTelegraph = Instantiate(_jumpTelegraphPrefab, _jumpTargetPosition, Quaternion.identity);
                _activeJumpTelegraph.transform.localScale = new Vector3(_jumpAreaScale.x, _jumpAreaScale.y, 1f);
                _activeJumpTelegraph.PlayGrowthAnimation(_jumpDuration);
            }
        }

        private void LandJump()
        {
            _rigidbody.MovePosition(_jumpTargetPosition);

            if (_activeJumpTelegraph != null)
            {
                if (TryGetPlayer(out Transform playerTransform) && _activeJumpTelegraph.Contains(playerTransform.position))
                {
                    PlayerHealth playerHealth = playerTransform.GetComponent<PlayerHealth>();
                    if (playerHealth != null)
                    {
                        playerHealth.TakeDamage(_attackPower);

                        if (Random.value < _zipperTangleChance)
                        {
                            playerHealth.GetComponent<PlayerStatusEffects>()?.ApplyStatusEffect(StatusEffectType.ZipperTangle);
                        }

                        Debug.Log($"{name}이(가) 착지하며 Player에게 {_attackPower} 피해를 입힘");
                    }
                }

                Destroy(_activeJumpTelegraph.gameObject);
                _activeJumpTelegraph = null;
            }

            _state = State.Wander;
            PickRandomWanderDirection();
        }

        // 점프 도약 중(장판이 떠 있는 동안) 처치당하면 LandJump가 실행되지 않아 장판이 파괴되지 않고
        // 씬에 남는 버그가 있었음 - 죽는 시점에 직접 정리(MeleeEnemy._activeTelegraph와 동일한 문제).
        protected override void Die()
        {
            if (_activeJumpTelegraph != null)
            {
                Destroy(_activeJumpTelegraph.gameObject);
                _activeJumpTelegraph = null;
            }

            base.Die();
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
            // 점프 도약 중에는 착지 시 장판 판정으로 별도 처리되므로 몸통 접촉 피해는 주지 않음(중복 방지).
            if (_state == State.Jump || Time.time < _nextContactDamageTime)
            {
                return;
            }

            if (!other.TryGetComponent(out PlayerHealth playerHealth))
            {
                return;
            }

            float damage = _state == State.Roll ? _attackPower * _rollDamageMultiplier : _attackPower;
            playerHealth.TakeDamage(damage);

            if (Random.value < _zipperTangleChance)
            {
                playerHealth.GetComponent<PlayerStatusEffects>()?.ApplyStatusEffect(StatusEffectType.ZipperTangle);
            }

            _nextContactDamageTime = Time.time + _contactDamageInterval;
            Debug.Log($"{name}이(가) Player와 충돌해 {damage} 피해를 입힘{(_state == State.Roll ? " (구르기 중 가중)" : string.Empty)}");
        }
    }
}
