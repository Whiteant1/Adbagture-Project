using UnityEngine;
using UnityEngine.InputSystem;

namespace Adbagture.Player
{
    [RequireComponent(typeof(PlayerCombatStats))]
    public class PlayerAttack : MonoBehaviour
    {
        [SerializeField] private InputActionReference _attackAction;
        [SerializeField] private SwordProjectile _swordProjectilePrefab;
        [SerializeField] private Transform _firePoint;
        [SerializeField] private Camera _camera;

        private PlayerCombatStats _combatStats;
        private float _nextAttackTime;

        private void Awake()
        {
            _combatStats = GetComponent<PlayerCombatStats>();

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

            Vector2 direction = GetAttackDirection();
            Vector3 spawnPosition = _firePoint != null ? _firePoint.position : transform.position;

            SwordProjectile projectile = Instantiate(_swordProjectilePrefab, spawnPosition, Quaternion.identity);
            projectile.Init(direction, _combatStats.RollDamage());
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
    }
}
