using UnityEngine;
using Adbagture.Player;

namespace Adbagture.Enemy
{
    public class EnemyScissors : MeleeEnemy
    {
        [SerializeField, Tooltip("공격이 명중했을 때 Torn 상태이상이 걸릴 확률")]
        [Range(0f, 1f)]
        private float _tornDebuffChance = 0.5f;

        [SerializeField, Tooltip("_telegraphPrefab 스프라이트가 실제로 그려진 방향(도, atan2 표준 - 0=+X/동쪽/3시, 90=+Y/북쪽/12시, 반시계로 증가). " +
            "본래는 12시(북쪽, 90도) 방향으로 그려졌다고 가정했으나 실제 스프라이트가 6시(남쪽) 방향으로 그려져 있어 기본값을 -90으로 맞춤. " +
            "8시 방향으로 그려진 스프라이트를 쓰려면 -150으로 변경(시계 방향(h) -> 각도 변환: 90 - h*30, 필요하면 재계산). " +
            "플레이 모드에서 실제로 공격시켜보고 부채꼴이 플레이어 반대쪽을 보면 이 값을 180 만큼 더/빼서 맞추면 됨")]
        private float _spriteBaseAngle = -90f;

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
