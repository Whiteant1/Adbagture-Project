using UnityEngine;
using Adbagture.Player;

namespace Adbagture.Item
{
    // 다음 방 한정으로 치명타 발생 확률을 증가시키는 아이템 (예: 가위)
    [CreateAssetMenu(fileName = "CritChanceBuffItemData", menuName = "Adbagture/Item/Crit Chance Buff Item Data")]
    public class CritChanceBuffItemData : ItemData
    {
        [SerializeField, Range(0f, 1f)] private float _critChanceBonus = 0.2f;

        public override void Use(PlayerController player)
        {
            base.Use(player);
            player.GetComponent<PlayerCombatStats>().AddRoomBuff(critChance: _critChanceBonus);
        }
    }
}
