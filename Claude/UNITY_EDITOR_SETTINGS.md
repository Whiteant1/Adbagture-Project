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

## Room 프리팹 (DungeonGenerator)
아이작 스타일 던전 생성기(`Assets/Scripts/Room/DungeonGenerator.cs`)가 사용할 방 프리팹이 아직 없음. 아래 순서로 최소 플레이스홀더부터 만들고, 실제 타일맵 아트는 나중에 교체하면 됨(코드는 프리팹 내용과 무관하게 동작).

- [ ] 빈 GameObject 생성 (이름 예: `Prefab_Room_Placeholder`) 후 다음 컴포넌트 추가:
  - [ ] `SpriteRenderer` (기본 정사각형 스프라이트, Transform Scale 19 × 19 × 1로 방 크기 표시)
  - [ ] `BoxCollider2D` (Is Trigger 체크, Size 1 × 1, Transform Scale 19 × 19로 실제 판정 범위를 19×19 unit로 맞춤 — 기존 수동 배치 방과 동일 규격)
  - [ ] `RoomController` 컴포넌트 (`_doors`/`_enemySpawnPoints`는 비워둠 — `DungeonGenerator`가 런타임에 `Initialize(Door[])`로 주입)
  - [ ] 자식 오브젝트 4개 추가 (문 소켓 위치 참고용 마커, 빈 Transform이면 충분): `Socket_North` (0, 9.5, 0), `Socket_East` (9.5, 0, 0), `Socket_South` (0, -9.5, 0), `Socket_West` (-9.5, 0, 0)
- [ ] 이 오브젝트를 `Assets/Prefabs/Room/`에 프리팹으로 저장
- [ ] 타입 구분이 눈에 보이도록 4개로 복제 후 `SpriteRenderer` 색상만 다르게 변경: `Prefab_Room_Start`, `Prefab_Room_Normal`(1개 이상, 다양성 위해 여러 개 만들어도 됨), `Prefab_Room_Boss`, `Prefab_Room_Tent`
- [ ] 씬에 빈 GameObject(`DungeonGenerator`) 생성 후 `DungeonGenerator` 컴포넌트 추가, 인스펙터에 위 프리팹들과 기존 `Prefab_Door`를 각 필드에 연결, `_cellSize`는 기본값 25 유지
- [ ] Play 모드 진입 → `DungeonGenerator` 인스펙터에서 우클릭 → `Generate Dungeon` 실행 → 5×5 그리드 내 방/문이 정상 배치되는지 확인
- [ ] 동서(E/W) 연결 문이 부자연스럽게 보이면 `Prefab_Door` 스프라이트 자체를 세로/가로 구분되게 다시 그리거나, `DungeonGenerator`의 90도 회전 로직을 스프라이트에 맞게 조정
