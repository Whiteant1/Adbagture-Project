using UnityEngine;
using Adbagture.Player;

namespace Adbagture.Enemy
{
    public class EnemyScissors : MeleeEnemy
    {
        [SerializeField, Tooltip("공격이 명중했을 때 Torn 상태이상이 걸릴 확률")]
        [Range(0f, 1f)]
        private float _tornDebuffChance = 0.5f;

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
