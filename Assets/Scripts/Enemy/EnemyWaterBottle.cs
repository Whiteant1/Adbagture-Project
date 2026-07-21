using UnityEngine;
using Adbagture.Player;

namespace Adbagture.Enemy
{
    public class EnemyWaterBottle : MeleeEnemy
    {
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
    }
}
