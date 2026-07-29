using UnityEngine;
using UnityEngine.InputSystem;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Adbagture.Player
{
    [RequireComponent(typeof(PlayerCombatStats), typeof(PlayerController))]
    public class PlayerAttack : MonoBehaviour
    {
        [SerializeField] private InputActionReference _attackAction;
        [SerializeField] private Transform _firePoint;
        [SerializeField] private Camera _camera;
        [SerializeField] private WhipAttackVisual _whipVisual;
        [SerializeField, Tooltip("채찍이 닿는 최대 거리")] private float _attackRange = 3f;
        [SerializeField, Tooltip("공격 방향을 중심으로 한 부채꼴 전체 각도(도)")] private float _attackAngle = 90f;
        [SerializeField, Tooltip("공격 시 경직(이동 불가) 시간 비율 - 실제 경직시간(초) = 이 값 / AttacksPerSecond(공격 간격에 비례, 공격속도가 빠를수록 경직도 짧아짐)")]
        private float _stiffenRatio = 0.3f;

        [Header("디버그 - 히트박스 표시")]
        [SerializeField, Tooltip("Scene/Game 뷰에 실제 피해 판정 범위(부채꼴)를 옅게 표시할지 여부(Gizmos 켜짐 상태에서만 보임, 에디터 전용)")]
        private bool _showHitboxGizmo = true;
        [SerializeField, Tooltip("히트박스 표시 색상 - 알파값을 낮게 두면 살짝만 보이도록 조절 가능")]
        private Color _hitboxGizmoColor = new Color(1f, 0.15f, 0.15f, 0.2f);

        private PlayerCombatStats _combatStats;
        private PlayerController _playerController;
        private float _nextAttackTime;

        private void Awake()
        {
            _combatStats = GetComponent<PlayerCombatStats>();
            _playerController = GetComponent<PlayerController>();

            if (_camera == null)
            {
                _camera = Camera.main;
            }
        }

        private void OnEnable()
        {
            _attackAction.action.Enable();
            _attackAction.action.performed += OnAttackPerformed;
        }

        private void OnDisable()
        {
            _attackAction.action.performed -= OnAttackPerformed;
            _attackAction.action.Disable();
        }

        private void OnAttackPerformed(InputAction.CallbackContext context)
        {
            if (Time.time < _nextAttackTime)
            {
                return;
            }

            _nextAttackTime = Time.time + 1f / _combatStats.AttacksPerSecond;
            _playerController.Stiffen(_stiffenRatio / _combatStats.AttacksPerSecond);

            Vector2 direction = GetAttackDirection();
            Vector3 origin = _firePoint != null ? _firePoint.position : transform.position;

            if (_whipVisual != null)
            {
                _whipVisual.Play(origin, direction, _attackAngle);
            }

            HitEnemiesInCone(origin, direction);
        }

        // 채찍 판정은 예고/투사체 없이 공격 순간 즉시 적용 - 사거리 안에서 1차로 후보를 거른 뒤
        // 공격 방향 기준 부채꼴 각도 안에 있는 적에게만 실제로 피해를 줌
        private void HitEnemiesInCone(Vector3 origin, Vector2 direction)
        {
            float damage = _combatStats.RollDamage();
            float halfAngle = _attackAngle * 0.5f;
            Collider2D[] candidates = Physics2D.OverlapCircleAll(origin, _attackRange);

            foreach (Collider2D candidate in candidates)
            {
                if (!candidate.TryGetComponent(out Adbagture.Enemy.Enemy enemy))
                {
                    continue;
                }

                Vector2 toEnemy = (Vector2)enemy.transform.position - (Vector2)origin;

                if (toEnemy.sqrMagnitude <= 0.0001f || Vector2.Angle(direction, toEnemy) <= halfAngle)
                {
                    enemy.TakeDamage(damage);
                }
            }
        }

        // 마우스 스크린 좌표를 플레이어가 위치한 z평면 기준 월드 좌표로 변환해 공격 방향을 계산
        private Vector2 GetAttackDirection()
        {
            Vector2 mouseScreenPosition = Mouse.current.position.ReadValue();
            Vector3 screenPoint = new Vector3(mouseScreenPosition.x, mouseScreenPosition.y,
                _camera.WorldToScreenPoint(transform.position).z);
            Vector3 mouseWorldPosition = _camera.ScreenToWorldPoint(screenPoint);

            Vector2 direction = (Vector2)mouseWorldPosition - (Vector2)transform.position;
            return direction.sqrMagnitude > 0.0001f ? direction.normalized : Vector2.right;
        }

#if UNITY_EDITOR
        // 실제 피해 판정(HitEnemiesInCone)과 동일한 사거리/각도를 Scene·Game 뷰에 옅게 표시(에디터 전용, 빌드에 포함 안 됨)
        private void OnDrawGizmos()
        {
            if (!_showHitboxGizmo)
            {
                return;
            }

            Vector3 origin = _firePoint != null ? _firePoint.position : transform.position;
            Vector2 direction = Application.isPlaying && _camera != null ? GetAttackDirection() : transform.right;
            float baseAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            float halfAngle = _attackAngle * 0.5f;
            Vector3 startDirection = Quaternion.Euler(0f, 0f, baseAngle - halfAngle) * Vector3.right;
            Vector3 endDirection = Quaternion.Euler(0f, 0f, baseAngle + halfAngle) * Vector3.right;
            // DrawSolidArc의 회전 부호를 가정하지 않고, start->end 방향 사이의 실제 부호 있는 각도를 그대로 사용
            float sweepAngle = Vector3.SignedAngle(startDirection, endDirection, Vector3.forward);

            Handles.color = _hitboxGizmoColor;
            Handles.DrawSolidArc(origin, Vector3.forward, startDirection, sweepAngle, _attackRange);
        }
#endif
    }
}
