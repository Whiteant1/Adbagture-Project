using System;
using System.Collections.Generic;
using UnityEngine;
using Adbagture.Common;

namespace Adbagture.Item
{
    public class InventoryManager : Singleton<InventoryManager>
    {
        [SerializeField] private int _capacity = 32;
        [SerializeField] private int _maxStackCount = 99;

        private readonly List<InventoryStack> _stacks = new List<InventoryStack>();

        public IReadOnlyList<InventoryStack> Stacks => _stacks;

        public event Action OnInventoryChanged;

        public bool AddItem(ItemData item)
        {
            if (item.IsStackable)
            {
                foreach (InventoryStack stack in _stacks)
                {
                    if (stack.Item == item && stack.Count < _maxStackCount)
                    {
                        stack.Count++;
                        OnInventoryChanged?.Invoke();
                        return true;
                    }
                }
            }

            if (_stacks.Count >= _capacity)
            {
                return false;
            }

            _stacks.Add(new InventoryStack(item, 1));
            OnInventoryChanged?.Invoke();
            return true;
        }
    }
}
