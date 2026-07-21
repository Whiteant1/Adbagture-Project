// [임시 비활성화] Assets/Scripts/Player/SwordProjectile.cs와 클래스/네임스페이스가 중복되어
// 컴파일 에러(CS0101)를 막기 위해 통합 검토 전까지 #if false로 비활성화함.
#if false
using System.Collections.Generic;
using UnityEngine;

namespace Adbagture.Player
{
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(Collider2D))]
    [RequireComponent(typeof(LineRenderer))]
    public class SwordProjectile : MonoBehaviour
    {
        [Header("가방끈 휘두르기 설정")]
        [SerializeField] private float _strapLength = 4f;      // 가방끈 길이 = 부채꼴 공격 반지름
        [SerializeField] private float _swingArcAngle = 120f;  // 부채꼴 스윙 각도 (도)
        [SerializeField] private float _swingSpeed = 7f;       // 스윙 속도 (1회 휘두름 완료까지의 진행 속도)
        [SerializeField] private float _strapWidth = 0.18f;    // 가방끈 두께
        [SerializeField] private float _trailCurve = 45f;      // 스윙 중 끈 끝이 뒤로 휘는 최대 각도 (도)
        [SerializeField] private int _lineSegmentCount = 24;   // 라인렌더러 세그먼트 수 (곡선 부드러움)

        private LineRenderer _lineRenderer;
        private Transform _playerTransform;
        private Vector2 _targetDirection;
        private float _damage;

        private float _swingProgress = 0f; // 0 → 1 로 진행되는 한 번의 스윙
        private EdgeCollider2D _edgeCollider;
        private bool _invertCurve = false; // true면 스윙 방향을 반대로 뒤집음 (2타 콤보용)

        private readonly HashSet<Adbagture.Enemy.Enemy> _hitEnemies = new HashSet<Adbagture.Enemy.Enemy>();

        private void Awake()
        {
            Rigidbody2D rb = GetComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;

            _lineRenderer = GetComponent<LineRenderer>();
            _lineRenderer.positionCount = _lineSegmentCount;
            _lineRenderer.useWorldSpace = true;
            // 가방끈처럼 밑동은 두껍고 끝으로 갈수록 살짝 얇아지게
            _lineRenderer.startWidth = _strapWidth;
            _lineRenderer.endWidth = _strapWidth * 0.6f;

            _edgeCollider = GetComponent<EdgeCollider2D>();
            _edgeCollider.isTrigger = true;
        }

        // invertCurve로 스윙 방향(시계/반시계)을 제어합니다.
        public void Init(Vector2 direction, float damage, Transform playerTransform, bool invertCurve = false)
        {
            _targetDirection = direction.sqrMagnitude > 0.0001f ? direction.normalized : Vector2.right;
            _damage = damage;
            _playerTransform = playerTransform;
            _invertCurve = invertCurve;

            transform.position = _playerTransform.position;
        }

        private void Update()
        {
            if (_playerTransform == null)
            {
                Destroy(gameObject);
                return;
            }

            transform.position = _playerTransform.position;
            _swingProgress += Time.deltaTime * _swingSpeed;

            if (_swingProgress >= 1f)
            {
                Destroy(gameObject);
                return;
            }

            DrawStrapSwing();
        }

        private void DrawStrapSwing()
        {
            Vector3 pivot = _playerTransform.position;

            // 부채꼴 중심 방향을 기준으로 스윙 시작/끝 각도를 잡습니다.
            float baseAngle = Mathf.Atan2(_targetDirection.y, _targetDirection.x);
            float halfArc = _swingArcAngle * 0.5f * Mathf.Deg2Rad;

            // invertCurve에 따라 스윙 회전 방향을 뒤집습니다. (1타/2타가 서로 반대로 휘둘러짐)
            float swingDir = _invertCurve ? -1f : 1f;
            float startAngle = baseAngle + swingDir * halfArc;
            float endAngle = baseAngle - swingDir * halfArc;

            // SmoothStep(ease-in-out): 시작·끝은 느리고 중간이 가장 빠릅니다.
            // → 각속도가 중간에 최대가 되어 끈이 가장 크게 휘는 지점이 자연스럽게 중간에 생깁니다.
            float ease = Mathf.SmoothStep(0f, 1f, _swingProgress);
            float currentAngle = Mathf.Lerp(startAngle, endAngle, ease);

            // 곡률 프로파일: 4p(1-p) 는 양 끝에서 0, 중간(p=0.5)에서 1로 최고점을 찍습니다.
            // 요청하신 "완만하게 시작 → 중간 최고점 → 다시 완만" 곡률 변화가 그대로 구현됩니다.
            float bend01 = 4f * _swingProgress * (1f - _swingProgress);
            float maxLag = _trailCurve * Mathf.Deg2Rad;

            List<Vector2> colliderPoints = new List<Vector2>();
            for (int i = 0; i < _lineSegmentCount; i++)
            {
                float t = (float)i / (_lineSegmentCount - 1); // 0(밑동) → 1(끝)

                // 끝으로 갈수록 스윙 진행 방향의 반대쪽(지나온 쪽)으로 더 많이 뒤처지게 합니다.
                // → 관성으로 휘날리는 가방끈처럼 보이는 트레일 곡선.
                float lag = t * bend01 * maxLag * swingDir;
                float segmentAngle = currentAngle + lag;
                float radius = t * _strapLength;

                Vector3 segmentPos = pivot + new Vector3(
                    Mathf.Cos(segmentAngle) * radius,
                    Mathf.Sin(segmentAngle) * radius,
                    0f);

                _lineRenderer.SetPosition(i, segmentPos);
                colliderPoints.Add(transform.InverseTransformPoint(segmentPos));
            }

            _edgeCollider.SetPoints(colliderPoints);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.TryGetComponent(out Adbagture.Enemy.Enemy enemy))
            {
                return;
            }

            if (!_hitEnemies.Add(enemy))
            {
                return;
            }

            enemy.TakeDamage(_damage);
        }
    }
}
#endif
