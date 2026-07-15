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

첫 원거리 몬스터로 `EnemyProteinScoop`(프로틴 스쿱, 빈 서브클래스)와 `Prefab_Enemy_ProteinScoop`/`Prefab_Enemy_Projectile`을 코드로 미리 만들어뒀습니다(Unity 에디터가 아니라 파일로 직접 작성됨 — 아래 항목으로 실제 동작을 검증해주세요):

- [x] `Prefab_Enemy_Projectile.prefab` 제작: `Prefab_SwordProjectile`과 동일 구조(`SpriteRenderer` + `BoxCollider2D`(Is Trigger) + `Rigidbody2D`) + `EnemyProjectile` 컴포넌트로 `Assets/Prefabs/Enemy/`에 위치
- [x] `EnemyProteinScoop` C# 클래스 추가(`RangedEnemy` 상속 빈 클래스) → `Prefab_Enemy_Dummy` 구조를 바탕으로 `Prefab_Enemy_ProteinScoop` 프리팹 제작, `_projectilePrefab`에 `Prefab_Enemy_Projectile` 연결 완료
- [ ] Unity 에디터를 열어 두 프리팹이 오류 없이 임포트되는지 확인(스크립트 3개— `EnemyProteinScoop.cs`, 두 프리팹 — 모두 에디터 밖에서 만들어졌으므로 처음 여는 시점에 정상 인식되는지 확인 필요)
- [ ] `Prefab_Enemy_ProteinScoop` 인스펙터에서 `_maxHealth`/`_moveSpeed`/`_attackPower`/`_dropItemData`(`Enemy` 공통) + `_detectionRange`(기본 8)/`_attackRange`(기본 5)/`_attackInterval`(기본 1.5) 값을 원하는 난이도로 조정
- [x] `EnemySpawnPoint`(또는 `EnemyManager`) 인스펙터의 적 프리팹 슬롯에 `Prefab_Enemy_ProteinScoop`를 연결해 배치 (`Prefab_Room_Boss`의 `EnemySpawnPoint (1)`에 반영됨)
- [ ] Play 모드 → 사거리 밖이면 접근(Chase), 사거리 안 + 쿨타임 종료 시 투사체를 발사(Attack)하고 멈추는지, 발사 직후 쿨타임 동안은 플레이어 반대 방향으로 후퇴(Retreat)하는지 확인
- [ ] 투사체가 플레이어에 맞으면 `PlayerHealth.TakeDamage`가 호출되고 투사체가 사라지는지, `_lifetime` 동안 아무것도 못 맞히면 자동으로 사라지는지 확인
- [ ] 투사체가 벽(Tilemap)에 맞으면 뚫고 지나가지 않고 그 자리에서 사라지는지 확인(과거엔 벽을 그냥 통과해 `_lifetime`까지 계속 날아가는 버그가 있었음, `EnemyProjectile.OnTriggerEnter2D`에 `TilemapCollider2D` 체크 추가로 수정)
- [x] 자리표시자 이름을 확정 이름 `EnemyProteinScoop`(프로틴 스쿱)/`Prefab_Enemy_ProteinScoop`로 리네임(스크립트 파일명 + 프리팹 파일명, GUID 유지로 참조는 안 깨짐)

## Player - 아이템 획득 연출 (PlayerBagBounce + ItemPickup 흡입 + 획득 반경)
"가방이 열리고 아이템이 빨려들어가는" 연출을 세 스크립트의 조합으로 구현했습니다(모두 같은 `InventoryManager.OnInventoryChanged` 타이밍에 얽혀 있어 함께 확인이 필요합니다):

- `PlayerBagBounce`(`Assets/Scripts/Player/PlayerBagBounce.cs`): 아이템 획득 순간 Player의 `transform.localScale`을 짧게 부풀렸다가 되돌리는 펀치 스케일 — "가방이 반응(열림)"을 대신하는 연출.
- `ItemPickup`(`Assets/Scripts/Item/ItemPickup.cs`, `Assets/Prefabs/Prefab_ItemPickup.prefab`): 획득 성공 시 즉시 `Destroy`되지 않고, `_isPickedUp` 플래그로 재중복 처리만 막은 채 `_suckInDuration`(기본 0.25초) 동안 플레이어 위치로 가속하며 축소된 뒤 사라짐 — "아이템이 가방 속으로 빨려들어감" 연출.
- `ItemPickupRadius`(`Assets/Scripts/Item/ItemPickupRadius.cs`): `Prefab_ItemPickup`의 자식 `PickupRadius` 오브젝트(`CircleCollider2D`, 반경 2)에 부착. 플레이어가 아이템에 직접 닿지 않아도 이 반경 안에만 들어오면 `ItemPickup.TryPickup`을 호출해 흡입이 시작되는 자석형 획득.

Player가 씬(`GameScene.unity`)에 직접 배치된 오브젝트라 프리팹이 아니므로, `PlayerBagBounce` 부착만 에디터에서 직접 해주세요(이미 반영된 것으로 보입니다):

- [x] `GameScene.unity`의 `Player` 오브젝트(루트, `PlayerController`가 붙어있는 오브젝트)에 `PlayerBagBounce` 컴포넌트 추가
- [ ] 인스펙터에서 `_bounceDuration`(기본 0.3초)/`_bounceScale`(기본 1.2배)/`_bounceCurve`(기본 0→1→0 삼각형 곡선) 값을 원하는 느낌으로 조정
- [ ] Unity 에디터를 열어 `Prefab_ItemPickup`(자식 `PickupRadius` 포함)과 `ItemPickupRadius.cs`가 오류 없이 임포트되는지 확인(둘 다 에디터 밖에서 파일로 직접 작성됨)
- [ ] `ItemPickup.prefab` 인스펙터에서 `_suckInDuration`(기본 0.25초, `PlayerBagBounce`의 `_bounceDuration`과 비슷하거나 살짝 짧게 맞추면 "열림 → 흡입"이 자연스럽게 이어짐)을, `PickupRadius` 자식 오브젝트의 `CircleCollider2D`에서 `Radius`(기본 2 unit, 획득 반경)를 원하는 느낌으로 조정
- [ ] Play 모드 → 아이템에 직접 닿지 않아도 반경 안에 들어서기만 하면 흡입이 시작되는지, 반경 밖에서는 시작되지 않는지 확인
- [ ] 아이템을 주우면 캐릭터가 짧게 통통 튀면서 동시에 픽업 스프라이트가 플레이어 쪽으로 빨려들어가듯 축소하며 사라지는지 확인
- [ ] 픽업이 날아가는 도중 플레이어가 움직여도 궤적이 플레이어를 따라 휘어지는지 확인(매 프레임 목표 위치를 다시 읽어오는 홈밍 방식)
- [ ] 인벤토리가 가득 차서 `AddItem`이 실패하는 경우, 흡입 연출 없이 픽업이 그대로 월드에 남아있고 반경에 다시 들어오면 재시도되는지 확인
- [ ] 참고: 현재 플레이어에 가방만 따로 그리는 스프라이트/자식 오브젝트가 없어(`rucksack_*` 스프라이트가 몸 전체를 포함한 한 장짜리 프레임) `PlayerBagBounce`는 몸 전체가 통통 튀는 것으로 구현됨. 나중에 가방만 별도 레이어로 분리된 아트가 생기면 `PlayerBagBounce`를 그 자식 오브젝트에 옮겨 붙이면 가방만 애니메이션되도록 바뀜(코드 변경 없이 컴포넌트 재배치만으로 가능)
