# Unity Editor Manual Setup Checklist

## 공통 UI 규격 치트시트
기준 해상도 1080 × 1920 (Portrait). Screen Space 요소는 px 단위, World Space 요소는 world unit 단위.

| 요소 | 타입 | 크기 (W×H) | 비고 |
|---|---|---|---|
| InventoryPanel | Screen Space | 1080 × 1300 | 하단 고정, 화면 아래에서 위로 슬라이드 |

## 인벤토리 UI (슬라이드 패널) 설정
- [ ] `InputSystem_Actions` 애셋에서 `Player/Inventory` 액션이 정상 생성되었는지 확인 (코드에서 이미 `<Keyboard>/e` 바인딩 추가함, 별도 작업 불요)
- [ ] `GameScene`에 Screen Space 메인 UI용 Canvas가 없다면 새로 생성: 이름 `Canvas_screenSpace`
  - [ ] `Render Mode` → `Screen Space - Camera`, `Render Camera` → `Main Camera`
  - [ ] `Canvas Scaler` → `UI Scale Mode: Scale With Screen Size`, `Reference Resolution: 1080 x 1920`, `Match: 0.5`
  - [ ] 씬에 이미 있는 `EventSystem`을 재사용 (새로 만들지 않기)
- [ ] `Canvas_screenSpace` 하위에 빈 GameObject 생성, 이름 `InventoryPanel`
  - [ ] `RectTransform`: Anchor Min `(0, 0)`, Anchor Max `(1, 0)`, Pivot `(0.5, 0)`
  - [ ] `Height: 1300`, `Anchored Position: (0, 0)` (열렸을 때 위치 = 화면 하단에 딱 붙은 상태)
  - [ ] `Image` 컴포넌트 추가 (패널 배경, Color 아무 값이나 임시 지정 가능)
- [ ] `InventoryPanel`에 `InventoryUI` 컴포넌트(`Assets/Scripts/UI/InventoryUI.cs`) 추가
  - [ ] `Panel Rect Transform` 필드에 자기 자신(`InventoryPanel`의 RectTransform) 할당
  - [ ] `Toggle Action` 필드에 `InputSystem_Actions` 애셋 → `Player` 맵 → `Inventory` 액션 할당
  - [ ] `Slide Duration` 기본값 0.25초로 충분한지 확인, 원하는 속도로 조정 가능
- [ ] Play 모드에서 E 키를 짧게 눌렀을 때 `InventoryPanel`이 화면 아래에서 위로 슬라이드해 올라오고, 다시 누르면 아래로 슬라이드해 사라지는지 확인
  - [ ] 참고: `Interact` 액션(E 길게 누르기)과 `Inventory` 액션(E 짧게 누르기)이 같은 키를 공유하므로, 짧게 눌렀을 때만 인벤토리가 토글되는지 확인
