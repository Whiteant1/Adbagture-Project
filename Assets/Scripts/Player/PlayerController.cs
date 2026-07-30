using UnityEngine;
using UnityEngine.InputSystem;

namespace Adbagture.Player
{
    [RequireComponent(typeof(Rigidbody2D), typeof(Animator))]
    public class PlayerController : MonoBehaviour
    {
        private static readonly int IsMovedHash = Animator.StringToHash("isMoved");
        private static readonly int MoveXHash = Animator.StringToHash("MoveX");
        private static readonly int MoveYHash = Animator.StringToHash("MoveY");

        [SerializeField] private InputActionReference _moveAction;
        [SerializeField] private float _moveSpeed = 4f;
        // WASD는 디지털 입력이라 방향키를 바꿔 누를 때 한 프레임 입력이 (0,0)이 될 수 있음.
        // 이 순간 바로 Idle로 전환되면 재진입 시 Move 상태(Blend Tree)의 재생 시간이 0으로 리셋되어
        // 방향 전환마다 스프라이트가 1번 프레임부터 다시 재생되는 것처럼 보임 -> 짧은 유예시간으로 방지.
        [SerializeField] private float _stopGraceDuration = 0.1f;

        private Rigidbody2D _rigidbody;
        private Animator _animator;
        private Vector2 _moveInput;
        private float _lastMovingTime = float.NegativeInfinity;
        private float _stiffenEndTime = float.NegativeInfinity;

        // Wet 등 이동속도 디버프가 적용하는 배율(PlayerStatusEffects가 매 프레임 갱신, 기본 1)
        public float MoveSpeedMultiplier { get; set; } = 1f;

        // 시계(MoveSpeedBuffItemData) 등 아이템 이동속도 버프가 적용하는 배율(PlayerItemBuffs가 매 프레임
        // 갱신, 기본 1) - 디버프 배율과 별도로 관리해 두 시스템이 서로의 값을 덮어쓰지 않고 곱해서 함께 적용됨.
        public float ItemMoveSpeedMultiplier { get; set; } = 1f;

        private bool IsStiffened => Time.time < _stiffenEndTime;

        // 공격 등 경직(hitstun)을 유발하는 행동이 호출 - 이미 경직 중이면 더 늦게 끝나는 쪽으로만 갱신(중복 호출로 조기 해제되지 않도록)
        public void Stiffen(float duration)
        {
            _stiffenEndTime = Mathf.Max(_stiffenEndTime, Time.time + duration);
        }

        private void Awake()
        {
            _rigidbody = GetComponent<Rigidbody2D>();
            _animator = GetComponent<Animator>();
            // FixedUpdate(물리 주기)와 렌더링 주기가 달라 생기는 떨림 현상을 보간으로 완화
            _rigidbody.interpolation = RigidbodyInterpolation2D.Interpolate;
        }

        // 던전 생성 직후 시작 방 위치로 배치하는 등, 이동이 아닌 즉시 순간이동에 사용.
        // Rigidbody2D.position을 직접 설정해 보간(Interpolate) 잔상 없이 즉시 반영되게 함.
        public void Teleport(Vector3 position)
        {
            _rigidbody.position = position;
        }

        private void OnEnable()
        {
            _moveAction.action.Enable();
        }

        private void OnDisable()
        {
            _moveAction.action.Disable();
        }

        private void Update()
        {
            _moveInput = _moveAction.action.ReadValue<Vector2>();

            bool isMoving = _moveInput.sqrMagnitude > 0.0001f;
            if (isMoving)
            {
                _lastMovingTime = Time.time;

                // Blend Tree(8방향)가 방향을 유지한 채 정지하도록, 입력이 없을 때는 마지막 방향값을 덮어쓰지 않음
                _animator.SetFloat(MoveXHash, _moveInput.x);
                _animator.SetFloat(MoveYHash, _moveInput.y);
            }

            bool isConsideredMoving = Time.time - _lastMovingTime < _stopGraceDuration;
            _animator.SetBool(IsMovedHash, isConsideredMoving);
        }

        // 타일맵 콜라이더와의 충돌 처리를 위해 물리 갱신 주기에 맞춰 이동시킴
        private void FixedUpdate()
        {
            if (IsStiffened)
            {
                return;
            }

            Vector2 targetPosition = _rigidbody.position + _moveInput * (_moveSpeed * MoveSpeedMultiplier * ItemMoveSpeedMultiplier * Time.fixedDeltaTime);
            _rigidbody.MovePosition(targetPosition);
        }
    }
}
