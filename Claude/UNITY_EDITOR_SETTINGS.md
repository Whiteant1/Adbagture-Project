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
| Prefab_EnemyChaser | World Space | `Prefab_EnemyDummy`와 동일 스케일(1×1 unit) | `EnemyDummy`와 달리 물리 이동을 위해 `Rigidbody2D` 필요(Body Type: Dynamic, Gravity Scale: 0) |

## 몬스터 AI FSM (EnemyChaser) — 신규 프리팹 제작 필요
기획 문서 확인 완료 후, `Enemy`를 상속하는 실제 이동/추적 적 `EnemyChaser`(`Assets/Scripts/Enemy/EnemyChaser.cs`)를 추가했습니다. `Idle → Chase → Attack` 3상태 FSM으로, 플레이어와의 거리에 따라 상태를 전환하고 `Attack` 상태에서 `_attackInterval` 간격으로 `PlayerHealth.TakeDamage`를 호출합니다.

새 스크립트라 GUID가 아직 없어 프리팹은 직접 만들어주셔야 합니다 (`Prefab_EnemyDummy`를 복제해서 시작하면 편합니다):

- [ ] `Prefab_EnemyDummy.prefab`을 복제(Duplicate) → 이름을 `Prefab_EnemyChaser`로 변경 → `Assets/Prefabs/Enemy/`에 위치
- [ ] 기존 `EnemyDummy` 컴포넌트를 제거하고 `EnemyChaser` 컴포넌트 추가 (`[RequireComponent(typeof(Rigidbody2D))]`라 컴포넌트 추가 시 `Rigidbody2D`가 자동으로 함께 붙음)
- [ ] 추가된 `Rigidbody2D`의 `Gravity Scale`을 0으로 설정 (기본값 1이면 아래로 낙하함), `Body Type`은 `Dynamic` 유지
- [ ] `EnemyChaser` 인스펙터에서 `_maxHealth`/`_moveSpeed`/`_attackPower`/`_dropItemData` 등 기존 `Enemy` 공통 필드 값 확인(복제 시 유지됨) + `_detectionRange`(기본 6)/`_attackRange`(기본 1.2)/`_attackInterval`(기본 1) 값을 원하는 난이도로 조정
- [ ] 씬의 `PlayerController` 오브젝트에 `PlayerHealth` 컴포넌트가 실제로 붙어있는지 확인 (없으면 `EnemyChaser.TryAttack()`에서 `NullReferenceException` 발생)
- [ ] `EnemySpawnPoint`(또는 `EnemyManager`) 인스펙터의 적 프리팹 슬롯에 새 `Prefab_EnemyChaser`를 연결해 배치
- [ ] Play 모드 → 탐지 범위 밖에서는 가만히 있다가(Idle), 플레이어가 가까워지면 쫓아오고(Chase), 공격 사거리에 들어오면 멈춰서 일정 간격으로 피해를 주는지(Attack) 확인
- [ ] 공격받은 뒤 플레이어가 사거리 밖으로 벗어나면 다시 쫓아오고, 탐지 범위 밖으로 완전히 벗어나면 Idle로 돌아가는지 확인
