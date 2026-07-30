using System.Collections;
using UnityEngine;

namespace Adbagture.Enemy
{
    // 몬스터 공격 예고(장판) 프리팹에 부착. 스프라이트 모양 그대로를 Collider2D로 판정 범위로 사용해서,
    // 몬스터마다 원형/사각형/부채꼴 등 서로 다른 모양의 스프라이트만 갈아끼우면 실제 공격 판정도 그 모양을 그대로 따라감
    // (판정 로직을 모양별로 따로 만들 필요 없음). PolygonCollider2D뿐 아니라 CircleCollider2D/CapsuleCollider2D 등
    // Collider2D를 상속하는 어떤 콜라이더든 그대로 붙여서 교체 가능(모두 OverlapPoint를 지원). 스프라이트 임포트 시
    // Physics Shape을 모양에 맞게 설정해야 함(Polygon 사용 시) - Claude/UNITY_EDITOR_SETTINGS.md의
    // "몬스터 공격 범위 모양(AttackAreaTelegraph)" 항목 참고.
    [RequireComponent(typeof(SpriteRenderer))]
    public class AttackAreaTelegraph : MonoBehaviour
    {
        [SerializeField, Tooltip("작은 크기부터 큰 크기 순서로 넣어두면 PlayGrowthAnimation() 호출 시 이 순서대로 스프라이트가 바뀌며 커지는 것처럼 보임. 비워두면 원래 스프라이트가 그대로 유지됨")]
        private Sprite[] _growthSprites;

        private Collider2D _hitArea;
        private SpriteRenderer _spriteRenderer;
        private Coroutine _growthCoroutine;

        private void Awake()
        {
            // PolygonCollider2D/CircleCollider2D/CapsuleCollider2D 등 어떤 Collider2D 파생 컴포넌트를
            // 붙였는지 상관없이 그대로 판정에 사용 - 몬스터마다 콜라이더 종류를 바꿔 끼울 수 있음.
            _hitArea = GetComponent<Collider2D>();
            _spriteRenderer = GetComponent<SpriteRenderer>();
            // Rigidbody2D를 가진 몬스터의 자식으로 생성되므로, 트리거가 아니면 몬스터 본체의 복합 콜라이더에
            // 합쳐져 물리적으로 밀어내는 벽처럼 동작해버림 - 판정 전용이라 항상 트리거여야 함.
            _hitArea.isTrigger = true;
        }

        public bool Contains(Vector2 worldPoint)
        {
            return _hitArea.OverlapPoint(worldPoint);
        }

        // duration 동안 _growthSprites를 순서대로 균등하게 나눠 보여줘 크기가 점점 커지는 것처럼 연출함.
        // 실제 판정 범위(Collider2D)는 이 애니메이션과 무관하게 처음 스케일된 크기 그대로 유지됨 - 장판
        // 범위는 항상 공격 범위와 같아야 하므로, 시각적으로만 커지고 판정은 처음부터 최종 크기로 고정.
        public void PlayGrowthAnimation(float duration)
        {
            StartGrowth(duration, Vector3.one, false);
        }

        // 리소스 자체가 프레임마다 크기 차이 없이 만들어졌을 때를 위한 오버로드 - 스프라이트를 갈아끼우는 동안
        // transform.localScale도 targetScale까지 함께 커지도록 해서, 스프라이트만으로는 표현 못 하는 확대 효과를
        // 코드로 보정한다. 이 경우엔 트랜스폼이 실제로 커지므로 Collider2D(판정 범위)도 함께 커짐에 유의.
        public void PlayGrowthAnimation(float duration, Vector3 targetScale)
        {
            StartGrowth(duration, targetScale, true);
        }

        private void StartGrowth(float duration, Vector3 targetScale, bool animateScale)
        {
            if (_growthSprites == null || _growthSprites.Length == 0)
            {
                return;
            }

            if (_growthCoroutine != null)
            {
                StopCoroutine(_growthCoroutine);
            }

            _growthCoroutine = StartCoroutine(GrowthRoutine(duration, targetScale, animateScale));
        }

        private IEnumerator GrowthRoutine(float duration, Vector3 targetScale, bool animateScale)
        {
            int frameCount = _growthSprites.Length;
            float frameDuration = duration / frameCount;
            WaitForSeconds wait = new WaitForSeconds(frameDuration);

            for (int i = 0; i < frameCount; i++)
            {
                _spriteRenderer.sprite = _growthSprites[i];

                if (animateScale)
                {
                    transform.localScale = targetScale * ((i + 1f) / frameCount);
                }

                yield return wait;
            }
        }
    }
}
