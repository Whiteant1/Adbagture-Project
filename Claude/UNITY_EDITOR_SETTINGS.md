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
| LoadingScreen | Screen Space | 1920 × 1080 (풀스크린) | `Canvas_ScreenSpace` 하위, 검정 단색 `Image`. 씬 시작 시 기본 활성 상태 |

## 던전 생성 로딩화면 — 확인 필요
`Canvas_ScreenSpace` 하위에 풀스크린 검정 `Image`(`LoadingScreen`)를 추가하고, `DungeonGenerator`에 `_loadingScreen`/`_minLoadingDuration`(기본 1초) 필드를 추가해 씬 시작 시 최소 1초간 로딩화면을 띄운 뒤 던전 생성이 끝나면 가리도록 했습니다. 씬의 `DungeonGenerator` 인스펙터에 자동으로 연결해뒀습니다.

- [ ] Play 모드 진입 → 최소 1초간 검정 화면이 보였다가 던전이 나타나는지 확인
- [ ] `LoadingScreen`이 인벤토리 UI 등 다른 UI보다 항상 위에 그려지는지 확인 (Hierarchy상 `Canvas_ScreenSpace`의 맨 마지막 자식이어야 함)
