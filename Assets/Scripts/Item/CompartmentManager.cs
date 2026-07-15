using System;
using System.Collections.Generic;
using UnityEngine;
using Adbagture.Common;

namespace Adbagture.Item
{
    public class CompartmentManager : Singleton<CompartmentManager>, IItemContainer
    {
        [SerializeField] private int _capacity = 32;
        [SerializeField] private int _maxStackCount = 99;

        // 고정 크기 배열 + null(빈 슬롯)로 관리 — 드래그 앤 드롭이 특정 인덱스(슬롯)를
        // 안정적으로 가리킬 수 있어야 해서(자리가 비어도 앞으로 당겨지지 않아야 함) List 대신 배열 사용
        private ItemStack[] _stacks;

        public IReadOnlyList<ItemStack> Stacks => _stacks;

        public event Action OnCompartmentChanged;

        protected override void Awake()
        {
            base.Awake();
            _stacks = new ItemStack[_capacity];
        }

        public bool AddItem(ItemData item)
        {
            if (item.IsStackable)
            {
                for (int i = 0; i < _stacks.Length; i++)
                {
                    if (_stacks[i] != null && _stacks[i].Item == item && _stacks[i].Count < _maxStackCount)
                    {
                        _stacks[i].Count++;
                        OnCompartmentChanged?.Invoke();
                        return true;
                    }
                }
            }

            for (int i = 0; i < _stacks.Length; i++)
            {
                if (_stacks[i] == null)
                {
                    _stacks[i] = new ItemStack(item, 1);
                    OnCompartmentChanged?.Invoke();
                    return true;
                }
            }

            return false;
        }

        public void SetSlot(int index, ItemStack stack)
        {
            _stacks[index] = stack;
            OnCompartmentChanged?.Invoke();
        }
    }
}
