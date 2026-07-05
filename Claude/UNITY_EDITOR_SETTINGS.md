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
- [ ] `InventoryUI` 컴포넌트에 `Closed Peek Height` 필드 추가됨 (기본값 200 = 맨 윗줄 슬롯 + 상단 여백이 보이는 높이). 현재 그리드 규격(슬롯 120, 상단 여백 약 80) 기준으로 계산된 값이므로, 슬롯 크기/여백을 바꾸면 이 값도 같이 조정
- [ ] Play 모드에서 인벤토리를 닫았을 때 맨 윗줄 슬롯이 화면 아래쪽에 살짝 걸쳐 보이는지 확인
