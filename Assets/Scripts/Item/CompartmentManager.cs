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

        // 지퍼 엉킴(ZipperTangle) 상태이상이 걸려있는 동안 잠기는 슬롯 인덱스 집합(PlayerStatusEffects가 관리)
        private readonly HashSet<int> _lockedSlots = new HashSet<int>();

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
                    if (!_lockedSlots.Contains(i) && stacks[i] != null && stacks[i].Item == item && stacks[i].Count < _maxStackCount)
                    {
                        stacks[i].Count++;
                        OnCompartmentChanged?.Invoke();
                        return true;
                    }
                }
            }

            for (int i = 0; i < stacks.Length; i++)
            {
                if (!_lockedSlots.Contains(i) && stacks[i] == null)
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
            if (_lockedSlots.Contains(index))
            {
                return;
            }

            GetStacks()[index] = stack;
            OnCompartmentChanged?.Invoke();
        }

        public bool IsSlotLocked(int index)
        {
            return _lockedSlots.Contains(index);
        }

        // 지퍼 엉킴(ZipperTangle) 상태이상 적용 시 PlayerStatusEffects가 호출 - 비어있는지와 무관하게
        // count개의 서로 다른 슬롯을 무작위로 잠금(이미 아이템이 있는 슬롯이 잠기면 그 아이템도 꺼낼 수 없게 됨).
        public void LockRandomSlots(int count)
        {
            int capacity = Capacity;
            count = Mathf.Clamp(count, 0, capacity);

            List<int> candidates = new List<int>();
            for (int i = 0; i < capacity; i++)
            {
                candidates.Add(i);
            }

            for (int i = 0; i < count; i++)
            {
                int pickIndex = UnityEngine.Random.Range(0, candidates.Count);
                _lockedSlots.Add(candidates[pickIndex]);
                candidates.RemoveAt(pickIndex);
            }

            OnCompartmentChanged?.Invoke();
        }

        public void UnlockAllSlots()
        {
            if (_lockedSlots.Count == 0)
            {
                return;
            }

            _lockedSlots.Clear();
            OnCompartmentChanged?.Invoke();
        }
    }
}
