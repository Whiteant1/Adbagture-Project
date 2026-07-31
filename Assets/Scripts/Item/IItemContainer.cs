using System.Collections.Generic;

namespace Adbagture.Item
{
    // Compartment/FrontPocket처럼 고정 슬롯 배열로 아이템을 보관하는 컨테이너가 공통으로 구현.
    // 드래그 앤 드롭(ItemSlotUI)이 어느 컨테이너 소속이든 동일한 방식으로 슬롯을 옮길 수 있게 함
    public interface IItemContainer
    {
        IReadOnlyList<ItemStack> Stacks { get; }

        // index 위치의 슬롯을 stack으로 덮어씀(비우려면 null 전달)
        void SetSlot(int index, ItemStack stack);

        // 지퍼 엉킴(ZipperTangle) 상태이상 등으로 잠겨서 넣거나 뺄 수 없는 슬롯인지 여부.
        // 잠금 개념이 없는 컨테이너(현재 CompartmentManager)는 항상 false를 반환하면 됨.
        bool IsSlotLocked(int index);
    }
}
