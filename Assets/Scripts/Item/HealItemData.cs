using UnityEngine;
using Adbagture.Player;

namespace Adbagture.Item
{
    // 즉시 체력을 회복시키는 아이템 (예: 빨간 물통)
    [CreateAssetMenu(fileName = "HealItemData", menuName = "Adbagture/Item/Heal Item Data")]
    public class HealItemData : ItemData
    {
        [SerializeField] private float _healAmount = 5f;

        public override bool Use(PlayerController player)
        {
            base.Use(player);
            player.GetComponent<PlayerHealth>().Heal(_healAmount);
            return true;
        }
    }
}
