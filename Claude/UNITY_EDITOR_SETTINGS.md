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
| Prefab_Enemy_ProteinScoop | World Space | `Prefab_Enemy_Dummy`와 동일 스케일(1×1 unit) | 첫 원거리 몬스터 자리표시자. `RangedEnemy` 상속, `Rigidbody2D` 필요(Body Type: Dynamic, Gravity Scale: 0) |
| Prefab_Enemy_Projectile | World Space | 0.5×0.5 unit (자리표시자, 아트 확정 시 조정) | `RangedEnemy`가 발사하는 투사체. `Collider2D`는 Is Trigger 체크, `Rigidbody2D`는 `EnemyProjectile.Awake()`가 런타임에 Kinematic으로 강제 전환 |

## 몬스터 AI FSM (Enemy → MeleeEnemy / RangedEnemy)
`Enemy`(공통 베이스, 체력/이동속도/공격력/드롭 아이템 + `TryGetPlayer` 공용 헬퍼) 하위에 근접/원거리 두 갈래의 추상 클래스를 둡니다. 둘 다 `Idle`에서 `_detectionRange` 이내로 들어오면 교전 상태로 전환되고, 이후에는 거리와 무관하게 다시 `Idle`로 돌아가지 않습니다(은신 등 별도 기믹이 생기면 그때 명시적으로 `Idle`로 되돌리는 로직을 추가할 예정, 현재는 미구현).

- `MeleeEnemy`(`Assets/Scripts/Enemy/MeleeEnemy.cs`): `Idle → Chase` 2상태. 공격은 사거리 판정 없이 실제 물리 접촉(`OnCollisionEnter2D`/`OnCollisionStay2D`)으로 처리 — 부딪힌 상대의 `PlayerHealth`를 찾아 `_attackInterval` 간격으로 `TakeDamage` 호출. `EnemyWaterBottle`이 현재 유일한 구현체(빈 서브클래스, 로직은 전부 `MeleeEnemy`에 있음).
- `RangedEnemy`(`Assets/Scripts/Enemy/RangedEnemy.cs`): `Idle → Chase/Attack/Retreat`. 사거리(`_attackRange`) 밖이면 `Chase`(접근), 사거리 안이고 쿨타임(`_attackInterval`)이 끝났으면 `Attack`(`EnemyProjectile`을 플레이어 방향으로 발사), 사거리 안인데 쿨타임 중이면 `Retreat`(플레이어 반대 방향으로 후퇴) — 결과적으로 사거리 가장자리에서 치고 빠지는 카이팅 움직임이 됩니다. `EnemyProteinScoop`(프로틴 스쿱)가 현재 유일한 구현체(`EnemyWaterBottle`과 동일하게 빈 서브클래스).

`Prefab_Enemy_WaterBottle.prefab`은 이미 제작 완료된 상태이며, `Prefab_Room_Boss`의 스폰 포인트에도 연결되어 있습니다:

첫 원거리 몬스터로 `EnemyProteinScoop`(프로틴 스쿱, 빈 서브클래스)와 `Prefab_Enemy_ProteinScoop`/`Prefab_Enemy_Projectile`을 코드로 미리 만들어뒀습니다(Unity 에디터가 아니라 파일로 직접 작성됨 — 아래 항목으로 실제 동작을 검증해주세요):


## Player - 가방 열림 애니메이션 (Animator)
`PlayerBagBounce`가 코드(`Coroutine`)로 직접 `transform.localScale`을 애니메이션하던 방식에서, 실제 `Animator` 상태/클립 + Animation Event 기반으로 교체 완료. `PickupBag`은 Trigger 파라미터(한때 Bool로 바꿨다가 `Any State` 재발동 문제로 다시 Trigger로 복귀), `rucksack_swallowing` 상태 하나(Start/Sustain 두 상태였던 걸 클립 하나로 병합)로 구성: `Any State → rucksack_swallowing`(PickupBag 트리거) → `rucksack_swallowing → Idle`(조건 없이 `HasExitTime`만으로 자동 복귀).

`PlayerBagBounce.cs`는 `InventoryManager.OnInventoryChanged` 발행 시 `SetTrigger("PickupBag")`만 호출하고, 이펙트 생성/제거는 클립에 등록하는 Animation Event 두 개로 제어합니다:
- [ ] 클립 중간(가방이 열리는 지점)에 Animation Event 추가 → Function: `SpawnBagOpenEffect`
- [ ] 클립이 끝나는 지점에 Animation Event 추가 → Function: `DespawnBagOpenEffect`
- [ ] `PlayerBagBounce` 인스펙터의 `_bagOpenEffectPrefab`에 `Prefab_ItemPickupEffect` 연결 확인
- [ ] Play 모드 → 아이템을 주울 때 이펙트가 생성되어 플레이어를 따라다니다가, 클립이 끝나는 시점에 정확히 사라지는지 확인(너무 일찍/늦게 사라지면 `DespawnBagOpenEffect` 이벤트 위치를 클립 타임라인에서 조정)

- [ ] Play 모드에서 아이템을 연속으로 여러 개 주웠을 때 `_pickupHoldDuration` 타이머가 매번 갱신되어 애니메이션이 끊기지 않고 자연스럽게 이어지는지 확인
