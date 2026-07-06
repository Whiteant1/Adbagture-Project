using UnityEngine;
using UnityEngine.InputSystem;

namespace Adbagture.Player
{
    // Player 본체(스프라이트/애니메이터)는 회전시키지 않고, FirePoint 등 조준이 필요한 자식만 마우스 방향으로 회전시키기 위한 축
    public class RotationAxis : MonoBehaviour
    {
        [SerializeField] private Camera _camera;

        private Vector2 _aimDirection = Vector2.right;

        private void Awake()
        {
            if (_camera == null)
            {
                _camera = Camera.main;
            }
        }

        private void Update()
        {
            _aimDirection = GetMouseDirection();

            float angle = Mathf.Atan2(_aimDirection.y, _aimDirection.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0f, 0f, angle);
        }

        // 마우스 스크린 좌표를 이 축이 위치한 z평면 기준 월드 좌표로 변환해 바라볼 방향을 계산
        private Vector2 GetMouseDirection()
        {
            Vector2 mouseScreenPosition = Mouse.current.position.ReadValue();
            Vector3 screenPoint = new Vector3(mouseScreenPosition.x, mouseScreenPosition.y,
                _camera.WorldToScreenPoint(transform.position).z);
            Vector3 mouseWorldPosition = _camera.ScreenToWorldPoint(screenPoint);

            Vector2 direction = (Vector2)mouseWorldPosition - (Vector2)transform.position;
            return direction.sqrMagnitude > 0.0001f ? direction : _aimDirection;
        }
    }
}
