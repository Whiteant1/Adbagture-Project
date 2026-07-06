using System.Collections.Generic;
using UnityEngine;

namespace Adbagture.Player
{
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(Collider2D))]
    public class SwordProjectile : MonoBehaviour
    {
        [SerializeField] private float _moveSpeed = 12f;
        [SerializeField] private float _lifetime = 2f;
        [SerializeField] private float _damage = 5f;

        private Vector2 _direction = Vector2.right;
        // 관통 후에도 같은 적을 다시 맞추지 않도록 이미 피해를 준 적을 기록
        private readonly HashSet<Adbagture.Enemy.Enemy> _hitEnemies = new HashSet<Adbagture.Enemy.Enemy>();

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
            if (!other.TryGetComponent(out Adbagture.Enemy.Enemy enemy))
            {
                return;
            }

            if (!_hitEnemies.Add(enemy))
            {
                return;
            }

            enemy.TakeDamage(_damage);
        }
    }
}
