using UnityEngine;
using Adbagture.Player;

namespace Adbagture.Item
{
    // 다음 방 한정으로 공격력을 증가시키는 아이템 (예: 아령)
    [CreateAssetMenu(fileName = "AttackPowerBuffItemData", menuName = "Adbagture/Item/Attack Power Buff Item Data")]
    public class AttackPowerBuffItemData : ItemData
    {
        [SerializeField] private float _attackPowerBonus = 2f;

        public override void Use(PlayerController player)
        {
            base.Use(player);
            player.GetComponent<PlayerCombatStats>().AddRoomBuff(attackPower: _attackPowerBonus);
        }
    }
}
