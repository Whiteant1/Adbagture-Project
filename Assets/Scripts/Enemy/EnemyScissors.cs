using UnityEngine;
using Adbagture.Player;

namespace Adbagture.Enemy
{
    public class EnemyScissors : MeleeEnemy
    {
        [SerializeField, Tooltip("공격이 명중했을 때 Torn 상태이상이 걸릴 확률")]
        [Range(0f, 1f)]
        private float _tornDebuffChance = 0.5f;

        [SerializeField, Tooltip("_telegraphPrefab 스프라이트의 부채꼴 '가운데(이등분선)'가 실제로 그려진 방향(도, atan2 표준 - " +
            "0=+X/동쪽/3시, 90=+Y/북쪽/12시, 반시계로 증가) - 한쪽 가장자리가 아니라 반드시 가운데 방향이어야 함(가장자리를 기준으로 " +
            "잡으면 부채꼴 전체가 목표 기준 한쪽으로 절반 각도만큼 치우쳐 보임). 현재 스프라이트는 한쪽 모서리가 남쪽(-90도), " +
            "반대쪽이 대략 -150도라 가운데는 -120도. " +
            "플레이 모드에서 실제로 공격시켜보고 부채꼴이 플레이어 반대쪽을 보면 이 값을 180 만큼 더/빼서 맞추면 됨")]
        private float _spriteBaseAngle = -120f;

        [SerializeField, Tooltip("본체 스프라이트가 그려진 기준 방향(도, atan2 표준) - 이동 방향으로 회전시킬 때 보정값. " +
            "위 _spriteBaseAngle(부채꼴 장판용)과는 별개로 본체 스프라이트 전용. " +
            "플레이 모드에서 실제로 이동시켜보고 몸체가 반대/엇나간 방향을 보면 이 값을 조정하면 됨")]
        private float _bodySpriteBaseAngle = 180f;

        // 이동하는 동안 실제 이동 방향을 바라보도록 몸체를 회전(장판 회전과는 완전히 별개 계산 - MeleeEnemy.OnMove
        // 참고). Rigidbody2D의 Freeze Rotation 제약과 무관하게 스크립트가 transform.rotation을 직접 갱신하므로
        // 물리 충돌로 인한 회전 없이 항상 이동 방향만 그대로 반영됨.
        protected override void OnMove(Vector2 direction)
        {
            if (direction.sqrMagnitude <= 0.0001f)
            {
                return;
            }

            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0f, 0f, angle - _bodySpriteBaseAngle);
        }

        // 원형 범위 대신 그웬(리그 오브 레전드) Q처럼 플레이어 방향을 향한 부채꼴로 장판을 예고 -
        // 장판 프리팹 자체가 부채꼴 모양(스프라이트+Collider2D)이어야 함. 스프라이트가 그려진 기준 방향은
        // _spriteBaseAngle로 보정(원래는 위쪽(+Y)으로 그려져 있다고 가정했으나, 실제 스프라이트가 다른
        // 방향으로 그려져 있어 인스펙터에서 조정 가능하게 뺌). 공격 시작 시점의 플레이어 방향으로 고정되고
        // 이후 플레이어가 움직여도 따라 돌지 않음(스킬샷형 판정, EnemyClockBomb과 동일한 "목표 고정" 관례).
        protected override Quaternion GetTelegraphRotation()
        {
            if (!TryGetPlayer(out Transform playerTransform))
            {
                return Quaternion.identity;
            }

            Vector2 direction = (Vector2)playerTransform.position - (Vector2)transform.position;

            if (direction.sqrMagnitude <= 0.0001f)
            {
                return Quaternion.identity;
            }

            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            return Quaternion.Euler(0f, 0f, angle - _spriteBaseAngle);
        }

        // 옷을 찢는 몬스터 - 공격이 명중해도 확률적으로만 Torn 상태이상을 부여
        protected override bool PerformAttack()
        {
            bool didHit = base.PerformAttack();

            if (didHit && Random.value < _tornDebuffChance && TryGetPlayer(out Transform playerTransform))
            {
                playerTransform.GetComponent<PlayerStatusEffects>()?.ApplyStatusEffect(StatusEffectType.Torn);
            }

            return didHit;
        }
    }
}
