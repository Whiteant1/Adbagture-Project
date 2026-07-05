using UnityEngine;
using Adbagture.Player;

namespace Adbagture.Item
{
    [RequireComponent(typeof(Collider2D))]
    [RequireComponent(typeof(SpriteRenderer))]
    public class ItemPickup : MonoBehaviour
    {
        [SerializeField] private ItemData _itemData;

        private void Awake()
        {
            GetComponent<Collider2D>().isTrigger = true;
            ApplyIcon();
        }

        public void Init(ItemData itemData)
        {
            _itemData = itemData;
            ApplyIcon();
        }

        private void ApplyIcon()
        {
            if (_itemData != null)
            {
                GetComponent<SpriteRenderer>().sprite = _itemData.ItemIcon;
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.TryGetComponent(out PlayerController _))
            {
                return;
            }

            if (InventoryManager.Instance.AddItem(_itemData))
            {
                Debug.Log($"{_itemData.name} 아이템 획득");
                Destroy(gameObject);
            }
        }
    }
}
