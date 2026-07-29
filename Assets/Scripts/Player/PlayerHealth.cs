using System;
using UnityEngine;
using Adbagture.Common;

namespace Adbagture.Player
{
    public class PlayerHealth : MonoBehaviour, IHealthProvider
    {
        [SerializeField] private float _maxHealth = 10f;

        private float _currentHealth;

        public float CurrentHealth => _currentHealth;
        public float MaxHealth => _maxHealth;

        // CompartmentManager/FrontPocketManager와 동일한 이벤트 구독 관례 - UI가 매 프레임 폴링하지 않고
        // 체력이 실제로 변할 때만 갱신하도록 함
        public event Action OnHealthChanged;

        private void Awake()
        {
            _currentHealth = _maxHealth;
        }

        public void TakeDamage(float amount)
        {
            _currentHealth = Mathf.Max(0f, _currentHealth - amount);
            Debug.Log($"Player가 {amount} 피해를 받음 (남은 체력: {_currentHealth}/{_maxHealth})");
            OnHealthChanged?.Invoke();
        }

        public void Heal(float amount)
        {
            _currentHealth = Mathf.Min(_maxHealth, _currentHealth + amount);
            Debug.Log($"Player가 {amount} 체력을 회복함 (현재 체력: {_currentHealth}/{_maxHealth})");
            OnHealthChanged?.Invoke();
        }
    }
}
