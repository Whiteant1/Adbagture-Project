using UnityEngine;
using UnityEngine.Tilemaps;
using Adbagture.Player;

namespace Adbagture.Enemy
{
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(Collider2D))]
    public class EnemyProjectile : MonoBehaviour
    {
        [SerializeField] private float _moveSpeed = 8f;
        [SerializeField] private float _lifetime = 3f;
        [SerializeField] private float _damage = 1f;

        private Vector2 _direction = Vector2.right;

        private void Awake()
        {
            // 물리 충돌 대신 이동만 처리하므로 Kinematic으로 고정
            Rigidbody2D rigidbody2D = GetComponent<Rigidbody2D>();
            rigidbody2D.bodyType = RigidbodyType2D.Kinematic;

            Destroy(gameObject, _lifetime);
        }

        public void Init(Vector2 direction, float damage)
        {
            _direction = direction.sqrMagnitude > 0.0001f ? direction.normalized : Vector2.right;
            _damage = damage;
            transform.right = _direction;
        }

        private void Update()
        {
            transform.position += (Vector3)(_direction * (_moveSpeed * Time.deltaTime));
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.TryGetComponent(out PlayerHealth playerHealth))
            {
                playerHealth.TakeDamage(_damage);
                Destroy(gameObject);
                return;
            }

            // 벽(Tilemap)에 막히면 그대로 통과하지 않고 사라짐
            if (other.TryGetComponent(out TilemapCollider2D _))
            {
                Destroy(gameObject);
            }
        }
    }
}
