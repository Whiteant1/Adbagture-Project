using System;
using System.Collections.Generic;
using UnityEngine;
using Adbagture.Common;

namespace Adbagture.Item
{
    public class CompartmentManager : Singleton<CompartmentManager>
    {
        [SerializeField] private int _capacity = 32;
        [SerializeField] private int _maxStackCount = 99;

        private readonly List<ItemStack> _stacks = new List<ItemStack>();

        public IReadOnlyList<ItemStack> Stacks => _stacks;

        public event Action OnCompartmentChanged;

        public bool AddItem(ItemData item)
        {
            if (item.IsStackable)
            {
                foreach (ItemStack stack in _stacks)
                {
                    if (stack.Item == item && stack.Count < _maxStackCount)
                    {
                        stack.Count++;
                        OnCompartmentChanged?.Invoke();
                        return true;
                    }
                }
            }

            if (_stacks.Count >= _capacity)
            {
                return false;
            }

            _stacks.Add(new ItemStack(item, 1));
            OnCompartmentChanged?.Invoke();
            return true;
        }
    }
}
