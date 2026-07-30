using UnityEngine;
using Adbagture.Player;

namespace Adbagture.Item
{
    // 최대 체력을 영구히 증가시키는 아이템 (예: 책)
    [CreateAssetMenu(fileName = "MaxHealthBuffItemData", menuName = "Adbagture/Item/Max Health Buff Item Data")]
    public class MaxHealthBuffItemData : ItemData
    {
        [SerializeField] private float _maxHealthBonus = 5f;

        public override bool Use(PlayerController player)
        {
            base.Use(player);
            player.GetComponent<PlayerHealth>().AddMaxHealth(_maxHealthBonus);
            return true;
        }
    }
}
