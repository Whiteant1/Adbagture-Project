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
| Prefab_Enemy_WaterBottle | World Space | `Prefab_Enemy_Dummy`와 동일 스케일(1×1 unit) | `EnemyDummy`와 달리 물리 이동을 위해 `Rigidbody2D` 필요(Body Type: Dynamic, Gravity Scale: 0) |

## 몬스터 AI FSM (EnemyWaterBottle, 구 EnemyChaser)
`Enemy`를 상속하는 실제 이동/추적 적 `EnemyWaterBottle`(`Assets/Scripts/Enemy/EnemyWaterBottle.cs`, 프리팹/스크립트 모두 `EnemyChaser`에서 이름 변경됨)입니다. `Idle → Chase` 2상태 FSM으로, `Idle`에서 `_detectionRange` 이내로 들어오면 `Chase`로 전환되지만 `Chase`는 탐지 범위를 벗어나도 다시 `Idle`로 돌아가지 않고 영구히 추적함(한 번 발견하면 놓치지 않음 — 은신 등 별도 기믹이 생기면 그때 명시적으로 `Idle`로 되돌리는 로직 추가 예정, 현재는 미구현). 공격은 별도 사거리 판정 없이 실제 물리 접촉(`OnCollisionEnter2D`/`OnCollisionStay2D`)으로 처리 — 부딪힌 상대의 `PlayerHealth`를 찾아 `_attackInterval` 간격으로 `TakeDamage`를 호출합니다.

`Prefab_Enemy_WaterBottle.prefab`은 이미 `Prefab_Enemy_Dummy`를 복제해 제작 완료된 상태이며, `Prefab_Room_Boss`의 스폰 포인트에도 연결되어 있습니다:

- [x] `Prefab_Enemy_Dummy.prefab`을 복제(Duplicate) → 이름을 `Prefab_Enemy_WaterBottle`로 변경 → `Assets/Prefabs/Enemy/`에 위치
- [x] 기존 `EnemyDummy` 컴포넌트를 제거하고 `EnemyWaterBottle` 컴포넌트 추가 (`[RequireComponent(typeof(Rigidbody2D))]`라 컴포넌트 추가 시 `Rigidbody2D`가 자동으로 함께 붙음)
- [x] 추가된 `Rigidbody2D`의 `Gravity Scale`을 0으로 설정 (기본값 1이면 아래로 낙하함), `Body Type`은 `Dynamic` 유지
- [ ] `EnemyWaterBottle` 인스펙터에서 `_maxHealth`/`_moveSpeed`/`_attackPower`/`_dropItemData` 등 기존 `Enemy` 공통 필드 값 확인 + `_detectionRange`(기본 6)/`_attackInterval`(기본 1) 값을 원하는 난이도로 조정 (사거리 필드였던 `_attackRange`는 접촉 기반 공격으로 바뀌며 제거됨)
- [ ] `Prefab_Enemy_WaterBottle`의 `CapsuleCollider2D`가 `Is Trigger = false`인지 확인 (트리거로 바뀌면 `OnCollisionEnter2D`/`OnCollisionStay2D`가 발생하지 않아 접촉 공격이 동작하지 않음)
- [ ] 씬의 `PlayerController` 오브젝트에 `PlayerHealth` 컴포넌트와 (트리거가 아닌) `Collider2D`가 실제로 붙어있는지 확인 — 없으면 물리적으로 부딪히지 않아 공격이 아예 발생하지 않음
- [x] `EnemySpawnPoint`(또는 `EnemyManager`) 인스펙터의 적 프리팹 슬롯에 `Prefab_Enemy_WaterBottle`를 연결해 배치 (`Prefab_Room_Boss`에 반영됨)
- [ ] Play 모드 → 탐지 범위 밖에서는 가만히 있다가(Idle), 플레이어가 가까워지면 계속 쫓아오는지(Chase), 실제로 몸이 플레이어에 부딪혔을 때만 일정 간격으로 피해를 주는지 확인
- [ ] 플레이어와 계속 붙어있는 상태에서 `_attackInterval` 간격으로만 피해가 들어가고(매 프레임 중복 피해 없음), 떨어졌다 다시 부딪히면 다시 피해가 들어가는지 확인
- [ ] 한 번 `Chase`로 전환된 뒤 플레이어가 `_detectionRange` 밖으로 완전히 멀어져도 `Idle`로 돌아가지 않고 계속 쫓아오는지 확인(의도된 동작 — 은신 기믹 도입 전까지는 추적이 풀리지 않음)
