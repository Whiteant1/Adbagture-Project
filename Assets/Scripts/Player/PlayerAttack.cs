using UnityEngine;
using UnityEngine.InputSystem;

namespace Adbagture.Player
{
    [RequireComponent(typeof(PlayerCombatStats), typeof(PlayerController), typeof(PlayerItemBuffs))]
    public class PlayerAttack : MonoBehaviour
    {
        [SerializeField] private InputActionReference _attackAction;
        [SerializeField] private Transform _firePoint;
        [SerializeField] private Camera _camera;
        [SerializeField] private WhipAttackVisual _whipVisual;
        [SerializeField, Tooltip("채찍이 닿는 최대 거리 - 채찍 시각 연출 길이(WhipAttackVisual._length)와 맞도록 조정")] private float _attackRange = 4f;
        [SerializeField, Tooltip("공격 방향을 중심으로 한 부채꼴 전체 각도(도)")] private float _attackAngle = 90f;
        [SerializeField, Tooltip("공격 시 경직(이동 불가) 시간 비율 - 실제 경직시간(초) = 이 값 / AttacksPerSecond(공격 간격에 비례, 공격속도가 빠를수록 경직도 짧아짐)")]
        private float _stiffenRatio = 0.3f;

        private PlayerCombatStats _combatStats;
        private PlayerController _playerController;
        private PlayerItemBuffs _itemBuffs;
        private float _nextAttackTime;

        private void Awake()
        {
            _combatStats = GetComponent<PlayerCombatStats>();
            _playerController = GetComponent<PlayerController>();
            _itemBuffs = GetComponent<PlayerItemBuffs>();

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

            // 피해 판정은 클릭 즉시가 아니라 채찍이 다 휘둘러지는 임팩트 타이밍(WhipAttackVisual의
            // Frame4 진입 시점)에 맞춰 적용됨 - 연출 없이 즉시 반영해야 하는 경우(_whipVisual 미할당)만 예외.
            if (_whipVisual != null)
            {
                _whipVisual.Play(origin, direction, _attackAngle, _itemBuffs.AttackRangeMultiplier, () => HitEnemiesInCone(origin, direction));
            }
            else
            {
                HitEnemiesInCone(origin, direction);
            }
        }

        // 채찍 판정은 예고/투사체 없이 공격 순간 즉시 적용 - 사거리 안에서 1차로 후보를 거른 뒤
        // 공격 방향 기준 부채꼴 각도 안에 있는 적에게만 실제로 피해를 줌
        private void HitEnemiesInCone(Vector3 origin, Vector2 direction)
        {
            float damage = _combatStats.RollDamage();
            float halfAngle = _attackAngle * 0.5f;
            // 축구공(AttackRangeBuffItemData) 버프가 걸려있으면 그동안 사거리가 배율만큼 늘어남(기본 1배)
            Collider2D[] candidates = Physics2D.OverlapCircleAll(origin, _attackRange * _itemBuffs.AttackRangeMultiplier);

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
    }
}
