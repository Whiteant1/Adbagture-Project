using System;
using UnityEngine;
using Adbagture.Common;

namespace Adbagture.Player
{
    public class PlayerHealth : MonoBehaviour, IHealthProvider
    {
        [SerializeField] private float _maxHealth = 10f;

        private float _currentHealth;
        private bool _hasShield;
        private int _maxHealthBuffStackCount;

        public float CurrentHealth => _currentHealth;
        public float MaxHealth => _maxHealth;

        // StatusEffectBarUI가 보호막 아이콘 표시 여부를 폴링하는 데 사용
        public bool HasShield => _hasShield;

        // StatusEffectBarUI가 최대 체력 버프 아이콘의 누적 횟수(스택 카운트)를 폴링하는 데 사용
        public int MaxHealthBuffStackCount => _maxHealthBuffStackCount;

        // CompartmentManager/FrontPocketManager와 동일한 이벤트 구독 관례 - UI가 매 프레임 폴링하지 않고
        // 체력이 실제로 변할 때만 갱신하도록 함
        public event Action OnHealthChanged;

        // 체력이 0이 된 순간 한 번만 발행(게임오버 화면 등이 구독) - _isDead로 중복 발행 방지
        public event Action OnDied;

        private bool _isDead;

        private void Awake()
        {
            _currentHealth = _maxHealth;
        }

        public void TakeDamage(float amount)
        {
            if (_isDead)
            {
                return;
            }

            // 지우개(ShieldItemData)가 걸어둔 무효화 보호막 - 1회성으로 소모되고 이번 피해는 완전히 막음.
            if (_hasShield)
            {
                _hasShield = false;
                Debug.Log("보호막이 피해를 무효화함");
                return;
            }

            _currentHealth = Mathf.Max(0f, _currentHealth - amount);
            Debug.Log($"Player가 {amount} 피해를 받음 (남은 체력: {_currentHealth}/{_maxHealth})");
            OnHealthChanged?.Invoke();

            if (_currentHealth <= 0f)
            {
                _isDead = true;
                OnDied?.Invoke();
            }
        }

        public void Heal(float amount)
        {
            _currentHealth = Mathf.Min(_maxHealth, _currentHealth + amount);
            Debug.Log($"Player가 {amount} 체력을 회복함 (현재 체력: {_currentHealth}/{_maxHealth})");
            OnHealthChanged?.Invoke();
        }

        // 책(MaxHealthBuffItemData)이 호출 - 최대 체력을 영구히 늘리고, 현재 체력도 늘어난 만큼만 회복(풀회복 아님).
        public void AddMaxHealth(float amount)
        {
            _maxHealth += amount;
            _currentHealth = Mathf.Min(_maxHealth, _currentHealth + amount);
            _maxHealthBuffStackCount++;
            Debug.Log($"최대 체력 영구 증가 +{amount} (현재 {_currentHealth}/{_maxHealth}, {_maxHealthBuffStackCount}회 누적)");
            OnHealthChanged?.Invoke();
        }

        // 지우개(ShieldItemData)가 호출 - 다음 피해 1회를 완전히 무효화하는 보호막을 생성(이미 보호막이
        // 있으면 그대로 유지, 중복 적용으로 스택되지 않음).
        public void ActivateShield()
        {
            _hasShield = true;
            Debug.Log("보호막 생성됨(다음 피해 1회 무효화)");
        }
    }
}
