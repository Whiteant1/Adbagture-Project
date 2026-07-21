// [임시 비활성화] Assets/Scripts/Player/PlayerAttack.cs와 클래스/네임스페이스가 중복되어
// 컴파일 에러(CS0101)를 막기 위해 통합 검토 전까지 #if false로 비활성화함.
#if false
using System.Collections; // 코루틴(IEnumerator)을 쓰기 위해 반드시 상단에 추가해야 합니다!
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

        // 연속 휘두르기 설정
        [Header("연속 공격 설정")]
        [SerializeField] private float _doubleWhipDelay = 0.05f; // 1타 스윙 후 2타가 나가기까지의 딜레이 (초)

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
            _doubleWhipDelay = Mathf.Max(0.05f, 1f / _combatStats.AttacksPerSecond * 0.5f); // 공격 속도에 따라 딜레이를 조정 (최소 0.05초)

            // 직접 인스턴스화하지 않고, 연속 발사 코루틴을 시작합니다.
            StartCoroutine(DoubleWhipRoutine());
        }

        // 2회 연속 발사하는 코루틴 함수
        private IEnumerator DoubleWhipRoutine()
        {
            Vector2 direction = GetAttackDirection();
            Vector3 spawnPosition = transform.position;
            Transform playerRef = transform;

            // 1타: 기본 방향으로 부채꼴 스윙
            SwordProjectile firstWhip = Instantiate(_swordProjectilePrefab, spawnPosition, Quaternion.identity);
            firstWhip.Init(direction, _combatStats.RollDamage(), playerRef, false);

            
            // 지정한 시간(초)만큼 대기합니다.
            // (1타 스윙이 어느 정도 진행된 뒤 2타가 반대로 되받아치는 타이밍이 자연스럽습니다.)
            yield return new WaitForSeconds(_doubleWhipDelay);

            // 다시 실시간 마우스 조준 방향을 갱신 (선택사항: 원치 않으면 위 direction을 그대로 사용해도 좋습니다)
            Vector2 secondDirection = GetAttackDirection();
            Vector3 secondSpawnPos = transform.position;

            // 2타: 반대 방향으로 되받아치는 부채꼴 스윙 (마지막 인자를 true로 설정)
            SwordProjectile secondWhip = Instantiate(_swordProjectilePrefab, secondSpawnPos, Quaternion.identity);
            secondWhip.Init(secondDirection, _combatStats.RollDamage(), playerRef, false);
            
        }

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
#endif