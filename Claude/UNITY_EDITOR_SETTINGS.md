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
| Prefab_Enemy_WaterBottle | World Space | `Prefab_Enemy_Dummy`와 동일 스케일(1×1 unit) | `EnemyDummy`와 달리 물리 이동을 위해 `Rigidbody2D` 필요(Body Type: Dynamic, Gravity Scale: 0). `MeleeEnemy` 상속 |
| Prefab_Enemy_Projectile | World Space | 아트에 맞게 조정(참고: `Prefab_SwordProjectile`은 1×1.5 unit) | `RangedEnemy`가 발사하는 투사체. `Collider2D`는 Is Trigger 체크, `Rigidbody2D`는 `EnemyProjectile.Awake()`가 런타임에 Kinematic으로 강제 전환 |

## 몬스터 AI FSM (Enemy → MeleeEnemy / RangedEnemy)
`Enemy`(공통 베이스, 체력/이동속도/공격력/드롭 아이템 + `TryGetPlayer` 공용 헬퍼) 하위에 근접/원거리 두 갈래의 추상 클래스를 둡니다. 둘 다 `Idle`에서 `_detectionRange` 이내로 들어오면 교전 상태로 전환되고, 이후에는 거리와 무관하게 다시 `Idle`로 돌아가지 않습니다(은신 등 별도 기믹이 생기면 그때 명시적으로 `Idle`로 되돌리는 로직을 추가할 예정, 현재는 미구현).

- `MeleeEnemy`(`Assets/Scripts/Enemy/MeleeEnemy.cs`): `Idle → Chase` 2상태. 공격은 사거리 판정 없이 실제 물리 접촉(`OnCollisionEnter2D`/`OnCollisionStay2D`)으로 처리 — 부딪힌 상대의 `PlayerHealth`를 찾아 `_attackInterval` 간격으로 `TakeDamage` 호출. `EnemyWaterBottle`이 현재 유일한 구현체(빈 서브클래스, 로직은 전부 `MeleeEnemy`에 있음).
- `RangedEnemy`(`Assets/Scripts/Enemy/RangedEnemy.cs`): `Idle → Chase/Attack/Retreat`. 사거리(`_attackRange`) 밖이면 `Chase`(접근), 사거리 안이고 쿨타임(`_attackInterval`)이 끝났으면 `Attack`(`EnemyProjectile`을 플레이어 방향으로 발사), 사거리 안인데 쿨타임 중이면 `Retreat`(플레이어 반대 방향으로 후퇴) — 결과적으로 사거리 가장자리에서 치고 빠지는 카이팅 움직임이 됩니다. 아직 구현체(콘크리트 서브클래스)는 없음 — 첫 원거리 몬스터를 만들 때 `RangedEnemy`를 상속하는 빈 클래스 + 프리팹을 추가하면 됩니다(`EnemyWaterBottle` 패턴과 동일).

`Prefab_Enemy_WaterBottle.prefab`은 이미 제작 완료된 상태이며, `Prefab_Room_Boss`의 스폰 포인트에도 연결되어 있습니다:

- [x] `Prefab_Enemy_Dummy.prefab`을 복제(Duplicate) → 이름을 `Prefab_Enemy_WaterBottle`로 변경 → `Assets/Prefabs/Enemy/`에 위치
- [x] 기존 `EnemyDummy` 컴포넌트를 제거하고 `EnemyWaterBottle` 컴포넌트 추가 (`[RequireComponent(typeof(Rigidbody2D))]`가 `MeleeEnemy`에 있어 컴포넌트 추가 시 `Rigidbody2D`가 자동으로 함께 붙음)
- [x] 추가된 `Rigidbody2D`의 `Gravity Scale`을 0으로 설정 (기본값 1이면 아래로 낙하함), `Body Type`은 `Dynamic` 유지
- [ ] `EnemyWaterBottle` 인스펙터에서 `_maxHealth`/`_moveSpeed`/`_attackPower`/`_dropItemData`(`Enemy` 공통) + `_detectionRange`(기본 6)/`_attackInterval`(기본 1, `MeleeEnemy` 소유) 값을 원하는 난이도로 조정
- [ ] `Prefab_Enemy_WaterBottle`의 `CapsuleCollider2D`가 `Is Trigger = false`인지 확인 (트리거로 바뀌면 `OnCollisionEnter2D`/`OnCollisionStay2D`가 발생하지 않아 접촉 공격이 동작하지 않음)
- [ ] 씬의 `PlayerController` 오브젝트에 `PlayerHealth` 컴포넌트와 (트리거가 아닌) `Collider2D`가 실제로 붙어있는지 확인 — 없으면 물리적으로 부딪히지 않아 공격이 아예 발생하지 않음
- [x] `EnemySpawnPoint`(또는 `EnemyManager`) 인스펙터의 적 프리팹 슬롯에 `Prefab_Enemy_WaterBottle`를 연결해 배치 (`Prefab_Room_Boss`에 반영됨)
- [ ] Play 모드 → 탐지 범위 밖에서는 가만히 있다가(Idle), 플레이어가 가까워지면 계속 쫓아오는지(Chase), 실제로 몸이 플레이어에 부딪혔을 때만 일정 간격으로 피해를 주는지 확인
- [ ] 플레이어와 계속 붙어있는 상태에서 `_attackInterval` 간격으로만 피해가 들어가고(매 프레임 중복 피해 없음), 떨어졌다 다시 부딪히면 다시 피해가 들어가는지 확인
- [ ] 한 번 `Chase`로 전환된 뒤 플레이어가 `_detectionRange` 밖으로 완전히 멀어져도 `Idle`로 돌아가지 않고 계속 쫓아오는지 확인(의도된 동작 — 은신 기믹 도입 전까지는 추적이 풀리지 않음)

원거리 몬스터는 아직 프리팹이 없습니다. 첫 원거리 몬스터를 제작할 때:

- [ ] `Prefab_Enemy_Projectile.prefab` 제작: `Assets/Prefabs/Prefab_SwordProjectile.prefab`을 복제해 시작하면 편함 → `SwordProjectile` 컴포넌트 대신 `EnemyProjectile` 컴포넌트로 교체 → `Assets/Prefabs/Enemy/`에 위치, `Collider2D`는 `Is Trigger` 체크(플레이어와 물리적으로 부딪히지 않고 `OnTriggerEnter2D`로만 판정)
- [ ] 새 원거리 몬스터용 C# 클래스 추가(`public class Enemy<이름> : RangedEnemy { }`, `EnemyWaterBottle`과 동일하게 빈 클래스) → `Prefab_Enemy_Dummy`를 복제해 프리팹 제작 → 해당 컴포넌트 추가
- [ ] 인스펙터에서 `_detectionRange`(기본 8)/`_attackRange`(기본 5, `_detectionRange`보다 작아야 접근 후 사거리 안에서 교전함)/`_attackInterval`(기본 1.5)/`_projectilePrefab`(위에서 만든 `Prefab_Enemy_Projectile`) 연결
- [ ] Play 모드 → 사거리 밖이면 접근(Chase), 사거리 안 + 쿨타임 종료 시 투사체를 발사(Attack)하고 멈추는지, 발사 직후 쿨타임 동안은 플레이어 반대 방향으로 후퇴(Retreat)하는지 확인
- [ ] 투사체가 플레이어에 맞으면 `PlayerHealth.TakeDamage`가 호출되고 투사체가 사라지는지, `_lifetime` 동안 아무것도 못 맞히면 자동으로 사라지는지 확인
