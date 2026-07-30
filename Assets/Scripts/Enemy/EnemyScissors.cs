using UnityEngine;
using Adbagture.Player;

namespace Adbagture.Enemy
{
    public class EnemyScissors : MeleeEnemy
    {
        [SerializeField, Tooltip("공격이 명중했을 때 Torn 상태이상이 걸릴 확률")]
        [Range(0f, 1f)]
        private float _tornDebuffChance = 0.5f;

        // 원형 범위 대신 그웬(리그 오브 레전드) Q처럼 플레이어 방향을 향한 부채꼴로 장판을 예고 -
        // 장판 프리팹 자체가 부채꼴 모양(스프라이트+Collider2D)이어야 하고, 기준 방향(0도)은 위쪽(+Y)으로
        // 그려져 있다고 가정함(다른 Room/문 프리팹과 동일한 "North 기준" 관례). 공격 시작 시점의 플레이어
        // 방향으로 고정되고 이후 플레이어가 움직여도 따라 돌지 않음(스킬샷형 판정, EnemyClockBomb과 동일한
        // "목표 고정" 관례).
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
            return Quaternion.Euler(0f, 0f, angle - 90f);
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
