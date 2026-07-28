using UnityEngine;
using Adbagture.Player;
using Adbagture.Room;

namespace Adbagture.Enemy
{
    public class EnemyWaterBottle : MeleeEnemy
    {
        [SerializeField, Tooltip("공격 판정 직후 자리에 남는 물웅덩이 장판 프리팹(색상별로 다른 스프라이트 지정 가능, 예: BottleR/Y/B_pool). 비워두면 물웅덩이가 생기지 않음")]
        private AttackAreaTelegraph _puddlePrefab;
        [SerializeField, Tooltip("물웅덩이 장판이 틱마다 주는 피해량")]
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

        // 공격 예고 장판은 임무가 끝났으니 기본 동작대로 파괴하고, 같은 위치/크기에 별도의 물웅덩이 프리팹을
        // 새로 배치해 지속 피해를 주는 DamageZone으로 전환 - 예고 장판과 다른 스프라이트(색상별 웅덩이)를 쓸 수 있음.
        // 장판 범위는 공격 범위와 동일하게 유지하기 위해 예고 장판과 같은 스케일(_attackAreaScale 적용값)을 그대로 물려줌.
        protected override void HandleTelegraphAfterAttack(AttackAreaTelegraph telegraph)
        {
            Vector3 position = telegraph.transform.position;
            Vector3 scale = telegraph.transform.localScale;

            base.HandleTelegraphAfterAttack(telegraph);

            if (_puddlePrefab == null)
            {
                return;
            }

            // DungeonGenerator 자식으로 생성해두면 몬스터가 이동해도 그 자리에 고정되고,
            // 다음 층 생성 시 ClearExistingDungeon()이 함께 정리해준다.
            AttackAreaTelegraph puddle = Instantiate(_puddlePrefab, position, Quaternion.identity, DungeonGenerator.Instance.transform);
            puddle.transform.localScale = scale;
            puddle.gameObject.AddComponent<DamageZone>().Init(_puddleDamagePerTick, _puddleTickInterval, _puddleDuration);
        }
    }
}
