using System.Collections.Generic;
using UnityEngine;
using Adbagture.Item;

namespace Adbagture.UI
{
    public class InventoryGridUI : MonoBehaviour
    {
        [SerializeField] private InventorySlotUI _slotPrefab;
        [SerializeField] private Transform _slotParent;
        [SerializeField] private int _columns = 6;
        [SerializeField] private int _rows = 4;

        private InventorySlotUI[] _slots;

        public IReadOnlyList<InventorySlotUI> Slots => _slots;

        private void Awake()
        {
            int slotCount = _columns * _rows;
            _slots = new InventorySlotUI[slotCount];

            for (int i = 0; i < slotCount; i++)
            {
                _slots[i] = Instantiate(_slotPrefab, _slotParent);
            }
        }

        private void OnEnable()
        {
            InventoryManager.Instance.OnInventoryChanged += Refresh;
            Refresh();
        }

        private void OnDisable()
        {
            InventoryManager.Instance.OnInventoryChanged -= Refresh;
        }

        private void Refresh()
        {
            IReadOnlyList<InventoryStack> stacks = InventoryManager.Instance.Stacks;

            for (int i = 0; i < _slots.Length; i++)
            {
                if (i < stacks.Count)
                {
                    _slots[i].SetItem(stacks[i].Item.ItemIcon, stacks[i].Count);
                }
                else
                {
                    _slots[i].Clear();
                }
            }
        }
    }
}
