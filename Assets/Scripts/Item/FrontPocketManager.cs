using System;
using System.Collections.Generic;
using UnityEngine;
using Adbagture.Common;
using Adbagture.Player;

namespace Adbagture.Item
{
    public class FrontPocketManager : Singleton<FrontPocketManager>, IItemContainer
    {
        [SerializeField] private int _capacity = 5;
        [SerializeField] private int _maxStackCount = 99;

        // 고정 크기 배열 + null(빈 슬롯)로 관리 — CompartmentManager 참고
        private ItemStack[] _stacks;

        // 지퍼 엉킴(ZipperTangle) 상태이상이 걸려있는 동안 잠기는 슬롯 인덱스 집합(PlayerStatusEffects가 관리)
        private readonly HashSet<int> _lockedSlots = new HashSet<int>();

        public IReadOnlyList<ItemStack> Stacks => GetStacks();
        public int Capacity => GetStacks().Length;

        public event Action OnFrontPocketChanged;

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

        // 스택 가능한 아이템을 앞주머니에 우선 채워 넣을지 판단할 때 씀(ItemPickup 참고)
        public bool HasAvailableStack(ItemData item)
        {
            if (!item.IsStackable)
            {
                return false;
            }

            ItemStack[] stacks = GetStacks();
            for (int i = 0; i < stacks.Length; i++)
            {
                ItemStack stack = stacks[i];
                if (!_lockedSlots.Contains(i) && stack != null && stack.Item == item && stack.Count < _maxStackCount)
                {
                    return true;
                }
            }

            return false;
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
                        OnFrontPocketChanged?.Invoke();
                        return true;
                    }
                }
            }

            for (int i = 0; i < stacks.Length; i++)
            {
                if (!_lockedSlots.Contains(i) && stacks[i] == null)
                {
                    stacks[i] = new ItemStack(item, 1);
                    OnFrontPocketChanged?.Invoke();
                    return true;
                }
            }

            return false;
        }

        // Torn 상태이상이 확률 판정에 성공했을 때 호출 - 채워진 슬롯 중 하나를 무작위로 골라 1개 제거
        public bool RemoveRandomItem()
        {
            ItemStack[] stacks = GetStacks();
            List<int> occupiedIndices = new List<int>();

            for (int i = 0; i < stacks.Length; i++)
            {
                if (stacks[i] != null)
                {
                    occupiedIndices.Add(i);
                }
            }

            if (occupiedIndices.Count == 0)
            {
                return false;
            }

            int index = occupiedIndices[UnityEngine.Random.Range(0, occupiedIndices.Count)];
            stacks[index].Count--;

            if (stacks[index].Count <= 0)
            {
                stacks[index] = null;
            }

            OnFrontPocketChanged?.Invoke();
            return true;
        }

        public void SetSlot(int index, ItemStack stack)
        {
            if (_lockedSlots.Contains(index))
            {
                return;
            }

            GetStacks()[index] = stack;
            OnFrontPocketChanged?.Invoke();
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

            OnFrontPocketChanged?.Invoke();
        }

        public void UnlockAllSlots()
        {
            if (_lockedSlots.Count == 0)
            {
                return;
            }

            _lockedSlots.Clear();
            OnFrontPocketChanged?.Invoke();
        }

        // 숫자키(1~6)에 매핑된 슬롯을 사용. 효과 적용(ItemData.Use)은 아이템별 구현이 담당하고,
        // 적용에 성공했을 때만(예: 쿨타임 중인 아이템은 false 반환) 스택을 1개 소비 - 개수가 0이 되면
        // 슬롯을 비움(RemoveRandomItem과 동일한 관례). 실패하면 아이템을 낭비하지 않고 그대로 남겨둠.
        // 쿨타임형 아이템(IsConsumedOnUse == false, 축구공/시계/지우개)은 사용에 성공해도 소비되지 않고
        // 쿨타임만 돈 채 슬롯에 그대로 남음.
        public void UseSlot(int index, PlayerController player)
        {
            if (_lockedSlots.Contains(index))
            {
                return;
            }

            ItemStack[] stacks = GetStacks();

            if (index < 0 || index >= stacks.Length || stacks[index] == null)
            {
                return;
            }

            ItemStack stack = stacks[index];

            if (!stack.Item.Use(player))
            {
                return;
            }

            if (!stack.Item.IsConsumedOnUse)
            {
                OnFrontPocketChanged?.Invoke();
                return;
            }

            stack.Count--;
            if (stack.Count <= 0)
            {
                stacks[index] = null;
            }

            OnFrontPocketChanged?.Invoke();
        }
    }
}
