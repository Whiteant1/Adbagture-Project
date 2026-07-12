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
| Room 프리팹 (DungeonGenerator) | World Space | 방마다 아트에 맞게 제작 | 그리드 셀 간격(`_cellSize`) 26 unit 기준(방과 방 사이 4칸 간격), N/E/S/W 문 소켓은 방 원점 기준 (0, 9.5)/(9.5, 0)/(0, -9.5)/(-9.5, 0) |
| Prefab_Door | World Space | 4 × 1 (world unit) | 남북(North/South) 연결 기준 로컬 스케일, 동서 연결이면 90도 회전되어 축이 뒤바뀜. 간격 4칸 통로를 정확히 막도록 길이 맞춤 |

## Room 간격/문 크기 변경 (3칸 → 4칸) — 확인 필요
`DungeonGenerator._cellSize`를 25→26으로, `Prefab_Door`의 로컬 스케일을 1×1→4×1로 변경해 방 사이 간격과 문 길이를 늘렸습니다.

- [ ] Play 모드 → `Generate Dungeon` 실행 → 방 사이 통로가 4칸 폭으로 넓어지고, 문이 그 폭을 정확히 막는지(양옆으로 빈틈이 없는지) 확인
- [ ] 각 Room 프리팹의 벽 Tilemap에서 문 소켓 근처 벽 뚫린 폭이 4칸(문 크기와 동일)인지 확인 — 뚫린 폭이 다르면 문이 벽 사이에 어긋나 보이거나 틈이 생김

## Room 프리팹 - 바닥 타일맵 역회전(FloorVisual) 등록
방이 문 방향에 맞춰 회전 배치되어도 바닥 타일 아트는 항상 정방향으로 보이도록, `RoomController`에 `_floorVisual` 필드를 추가하고 `DungeonGenerator`가 배치 후 이 Transform의 월드 회전을 0으로 되돌리게 했습니다. 벽 타일맵(문 뚫린 위치)은 실제 연결 방향과 맞아야 하므로 회전 대상에서 제외됩니다 — 즉 바닥/벽을 반드시 별도 Tilemap(별도 GameObject)으로 분리해야 합니다.

