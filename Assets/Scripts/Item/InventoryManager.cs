using System;
using System.Collections.Generic;
using UnityEngine;
using Adbagture.Common;

namespace Adbagture.Item
{
    public class InventoryManager : Singleton<InventoryManager>
    {
        [SerializeField] private int _capacity = 32;

        private readonly List<ItemData> _items = new List<ItemData>();

        public IReadOnlyList<ItemData> Items => _items;

        public event Action OnInventoryChanged;

        public bool AddItem(ItemData item)
        {
            if (_items.Count >= _capacity)
            {
                return false;
            }

            _items.Add(item);
            OnInventoryChanged?.Invoke();
            return true;
        }
    }
}
