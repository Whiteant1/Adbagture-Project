using UnityEngine;
using Adbagture.Player;

namespace Adbagture.Item
{
    // 공격 속도를 영구히 증가시키는 아이템 (예: 가위)
    [CreateAssetMenu(fileName = "AttackSpeedBuffItemData", menuName = "Adbagture/Item/Attack Speed Buff Item Data")]
    public class AttackSpeedBuffItemData : ItemData
    {
        [SerializeField] private float _attackSpeedBonus = 0.1f;

        public override bool Use(PlayerController player)
        {
            base.Use(player);
            player.GetComponent<PlayerCombatStats>().AddPermanentAttackSpeed(_attackSpeedBonus);
            return true;
        }
    }
}
