using System.Collections.Generic;
using UnityEngine;
using Adbagture.Item;

namespace Adbagture.UI
{
    public class CompartmentGridUI : MonoBehaviour
    {
        [SerializeField] private ItemSlotUI _slotPrefab;
        [SerializeField] private Transform _slotParent;
        [SerializeField] private int _columns = 6;
        [SerializeField] private int _rows = 4;

        private ItemSlotUI[] _slots;

        public IReadOnlyList<ItemSlotUI> Slots => _slots;

        private void Awake()
        {
            int slotCount = _columns * _rows;
            _slots = new ItemSlotUI[slotCount];

            for (int i = 0; i < slotCount; i++)
            {
                _slots[i] = Instantiate(_slotPrefab, _slotParent);
                _slots[i].Init(CompartmentManager.Instance, i);
            }
        }

        private void OnEnable()
        {
            CompartmentManager.Instance.OnCompartmentChanged += Refresh;
            Refresh();
        }

        private void OnDisable()
        {
            // 씬 종료/플레이 모드 정지 시 CompartmentManager가 먼저 파괴되어 있을 수 있으므로 null 체크 후 해제
            if (CompartmentManager.Instance != null)
            {
                CompartmentManager.Instance.OnCompartmentChanged -= Refresh;
            }
        }

        private void Refresh()
        {
            IReadOnlyList<ItemStack> stacks = CompartmentManager.Instance.Stacks;

            for (int i = 0; i < _slots.Length; i++)
            {
                ItemStack stack = stacks[i];

                if (stack != null)
                {
                    _slots[i].SetItem(stack.Item, stack.Count);
                }
                else
                {
                    _slots[i].Clear();
                }

                _slots[i].SetLocked(CompartmentManager.Instance.IsSlotLocked(i));
            }
        }
    }
}
