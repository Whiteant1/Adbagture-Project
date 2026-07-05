# Unity Editor Manual Setup Checklist

## 공통 UI 규격 치트시트
기준 해상도 1920 × 1080 (Landscape, Full HD). Screen Space 요소는 px 단위, World Space 요소는 world unit 단위.

| 요소 | 타입 | 크기 (W×H) | 비고 |
|---|---|---|---|
| Canvas_ScreenSpace | Screen Space | 1920 × 1080 | Reference Resolution, Match 0.5 |
| UI_Inventory | Screen Space | 1820 × 700 | 하단 고정(가로 중앙, 양옆 50px 여백), 화면 아래→위 슬라이드. `InventoryUI` 연결 완료 |
| SlotGrid | Screen Space | 820 × 540 | UI_Inventory 중앙, Grid Layout Group |
| InventorySlot | Screen Space | 120 × 120 | 6×4 = 24칸, Spacing 20×20 |

## 인벤토리 슬롯 그리드 설정 (가로 6칸 × 세로 4칸, 총 24칸)
현재 `Canvas_ScreenSpace`(1920×1080 기준) 하위에 `UI_Inventory` 패널까지는 만들어져 있고 정상 동작 확인됨. 아래는 그 안에 슬롯 그리드를 추가하는 작업.

- [ ] `Assets/Prefabs/InventorySlot.prefab` 제작
  - [ ] 빈 GameObject 생성, 이름 `InventorySlot`, `RectTransform Width/Height: 120 x 120`
  - [ ] 배경용 `Image` 컴포넌트 추가 (슬롯 테두리/배경, Color 임시 지정 가능)
  - [ ] 자식으로 `Icon` GameObject 생성 후 `Image` 컴포넌트 추가 (아이템 아이콘 표시용)
  - [ ] `InventorySlot`에 `InventorySlotUI` 컴포넌트(`Assets/Scripts/UI/InventorySlotUI.cs`) 추가, `Icon Image` 필드에 `Icon`의 `Image` 할당
  - [ ] 완성 후 `Assets/Prefabs/` 폴더로 드래그해 프리팹화하고 씬에 남은 인스턴스는 삭제 (프리팹 애셋만 유지)
- [ ] `UI_Inventory` 하위에 빈 GameObject 생성, 이름 `SlotGrid`
  - [ ] `RectTransform`: Anchor/Pivot `(0.5, 0.5)` (패널 중앙 정렬), `Width 820`, `Height 540`, `Anchored Position (0, 0)`
  - [ ] `Grid Layout Group` 컴포넌트 추가: `Cell Size (120, 120)`, `Spacing (20, 20)`, `Constraint: Fixed Column Count`, `Constraint Count: 6`
  - [ ] `InventoryGridUI` 컴포넌트(`Assets/Scripts/UI/InventoryGridUI.cs`) 추가
    - [ ] `Slot Prefab` 필드에 `Assets/Prefabs/InventorySlot.prefab` 할당
    - [ ] `Slot Parent` 필드에 `SlotGrid`(자기 자신의 Transform) 할당
    - [ ] `Columns: 6`, `Rows: 4` 기본값 확인
- [ ] Play 모드에서 인벤토리를 열었을 때 6×4 = 24칸의 빈 슬롯이 격자로 배치되어 보이는지 확인 (아이템 아이콘 연동은 추후 결정)
- [ ] 참고: `Canvas_ScreenSpace` 바로 아래에 컴포넌트 없는 빈 `UI_Inventory`라는 이름의 오브젝트가 하나 더 있음 (실제 패널과는 별개). 의도한 것이 아니라면 정리 필요.
