# Unity Editor Manual Setup Checklist

## 공통 UI 규격 치트시트
기준 해상도 1920 × 1080 (Landscape, Full HD). Screen Space 요소는 px 단위, World Space 요소는 world unit 단위.

| 요소 | 타입 | 크기 (W×H) | 비고 |
|---|---|---|---|
| Canvas_ScreenSpace | Screen Space | 1920 × 1080 | Reference Resolution, Match 0.5 |
| UI_Inventory | Screen Space | 1720 × 700 | 하단 고정(가로 중앙, 양옆 50px 여백), 화면 아래→위 슬라이드. `InventoryUI` 연결 완료 |
| SlotGrid | Screen Space | 820 × 540 | UI_Inventory 중앙, Grid Layout Group |
| InventorySlot | Screen Space | 120 × 120 | 8×4 = 32칸, Spacing 20×20 |

## 인벤토리 닫힘 시 첫 줄 슬롯 살짝 보이기
- [x] `InventoryUI` 컴포넌트에 `Closed Peek Height` 필드 추가됨 (기본값 200 = 맨 윗줄 슬롯 + 상단 여백이 보이는 높이). 현재 그리드 규격(슬롯 120, 상단 여백 약 80) 기준으로 계산된 값이므로, 슬롯 크기/여백을 바꾸면 이 값도 같이 조정
- [x] `UI_Inventory`의 `Anchored Position`을 에디터에서 미리 `(0, -500)`으로 내려둠 (에디터 화면에서 패널이 게임 뷰를 안 가리게 하기 위함). **주의**: 이제 이 값이 코드가 읽는 '닫힘' 기준 위치이므로, 패널 높이나 `Closed Peek Height`를 바꾸면 이 위치도 다시 계산해서 맞춰야 함 (열림 위치 = 이 값 + (패널 높이 − Peek Height))
- [ ] Play 모드에서 인벤토리를 닫았을 때 맨 윗줄 슬롯이 화면 아래쪽에 살짝 걸쳐 보이고, 열었을 때 패널이 화면 하단에 딱 맞게(y=0) 올라오는지 확인

## 아이템 획득 → 인벤토리 연동 (InventoryManager)
- [ ] `GameScene`에 빈 GameObject 생성, 이름 `InventoryManager`
  - [ ] `InventoryManager` 컴포넌트(`Assets/Scripts/Item/InventoryManager.cs`) 추가
  - [ ] `Capacity` 필드가 `SlotGrid`의 총 슬롯 수(현재 8×4=32)와 일치하는지 확인. 다르면 표시가 안 되는 아이템이 생기니 반드시 맞출 것
- [ ] `SlotGrid`(`InventoryGridUI` 컴포넌트가 붙은 오브젝트)가 씬에 `InventoryManager`보다 먼저 비활성화되지 않는지 확인 (둘 다 씬 시작 시 활성 상태여야 `OnEnable` 구독이 정상 동작)
- [ ] Play 모드에서 `EnemyDummy`를 처치해 검 아이템을 드롭시킨 뒤, Player가 주우면 `InventoryPanel`을 열었을 때 첫 번째 슬롯에 검 아이콘이 표시되는지 확인
- [ ] 인벤토리가 가득 찬 상태(`Capacity`개 아이템 보유)에서 추가로 주우려 하면 픽업이 사라지지 않고 그대로 월드에 남아있는지 확인 (용량 초과 시 획득 실패 처리)
