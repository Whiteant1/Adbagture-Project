using UnityEngine;
using UnityEngine.InputSystem;

namespace Adbagture.Player
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerController : MonoBehaviour
    {
        [SerializeField] private InputActionReference _moveAction;
        [SerializeField] private float _moveSpeed = 4f;

        private Rigidbody2D _rigidbody;
        private Vector2 _moveInput;

        private void Awake()
        {
            _rigidbody = GetComponent<Rigidbody2D>();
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
        }

        // 타일맵 콜라이더와의 충돌 처리를 위해 물리 갱신 주기에 맞춰 이동시킴
        private void FixedUpdate()
        {
            Vector2 targetPosition = _rigidbody.position + _moveInput * (_moveSpeed * Time.fixedDeltaTime);
            _rigidbody.MovePosition(targetPosition);
        }
    }
}
