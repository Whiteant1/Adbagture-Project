using UnityEngine;
using Adbagture.Player;

namespace Adbagture.Item
{
    [RequireComponent(typeof(Collider2D))]
    public class ItemPickupRadius : MonoBehaviour
    {
        private ItemPickup _itemPickup;

        private void Awake()
        {
            GetComponent<Collider2D>().isTrigger = true;
            _itemPickup = GetComponentInParent<ItemPickup>();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.TryGetComponent(out PlayerController player))
            {
                _itemPickup.TryPickup(player);
            }
        }
    }
}
