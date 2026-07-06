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
            // 씬 종료/플레이 모드 정지 시 InventoryManager가 먼저 파괴되어 있을 수 있으므로 null 체크 후 해제
            if (InventoryManager.Instance != null)
            {
                InventoryManager.Instance.OnInventoryChanged -= Refresh;
            }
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
