using UnityEngine;

namespace Adbagture.Player
{
    // 플레이어의 전투 스탯(공격력/공속/치명타)을 관리. 가위/분필 같은 영구 버프 아이템이 이 컴포넌트에
    // 영구 가산치를 더함(다음 방 한정으로 초기화되던 예전 방식과 달리 방을 나가도 유지됨).
    public class PlayerCombatStats : MonoBehaviour
    {
        [SerializeField] private float _baseAttackPower = 5f;
        [SerializeField] private float _baseAttacksPerSecond = 1f;
        [SerializeField, Range(0f, 1f)] private float _baseCritChance = 0f;
        [SerializeField] private float _critDamageMultiplier = 2f;

        private float _permanentAttackPowerBonus;
        private float _permanentAttackSpeedBonus;
        private int _attackPowerStackCount;
        private int _attackSpeedStackCount;

        // ZipperTangle 등 공격속도 디버프가 적용하는 배율(PlayerStatusEffects가 매 프레임 갱신, 기본 1)
        public float AttackSpeedMultiplier { get; set; } = 1f;

        public float AttackPower => _baseAttackPower + _permanentAttackPowerBonus;
        public float AttacksPerSecond => Mathf.Max(0.01f, (_baseAttacksPerSecond + _permanentAttackSpeedBonus) * AttackSpeedMultiplier);
        public float CritChance => Mathf.Clamp01(_baseCritChance);
        public float CritDamageMultiplier => _critDamageMultiplier;

        // 분필(AttackPowerBuffItemData)이 호출 - 영구 적용, 방을 나가도 초기화되지 않음.
        public void AddPermanentAttackPower(float amount)
        {
            _permanentAttackPowerBonus += amount;
            _attackPowerStackCount++;
            Debug.Log($"공격력 영구 증가 +{amount} (총 {_permanentAttackPowerBonus}, {_attackPowerStackCount}회 누적)");
        }

        // 가위(AttackSpeedBuffItemData)가 호출 - 영구 적용, 방을 나가도 초기화되지 않음.
        public void AddPermanentAttackSpeed(float amount)
        {
            _permanentAttackSpeedBonus += amount;
            _attackSpeedStackCount++;
            Debug.Log($"공격속도 영구 증가 +{amount} (총 {_permanentAttackSpeedBonus}, {_attackSpeedStackCount}회 누적)");
        }

        // StatusEffectBarUI가 영구 버프를 얻었는지 폴링해 아이콘 표시 여부를 판단할 때 사용.
        public bool HasBuff(BuffType type)
        {
            return GetBuffStackCount(type) > 0;
        }

        // StatusEffectBarUI가 아이콘에 표시할 누적 횟수(스택 카운트)를 폴링할 때 사용.
        public int GetBuffStackCount(BuffType type)
        {
            return type switch
            {
                BuffType.AttackPower => _attackPowerStackCount,
                BuffType.AttackSpeed => _attackSpeedStackCount,
                _ => 0
            };
        }

        // 공격 시 치명타 여부를 굴려 실제로 적용할 피해량을 계산
        public float RollDamage()
        {
            bool isCritical = Random.value < CritChance;
            return isCritical ? AttackPower * _critDamageMultiplier : AttackPower;
        }
    }
}
