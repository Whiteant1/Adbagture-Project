using UnityEngine;
using Adbagture.Common;
using Adbagture.UI;

namespace Adbagture.Player
{
    public class PlayerHealth : MonoBehaviour, IHealthProvider
    {
        [SerializeField] private float _maxHealth = 10f;
        [SerializeField] private HealthBarUI _healthBarPrefab;
        [SerializeField] private Transform _worldSpaceCanvas;
        [SerializeField] private Vector3 _healthBarOffset = new Vector3(0f, 1f, 0f);

        private float _currentHealth;

        public float CurrentHealth => _currentHealth;
        public float MaxHealth => _maxHealth;

        private void Awake()
        {
            _currentHealth = _maxHealth;
        }

        private void Start()
        {
            HealthBarUI.Create(_healthBarPrefab, _worldSpaceCanvas, transform, this, _healthBarOffset);
        }

        public void TakeDamage(float amount)
        {
            _currentHealth = Mathf.Max(0f, _currentHealth - amount);
            Debug.Log($"Player가 {amount} 피해를 받음 (남은 체력: {_currentHealth}/{_maxHealth})");
        }

        public void Heal(float amount)
        {
            _currentHealth = Mathf.Min(_maxHealth, _currentHealth + amount);
            Debug.Log($"Player가 {amount} 체력을 회복함 (현재 체력: {_currentHealth}/{_maxHealth})");
        }
    }
}
