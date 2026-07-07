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

        private Rigidbody2D _rigidbody;
        private Animator _animator;
        private Vector2 _moveInput;

        private void Awake()
        {
            _rigidbody = GetComponent<Rigidbody2D>();
            _animator = GetComponent<Animator>();
            // FixedUpdate(물리 주기)와 렌더링 주기가 달라 생기는 떨림 현상을 보간으로 완화
            _rigidbody.interpolation = RigidbodyInterpolation2D.Interpolate;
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
            _animator.SetBool(IsMovedHash, isMoving);

            // Blend Tree(8방향)가 방향을 유지한 채 정지하도록, 입력이 없을 때는 마지막 방향값을 덮어쓰지 않음
            if (isMoving)
            {
                _animator.SetFloat(MoveXHash, _moveInput.x);
                _animator.SetFloat(MoveYHash, _moveInput.y);
            }
        }

        // 타일맵 콜라이더와의 충돌 처리를 위해 물리 갱신 주기에 맞춰 이동시킴
        private void FixedUpdate()
        {
            Vector2 targetPosition = _rigidbody.position + _moveInput * (_moveSpeed * Time.fixedDeltaTime);
            _rigidbody.MovePosition(targetPosition);
        }
    }
}
