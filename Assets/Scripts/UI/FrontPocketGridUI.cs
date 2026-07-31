using System.Collections.Generic;
using UnityEngine;
using Adbagture.Item;

namespace Adbagture.UI
{
    public class FrontPocketGridUI : MonoBehaviour
    {
        [SerializeField] private ItemSlotUI _slotPrefab;
        [SerializeField] private Transform _slotParent;
        [SerializeField] private int _slotCount = 5;

        private ItemSlotUI[] _slots;

        public IReadOnlyList<ItemSlotUI> Slots => _slots;

        private void Awake()
        {
            _slots = new ItemSlotUI[_slotCount];

            for (int i = 0; i < _slotCount; i++)
            {
                _slots[i] = Instantiate(_slotPrefab, _slotParent);
                _slots[i].Init(FrontPocketManager.Instance, i);
            }
        }

        private void OnEnable()
        {
            FrontPocketManager.Instance.OnFrontPocketChanged += Refresh;
            Refresh();
        }

        private void OnDisable()
        {
            // 씬 종료/플레이 모드 정지 시 FrontPocketManager가 먼저 파괴되어 있을 수 있으므로 null 체크 후 해제
            if (FrontPocketManager.Instance != null)
            {
                FrontPocketManager.Instance.OnFrontPocketChanged -= Refresh;
            }
        }

        private void Refresh()
        {
            IReadOnlyList<ItemStack> stacks = FrontPocketManager.Instance.Stacks;

            for (int i = 0; i < _slots.Length; i++)
            {
                // FrontPocketGridUI._slotCount와 FrontPocketManager._capacity는 인스펙터에서 각자 설정되므로
                // 값이 어긋나면(예: UI 슬롯 수 > 매니저 용량) 범위를 벗어날 수 있어 안전하게 처리
                ItemStack stack = i < stacks.Count ? stacks[i] : null;

                if (stack != null)
                {
                    _slots[i].SetItem(stack.Item, stack.Count);
                }
                else
                {
                    _slots[i].Clear();
                }

                _slots[i].SetLocked(FrontPocketManager.Instance.IsSlotLocked(i));
            }
        }
    }
}
