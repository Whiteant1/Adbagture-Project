# Unity Editor Manual Setup Checklist

## 공통 UI 규격 치트시트
기준 해상도 1920 × 1080 (Landscape, Full HD). Screen Space 요소는 px 단위, World Space 요소는 world unit 단위.

| 요소 | 타입 | 크기 (W×H) | 비고 |
|---|---|---|---|
| Canvas_ScreenSpace | Screen Space | 1920 × 1080 | Reference Resolution, Match 0.5 |
| UI_Inventory | Screen Space | 1720 × 700 | 하단 고정(가로 중앙, 양옆 50px 여백), 화면 아래→위 슬라이드. `InventoryUI` 연결 완료 |
| SlotGrid | Screen Space | 820 × 540 | UI_Inventory 중앙, Grid Layout Group |
| InventorySlot | Screen Space | 120 × 120 | 8×4 = 32칸, Spacing 20×20 |
| InventorySlot/CountText | Screen Space | 60 × 30 | 슬롯 우하단 정렬, 아이템 개수 표시 |

## 아이템 개수 표시 (스택, 최대 99개)
- [ ] `Assets/Prefabs/Prefab_InventorySlot.prefab` 열기
- [ ] 자식으로 `CountText` GameObject 생성, `TextMeshPro - Text (UI)` 컴포넌트 추가 (프로젝트에 TMP Essentials가 아직 임포트되어 있지 않다면, 처음 추가할 때 뜨는 "Import TMP Essentials" 팝업에서 임포트)
  - [ ] `RectTransform`: Anchor/Pivot `(1, 0)` (우하단 정렬), `Width 60`, `Height 30`, `Anchored Position (-8, 4)` 정도로 여백
  - [ ] `Font Size` 24~28, `Alignment` 우측 하단, `Color` 흰색 (배경과 대비되게 Outline 설정 권장)
- [ ] `Prefab_InventorySlot`의 `InventorySlotUI` 컴포넌트에서 `Count Text` 필드에 `CountText`의 `TextMeshProUGUI` 할당
- [ ] `InventoryManager` 컴포넌트의 `Max Stack Count` 필드가 99인지 확인 (기본값 99)
- [ ] Play 모드에서 같은 아이템을 여러 번 주웠을 때 슬롯에 개수(2, 3...)가 표시되고, 99개가 차면 새 슬롯에 쌓이는지 확인
