using UnityEngine;
using Adbagture.Common;

namespace Adbagture.Item
{
    public class ItemManager : Singleton<ItemManager>
    {
        [SerializeField] private ItemPickup _itemPickupPrefab;

        public ItemPickup SpawnItemPickup(ItemData itemData, Vector3 position)
        {
            ItemPickup pickup = Instantiate(_itemPickupPrefab, position, Quaternion.identity);
            pickup.Init(itemData);
            return pickup;
        }
    }
}
