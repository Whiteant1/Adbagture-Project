using UnityEngine;
using Adbagture.Player;

namespace Adbagture.Item
{
    // 다음 방 한정으로 공격 속도를 증가시키는 아이템 (예: 책, 노트북 — 값 차이로 재사용)
    [CreateAssetMenu(fileName = "AttackSpeedBuffItemData", menuName = "Adbagture/Item/Attack Speed Buff Item Data")]
    public class AttackSpeedBuffItemData : ItemData
    {
        [SerializeField] private float _attackSpeedBonus = 0.5f;

        public override void Use(PlayerController player)
        {
            base.Use(player);
            player.GetComponent<PlayerCombatStats>().AddRoomBuff(attackSpeed: _attackSpeedBonus);
        }
    }
}
