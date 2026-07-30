using UnityEngine;
using Adbagture.Room;

namespace Adbagture.Player
{
    // 플레이어의 전투 스탯(공격력/공속/치명타)을 관리. "다음 방 한정" 버프 아이템들이
    // 모두 이 컴포넌트에 가산치를 더하고, RoomManager.OnRoomCleared가 발생하면 한 번에 초기화된다.
    public class PlayerCombatStats : MonoBehaviour
    {
        [SerializeField] private float _baseAttackPower = 5f;
        [SerializeField] private float _baseAttacksPerSecond = 1f;
        [SerializeField, Range(0f, 1f)] private float _baseCritChance = 0f;
        [SerializeField] private float _critDamageMultiplier = 2f;

        private float _attackPowerBonus;
        private float _attackSpeedBonus;
        private float _critChanceBonus;

        // ZipperTangle 등 공격속도 디버프가 적용하는 배율(PlayerStatusEffects가 매 프레임 갱신, 기본 1)
        public float AttackSpeedMultiplier { get; set; } = 1f;

        public float AttackPower => _baseAttackPower + _attackPowerBonus;
        public float AttacksPerSecond => Mathf.Max(0.01f, (_baseAttacksPerSecond + _attackSpeedBonus) * AttackSpeedMultiplier);
        public float CritChance => Mathf.Clamp01(_baseCritChance + _critChanceBonus);
        public float CritDamageMultiplier => _critDamageMultiplier;

        private void OnEnable()
        {
            RoomManager.Instance.OnRoomCleared += ClearRoomBuffs;
        }

        private void OnDisable()
        {
            if (RoomManager.Instance != null)
            {
                RoomManager.Instance.OnRoomCleared -= ClearRoomBuffs;
            }
        }

        // 다음 방 한정 버프 아이템(아령/책/노트북/가위)이 호출. 방 클리어 시 자동으로 초기화됨
        public void AddRoomBuff(float attackPower = 0f, float attackSpeed = 0f, float critChance = 0f)
        {
            _attackPowerBonus += attackPower;
            _attackSpeedBonus += attackSpeed;
            _critChanceBonus += critChance;

            Debug.Log($"다음 방 한정 버프 적용 (공격력 +{attackPower}, 공속 +{attackSpeed}, 치명타확률 +{critChance})");
        }

        // StatusEffectBarUI 등이 "다음 방 한정" 버프가 걸려있는지 폴링해 아이콘 표시 여부를 판단할 때 사용.
        public bool HasBuff(BuffType type)
        {
            return type switch
            {
                BuffType.AttackPower => _attackPowerBonus > 0f,
                BuffType.AttackSpeed => _attackSpeedBonus > 0f,
                BuffType.CritChance => _critChanceBonus > 0f,
                _ => false
            };
        }

        // 공격 시 치명타 여부를 굴려 실제로 적용할 피해량을 계산
        public float RollDamage()
        {
            bool isCritical = Random.value < CritChance;
            return isCritical ? AttackPower * _critDamageMultiplier : AttackPower;
        }

        private void ClearRoomBuffs()
        {
            _attackPowerBonus = 0f;
            _attackSpeedBonus = 0f;
            _critChanceBonus = 0f;
        }
    }
}
