using UnityEngine;
using Adbagture.Player;

namespace Adbagture.Item
{
    // 공격력을 영구히 증가시키는 아이템 (예: 분필)
    [CreateAssetMenu(fileName = "AttackPowerBuffItemData", menuName = "Adbagture/Item/Attack Power Buff Item Data")]
    public class AttackPowerBuffItemData : ItemData
    {
        [SerializeField] private float _attackPowerBonus = 1f;

        public override bool Use(PlayerController player)
        {
            base.Use(player);
            player.GetComponent<PlayerCombatStats>().AddPermanentAttackPower(_attackPowerBonus);
            return true;
        }
    }
}
