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
| Room 프리팹 (DungeonGenerator) | World Space | 19 × 19 (world unit) | 그리드 셀 간격 25 unit 기준, N/E/S/W 문 소켓은 방 원점 기준 (0, 9.5)/(9.5, 0)/(0, -9.5)/(-9.5, 0) |

## Room 프리팹 - 바닥 타일맵 역회전(FloorVisual) 등록
방이 문 방향에 맞춰 회전 배치되어도 바닥 타일 아트는 항상 정방향으로 보이도록, `RoomController`에 `_floorVisual` 필드를 추가하고 `DungeonGenerator`가 배치 후 이 Transform의 월드 회전을 0으로 되돌리게 했습니다. 벽 타일맵(문 뚫린 위치)은 실제 연결 방향과 맞아야 하므로 회전 대상에서 제외됩니다 — 즉 바닥/벽을 반드시 별도 Tilemap(별도 GameObject)으로 분리해야 합니다.

- [ ] 각 Room 프리팹(Start/Normal 각 셰이프, Boss, Tent)에서 바닥 Tilemap과 벽 Tilemap을 **서로 다른 자식 GameObject**로 분리 (같은 Tilemap에 같이 칠해져 있으면 안 됨)
- [ ] `RoomController` 인스펙터의 `_floorVisual`에 바닥 Tilemap(또는 바닥 Tilemap들을 묶은 부모) Transform 연결
- [ ] 벽 Tilemap은 `_floorVisual`에 연결하지 않고 그대로 둠 (방과 함께 회전해야 문 위치가 맞음)
- [ ] Play 모드 → `Generate Dungeon` 실행 → 회전된 방들의 바닥 타일이 다른 방과 같은 방향으로 보이는지, 벽 뚫린 위치는 여전히 문과 맞는지 확인
