using UnityEngine;
using Adbagture.Player;

namespace Adbagture.Enemy
{
    // 지우개 몬스터 - 제자리에서 장판을 펼치는 기본 MeleeEnemy 공격 대신, 공격 시작 시점의 플레이어 위치에
    // 장판을 그리고 그 장판이 노출되는 동안 자신이 직접 그 위로 뛰어들어 착지와 동시에 판정하는 "점프 슬램".
    // Idle/Chase 추적과 판정(PerformAttack)은 MeleeEnemy를 그대로 재사용하고 장판 위치/이동 방식만 교체.
    public class EnemyEraser : MeleeEnemy
    {
        [SerializeField, Tooltip("점프 이동 진행도(0=도약 시작, 1=착지)에 따른 속도 곡선 - 기본은 처음/끝이 느리고 중간이 빠른 ease-in-out")]
        private AnimationCurve _jumpEaseCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

        private Vector3 _jumpStartPosition;
        private Vector3 _jumpTargetPosition;
        private float _jumpStartTime;
        private Collider2D _collider;
        private bool _colliderWasTrigger;

        protected override void Awake()
        {
            base.Awake();
            _collider = GetComponent<Collider2D>();
        }

        // 공격 시작 시점의 플레이어 위치를 목표로 고정(스킬샷처럼 이후엔 추적하지 않음, EnemyClockBomb과 동일한 관례).
        protected override Vector3 GetTelegraphSpawnPosition()
        {
            _jumpStartPosition = transform.position;
            _jumpTargetPosition = TryGetPlayer(out Transform playerTransform) ? playerTransform.position : transform.position;
            _jumpStartTime = Time.time;

            // 도약 중에는 플레이어/다른 몬스터 등과 물리적으로 부딪혀 밀리지 않도록 트리거로 전환 -
            // 착지(PerformAttack) 시점에 원래 상태로 되돌림.
            _colliderWasTrigger = _collider.isTrigger;
            _collider.isTrigger = true;

            return _jumpTargetPosition;
        }

        // 몬스터와 무관하게 플레이어 위치에 고정되는 장판이라 자신의 자식으로 만들지 않음.
        protected override Transform GetTelegraphParent()
        {
            return null;
        }

        // 기본(제자리 정지) 대신, 장판 노출 시간(_telegraphDuration) 동안 잡아둔 목표 위치로 뛰어들어
        // 장판 노출이 끝나는 순간(착지)과 정확히 맞물리도록 이동. _jumpEaseCurve로 선형 보간 진행도(t)를
        // 다시 매핑해 처음/끝은 느리고 중간은 빠른 도약처럼 보이게 함.
        protected override void OnTelegraphTick()
        {
            float t = _telegraphDuration > 0f ? Mathf.Clamp01((Time.time - _jumpStartTime) / _telegraphDuration) : 1f;
            float easedT = _jumpEaseCurve.Evaluate(t);
            _rigidbody.MovePosition(Vector2.Lerp(_jumpStartPosition, _jumpTargetPosition, easedT));
        }

        // 착지(공격 판정) 시점 - 도약 중 꺼둔 물리 충돌을 원래 상태로 복구한 뒤 판정. 명중하면
        // 분필과 동일하게 Dirty(더러움, 이동속도 감소) 상태이상을 부여.
        protected override bool PerformAttack()
        {
            _collider.isTrigger = _colliderWasTrigger;
            bool didHit = base.PerformAttack();

            if (didHit && TryGetPlayer(out Transform playerTransform))
            {
                playerTransform.GetComponent<PlayerStatusEffects>()?.ApplyStatusEffect(StatusEffectType.Dirty);
            }

            return didHit;
        }
    }
}
