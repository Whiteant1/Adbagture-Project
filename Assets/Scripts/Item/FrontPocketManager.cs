using System;
using System.Collections.Generic;
using UnityEngine;
using Adbagture.Common;
using Adbagture.Player;

namespace Adbagture.Item
{
    public class FrontPocketManager : Singleton<FrontPocketManager>
    {
        [SerializeField] private int _capacity = 5;
        [SerializeField] private int _maxStackCount = 99;

        private readonly List<ItemStack> _stacks = new List<ItemStack>();

        public IReadOnlyList<ItemStack> Stacks => _stacks;

        public event Action OnFrontPocketChanged;

        // 스택 가능한 아이템을 앞주머니에 우선 채워 넣을지 판단할 때 씀(ItemPickup 참고)
        public bool HasAvailableStack(ItemData item)
        {
            if (!item.IsStackable)
            {
                return false;
            }

            foreach (ItemStack stack in _stacks)
            {
                if (stack.Item == item && stack.Count < _maxStackCount)
                {
                    return true;
                }
            }

            return false;
        }

        public bool AddItem(ItemData item)
        {
            if (item.IsStackable)
            {
                foreach (ItemStack stack in _stacks)
                {
                    if (stack.Item == item && stack.Count < _maxStackCount)
                    {
                        stack.Count++;
                        OnFrontPocketChanged?.Invoke();
                        return true;
                    }
                }
            }

            if (_stacks.Count >= _capacity)
            {
                return false;
            }

            _stacks.Add(new ItemStack(item, 1));
            OnFrontPocketChanged?.Invoke();
            return true;
        }

        // 숫자키(1~5)에 매핑된 슬롯을 사용. 소비/장착 등 구체적인 동작은 ItemData.Use(player)가 담당(현재는 훅만 있고 미구현)
        public void UseSlot(int index, PlayerController player)
        {
            if (index < 0 || index >= _stacks.Count)
            {
                return;
            }

            _stacks[index].Item.Use(player);
        }
    }
}
