using UnityEngine;

namespace Adbagture.Enemy
{
    [RequireComponent(typeof(Collider2D))]
    public class EnemyDummy : MonoBehaviour
    {
        [SerializeField] private float _maxHealth = 10f;

        private float _currentHealth;

        private void Awake()
        {
            _currentHealth = _maxHealth;
        }

        public void TakeDamage(float amount)
        {
            _currentHealth -= amount;
            Debug.Log($"{name}이(가) {amount} 피해를 받음 (남은 체력: {_currentHealth}/{_maxHealth})");

            if (_currentHealth <= 0f)
            {
                Die();
            }
        }

        private void Die()
        {
            Debug.Log($"{name} 처치됨");
            Destroy(gameObject);
        }
    }
}
