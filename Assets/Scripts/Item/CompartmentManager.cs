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

        public IReadOnlyList<ItemStack> Stacks => GetStacks();
        public int Capacity => GetStacks().Length;

        public event Action OnCompartmentChanged;

        // Awake 실행 순서가 보장되지 않아(Singleton.Instance와 동일한 문제) 다른 오브젝트가 Awake보다
        // 먼저 Instance를 통해 이 컴포넌트를 참조할 수 있음 — Awake에서 초기화하지 않고 처음 필요할 때 생성
        private ItemStack[] GetStacks()
        {
            if (_stacks == null)
            {
                _stacks = new ItemStack[_capacity];
            }

            return _stacks;
        }

        public bool AddItem(ItemData item)
        {
            ItemStack[] stacks = GetStacks();

            if (item.IsStackable)
            {
                for (int i = 0; i < stacks.Length; i++)
                {
                    if (stacks[i] != null && stacks[i].Item == item && stacks[i].Count < _maxStackCount)
                    {
                        stacks[i].Count++;
                        OnCompartmentChanged?.Invoke();
                        return true;
                    }
                }
            }

            for (int i = 0; i < stacks.Length; i++)
            {
                if (stacks[i] == null)
                {
                    stacks[i] = new ItemStack(item, 1);
                    OnCompartmentChanged?.Invoke();
                    return true;
                }
            }

            return false;
        }

        public void SetSlot(int index, ItemStack stack)
        {
            GetStacks()[index] = stack;
            OnCompartmentChanged?.Invoke();
        }

        // 메인 인벤토리는 더 이상 지퍼 엉킴(ZipperTangle)의 대상이 아님(FrontPocketManager 참고) - 항상 잠기지 않은 것으로 취급.
        public bool IsSlotLocked(int index)
        {
            return false;
        }
    }
}
