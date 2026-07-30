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
        [SerializeField, Tooltip("비워두면 스프라이트 고정, 값이 있으면 생성 시 이 중 하나를 무작위로 선택해 표시")]
        private Sprite[] _randomSprites;
        [SerializeField, Tooltip("적중 시 플레이어에게 상태이상을 걸지 여부 - 몬스터마다 다른 상태이상이 필요하면(예: 분필=Dirty) 전용 투사체 프리팹의 이 필드만 채우면 됨")]
        private bool _appliesStatusEffect;
        [SerializeField, Tooltip("_appliesStatusEffect가 켜져 있을 때 적중 시 거는 상태이상 종류")]
        private StatusEffectType _statusEffectOnHit;

        private Vector2 _direction = Vector2.right;

        private void Awake()
        {
            // 물리 충돌 대신 이동만 처리하므로 Kinematic으로 고정
            Rigidbody2D rigidbody2D = GetComponent<Rigidbody2D>();
            rigidbody2D.bodyType = RigidbodyType2D.Kinematic;

            if (_randomSprites != null && _randomSprites.Length > 0)
            {
                SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
                spriteRenderer.sprite = _randomSprites[Random.Range(0, _randomSprites.Length)];
            }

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

                if (_appliesStatusEffect)
                {
                    playerHealth.GetComponent<PlayerStatusEffects>()?.ApplyStatusEffect(_statusEffectOnHit);
                }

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
