using UnityEngine;

namespace Adbagture.Enemy
{
    // 책 몬스터 - 근접(MeleeEnemy)에서 원거리(RangedEnemy)로 변경됨. 발사체 자체는 RangedEnemy 기본
    // 동작(LaunchAttack)을 그대로 재사용하고, 공격 직후 잠깐 이동속도를 크게 올려 "뒤로 구르며" 후퇴하는
    // 것처럼 보이게 함 - RangedEnemy가 공격 직후 사거리 안/쿨타임 중이면 자연히 Retreat 상태로 전환해
    // MoveAwayFrom을 호출하는 기존 흐름을 그대로 활용하고, 그 이동속도만 잠깐 부스트하는 방식이라
    // 별도의 이동 로직/상태를 새로 만들 필요가 없음.
    public class EnemyBook : RangedEnemy
    {
        [SerializeField, Tooltip("공격 직후 뒤로 구르는(빠르게 후퇴하는) 동안 이동속도에 곱해지는 배율")]
        private float _rollSpeedMultiplier = 3f;
        [SerializeField, Tooltip("구르기가 지속되는 시간(초) - 이 시간이 지나면 이동속도가 원래대로 돌아옴")]
        private float _rollDuration = 0.3f;

        private float _baseMoveSpeed;
        private float _rollEndTime;

        protected override void Awake()
        {
            base.Awake();
            _baseMoveSpeed = _moveSpeed;
        }

        private void Update()
        {
            if (Time.time >= _rollEndTime)
            {
                _moveSpeed = _baseMoveSpeed;
            }
        }

        protected override void LaunchAttack(Vector3 targetPosition)
        {
            base.LaunchAttack(targetPosition);

            _moveSpeed = _baseMoveSpeed * _rollSpeedMultiplier;
            _rollEndTime = Time.time + _rollDuration;
        }
    }
}
