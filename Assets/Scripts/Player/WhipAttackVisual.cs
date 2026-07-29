using System.Collections;
using UnityEngine;

namespace Adbagture.Player
{
    // 채찍 공격의 시각 연출 전용 컴포넌트. 실제 피해 판정(부채꼴 범위)은 PlayerAttack이 담당하고,
    // 여기서는 스프라이트/프리팹 없이 LineRenderer만으로 "휘두르는" 느낌의 연출만 그림.
    [RequireComponent(typeof(LineRenderer))]
    public class WhipAttackVisual : MonoBehaviour
    {
        [SerializeField, Tooltip("채찍 라인이 그려지는 길이(월드 유닛) - PlayerAttack._attackRange와 별개로 조절 가능")]
        private float _length = 3f;
        [SerializeField] private float _swingDuration = 0.12f;
        [SerializeField] private int _segmentCount = 10;
        [SerializeField, Tooltip("스윙 중 끝쪽이 지나온 방향으로 처지는 정도(도) - 값을 키울수록 채찍이 더 크게 휘어짐")]
        private float _trailBend = 50f;

        private LineRenderer _lineRenderer;
        private Coroutine _swingCoroutine;

        private void Awake()
        {
            _lineRenderer = GetComponent<LineRenderer>();
            _lineRenderer.useWorldSpace = true;
            _lineRenderer.positionCount = 0;
        }

        public void Play(Vector3 origin, Vector2 direction, float angle)
        {
            if (_swingCoroutine != null)
            {
                StopCoroutine(_swingCoroutine);
            }

            _swingCoroutine = StartCoroutine(SwingRoutine(origin, direction, angle));
        }

        // 부채꼴의 한쪽 끝에서 반대쪽 끝까지 채찍 끝이 훑고 지나가는 것처럼 라인을 스윕시킴
        private IEnumerator SwingRoutine(Vector3 origin, Vector2 direction, float angle)
        {
            float baseAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            float halfAngle = angle * 0.5f;
            float elapsed = 0f;

            _lineRenderer.positionCount = _segmentCount + 1;

            while (elapsed < _swingDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / _swingDuration);
                float tipAngle = Mathf.Lerp(baseAngle - halfAngle, baseAngle + halfAngle, t);

                // 스윙 진행도(t)에 따라 -1(오목)에서 +1(볼록)로 부드럽게 부호가 바뀌어, 스윙 시작엔 한쪽으로
                // 오목하게 휘었다가 중반부에 곧게 펴지고 후반부엔 반대쪽으로 볼록하게 휘는 채찍 스냅 느낌을 냄
                float curveDirection = -Mathf.Cos(t * Mathf.PI);
                DrawWhip(origin, tipAngle, curveDirection);
                yield return null;
            }

            _lineRenderer.positionCount = 0;
        }

        // 끝(tip)은 항상 현재 스윙 각도를 그대로 따라가고, 밑동에 가까울수록 이전 각도 쪽으로 처지게 그려
        // 채찍이 휘어지며 딸려오는 것처럼 보이게 함(밑동은 반지름이 작아 각도 차이가 거의 안 보임).
        // curveDirection의 부호로 볼록/오목 방향을 뒤집음
        private void DrawWhip(Vector3 origin, float tipAngleDegrees, float curveDirection)
        {
            for (int i = 0; i <= _segmentCount; i++)
            {
                float t = (float)i / _segmentCount;
                float bend = (1f - t) * _trailBend * curveDirection;
                float segmentAngle = (tipAngleDegrees - bend) * Mathf.Deg2Rad;
                Vector3 point = origin + new Vector3(Mathf.Cos(segmentAngle), Mathf.Sin(segmentAngle), 0f) * (t * _length);
                _lineRenderer.SetPosition(i, point);
            }
        }
    }
}
