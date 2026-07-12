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

## Room 프리팹 셰이프별 등록 (RoomShapePrefabSet) — 재설정 필요
`DungeonGenerator`가 방마다 문 개수/배치 패턴(`RoomShape`: DeadEnd/Straight/Corner/TJunction/Cross)에 맞춰 프리팹을 회전 배치하도록 변경되면서, 인스펙터 필드 타입이 `_startRoomPrefab`(단일)/`_normalRoomPrefabs`(배열) → `_startRoomPrefabs`/`_normalRoomPrefabs`(둘 다 `RoomShapePrefabSet`)로 바뀌었습니다. 기존 씬 데이터는 자동 마이그레이션해뒀지만(기존 플레이스홀더 프리팹을 5개 셰이프 슬롯 모두에 동일하게 채워둠), 아래 사항은 직접 확인/보완이 필요합니다.

- [ ] `DungeonGenerator` 인스펙터에서 `_startRoomPrefabs`/`_normalRoomPrefabs`의 5개 배열(Dead End/Straight/Corner/T Junction/Cross)에 기존 `Prefab_Room_Start`/`Prefab_Room_Normal`이 잘 들어가 있는지 확인 (씬 마이그레이션으로 자동 연결됨, 비어있으면 수동으로 다시 드래그)
- [ ] `_bossRoomPrefab`/`_tentRoomPrefab`은 필드 타입 변경 없음 — 기존 연결 그대로 유지됨
- [ ] Play 모드 → `Generate Dungeon` 실행 → 보스/텐트 방이 매번 다른 방향으로 회전 배치되어도 문 소켓 위치가 맞는지 확인 (지금은 4방향 소켓이 다 있는 대칭 플레이스홀더라 문제없이 보여야 정상)
- [ ] (선택, 나중에 실제 아트 작업 시) 방 모양별로 다른 아트를 쓰고 싶다면 `Prefab_Room_Start`/`Prefab_Room_Normal`을 셰이프별로 복제해 각 배열 슬롯에 따로 연결 — 이때 각 프리팹은 아래 "기준(0도, 무회전) 문 배치"대로 만들어야 함. `DungeonGenerator`가 실제 연결 방향에 맞춰 자동으로 회전시켜줌.
  - DeadEnd: North / Straight: North+South / Corner: North+East / TJunction: North+West+East(South만 막힘) / Cross: 전방향
- [x] 회전 방향 버그 수정됨 — `Direction`은 화면 기준 시계 방향(North→East→South→West) 순인데, `Quaternion.Euler(0,0,angle)`의 양수 회전은 Unity에서 반시계 방향이라 처음 구현 시 회전이 반대로 걸리는 버그가 있었음. `RoomShapeUtility`의 회전 계산식을 수정해 해결(2026-07-12).

