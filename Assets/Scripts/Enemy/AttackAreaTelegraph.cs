using UnityEngine;

namespace Adbagture.Enemy
{
    // 몬스터 공격 예고(장판) 프리팹에 부착. 스프라이트 모양 그대로를 PolygonCollider2D로 판정 범위로 사용해서,
    // 몬스터마다 원형/사각형/부채꼴 등 서로 다른 모양의 스프라이트만 갈아끼우면 실제 공격 판정도 그 모양을 그대로 따라감
    // (판정 로직을 모양별로 따로 만들 필요 없음). 스프라이트 임포트 시 Physics Shape을 모양에 맞게 설정해야 함
    // - Claude/UNITY_EDITOR_SETTINGS.md의 "몬스터 공격 범위 모양(AttackAreaTelegraph)" 항목 참고.
    [RequireComponent(typeof(SpriteRenderer))]
    [RequireComponent(typeof(PolygonCollider2D))]
    public class AttackAreaTelegraph : MonoBehaviour
    {
        private PolygonCollider2D _hitArea;

        private void Awake()
        {
            _hitArea = GetComponent<PolygonCollider2D>();
            // Rigidbody2D를 가진 몬스터의 자식으로 생성되므로, 트리거가 아니면 몬스터 본체의 복합 콜라이더에
            // 합쳐져 물리적으로 밀어내는 벽처럼 동작해버림 - 판정 전용이라 항상 트리거여야 함.
            _hitArea.isTrigger = true;
        }

        public bool Contains(Vector2 worldPoint)
        {
            return _hitArea.OverlapPoint(worldPoint);
        }
    }
}
