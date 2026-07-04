using UnityEngine;

namespace Adbagture.Cameras
{
    public class CameraFollow : MonoBehaviour
    {
        [SerializeField] private Transform _target;
        [SerializeField] private Vector2 _offset;
        [SerializeField] private float _smoothTime = 0.2f;

        private Vector3 _velocity;

        private void LateUpdate()
        {
            if (_target == null)
            {
                return;
            }

            // 카메라의 Z값은 유지하고 XY만 타겟을 따라가도록 함 (2D 직교 카메라)
            Vector3 targetPosition = new Vector3(_target.position.x + _offset.x, _target.position.y + _offset.y, transform.position.z);
            transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref _velocity, _smoothTime);
        }
    }
}
