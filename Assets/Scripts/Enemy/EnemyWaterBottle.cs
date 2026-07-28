using UnityEngine;
using Adbagture.Player;
using Adbagture.Room;

namespace Adbagture.Enemy
{
    public class EnemyWaterBottle : MeleeEnemy
    {
        [SerializeField, Tooltip("공격 판정 직후 자리에 남는 물웅덩이 장판이 틱마다 주는 피해량")]
        private float _puddleDamagePerTick = 1f;
        [SerializeField, Tooltip("물웅덩이 장판의 피해 판정 간격(초)")]
        private float _puddleTickInterval = 1f;
        [SerializeField, Tooltip("물웅덩이 장판이 사라지기까지 남아있는 시간(초)")]
        private float _puddleDuration = 3f;

        // 물에 젖게 만드는 몬스터 - 공격이 명중하면 항상 Wet 상태이상을 부여
        protected override bool PerformAttack()
        {
            bool didHit = base.PerformAttack();

            if (didHit && TryGetPlayer(out Transform playerTransform))
            {
                playerTransform.GetComponent<PlayerStatusEffects>()?.ApplyStatusEffect(StatusEffectType.Wet);
            }

            return didHit;
        }

        // 공격 판정이 끝나도 장판을 바로 없애지 않고 물웅덩이로 남겨 지속 피해를 주는 DamageZone으로 전환.
        // 판정 범위는 공격 예고 때 쓰인 모양(AttackAreaTelegraph)을 그대로 재사용함.
        protected override void HandleTelegraphAfterAttack(AttackAreaTelegraph telegraph)
        {
            // 예고 중엔 이 몬스터의 자식이었지만, 몬스터가 이동해도 웅덩이는 그 자리에 남아있어야 하므로 부모에서 분리.
            // DungeonGenerator 자식으로 옮겨두면 다음 층 생성 시 ClearExistingDungeon()이 함께 정리해줌.
            telegraph.transform.SetParent(DungeonGenerator.Instance.transform, true);
            telegraph.gameObject.AddComponent<DamageZone>().Init(_puddleDamagePerTick, _puddleTickInterval, _puddleDuration);
        }
    }
}
