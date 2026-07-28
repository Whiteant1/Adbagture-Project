using UnityEngine;
using Adbagture.Player;
using Adbagture.Room;

namespace Adbagture.Enemy
{
    public class EnemyWaterBottle : MeleeEnemy
    {
        [SerializeField, Tooltip("공격 판정 직후 자리에 남는 물웅덩이 장판 프리팹(색상별로 다른 스프라이트 지정 가능, 예: BottleR/Y/B_pool). 비워두면 물웅덩이가 생기지 않음")]
        private AttackAreaTelegraph _puddlePrefab;
        [SerializeField, Tooltip("물웅덩이의 최종 크기(x, y 비율 포함) - 리소스 프레임이 전부 같은 크기로 만들어져 있어도 이 값으로 원하는 비율(예: x:y = 1:3.5)로 표시됨")]
        private Vector2 _puddleScale = new Vector2(1f, 3.5f);
        [SerializeField, Tooltip("물웅덩이가 스폰된 뒤 _puddlePrefab의 _growthSprites를 순서대로 보여주며 이 시간 동안 작은 크기에서 _puddleScale까지 커짐")]
        private float _puddleGrowthDuration = 1f;
        [SerializeField, Tooltip("물웅덩이 장판이 틱마다 주는 피해량")]
        private float _puddleDamagePerTick = 1f;
        [SerializeField, Tooltip("물웅덩이 장판의 피해 판정 간격(초)")]
        private float _puddleTickInterval = 1f;

        // 다음 공격이 실행될 때까지 유지되다가 그 시점에 교체되는 물웅덩이 - 정해진 시간이 지나 자동으로
        // 사라지지 않고, 이 몬스터가 다시 공격할 때(HandleTelegraphAfterAttack 재호출) 파괴 후 새로 생성됨.
        private DamageZone _activePuddle;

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

        // 공격 예고 장판은 기본 동작대로 파괴하고, 그 자리에 물웅덩이 프리팹을 새로 배치해 지속 피해를 주는
        // DamageZone으로 전환. 이전 물웅덩이가 아직 남아있으면(다음 공격 전까지 유지되는 중) 여기서 교체함.
        protected override void HandleTelegraphAfterAttack(AttackAreaTelegraph telegraph)
        {
            Vector3 position = telegraph.transform.position;

            base.HandleTelegraphAfterAttack(telegraph);

            if (_activePuddle != null)
            {
                Destroy(_activePuddle.gameObject);
                _activePuddle = null;
            }

            if (_puddlePrefab == null)
            {
                return;
            }

            // DungeonGenerator 자식으로 생성해두면 몬스터가 이동해도 그 자리에 고정되고,
            // 다음 층 생성 시 ClearExistingDungeon()이 함께 정리해준다.
            AttackAreaTelegraph puddleArea = Instantiate(_puddlePrefab, position, Quaternion.identity, DungeonGenerator.Instance.transform);
            Vector3 targetScale = new Vector3(_puddleScale.x, _puddleScale.y, 1f);
            // _growthSprites가 비어있어 성장 애니메이션이 시작되지 않는 경우에도 최종 비율(x:y = 1:3.5 등)은
            // 항상 적용되도록 먼저 지정 - 프레임이 있으면 아래 호출이 작은 크기부터 다시 키우며 덮어씀.
            puddleArea.transform.localScale = targetScale;
            // 리소스 프레임들이 전부 같은 크기로 만들어져 있어, 스프라이트가 바뀌는 동안 트랜스폼 스케일도
            // 함께 키워 실제로 커지는 것처럼 보이게 함(AttackAreaTelegraph.PlayGrowthAnimation의 스케일 오버로드).
            puddleArea.PlayGrowthAnimation(_puddleGrowthDuration, targetScale);

            _activePuddle = puddleArea.gameObject.AddComponent<DamageZone>();
            _activePuddle.Init(_puddleDamagePerTick, _puddleTickInterval);
        }
    }
}
