# Unity Editor Manual Setup Checklist

## 공통 UI 규격 치트시트
기준 해상도 1920 × 1080 (Landscape, Full HD). Screen Space 요소는 px 단위, World Space 요소는 world unit 단위.

| 요소 | 타입 | 크기 (W×H) | 비고 |
|---|---|---|---|
| Canvas_ScreenSpace | Screen Space | 1920 × 1080 | Reference Resolution, Match 0.5 |
| UI_Inventory | Screen Space | 1720 × 880 (기존 700에서 확장) | 하단 고정(가로 중앙, 양옆 50px 여백), 화면 아래→위 슬라이드. `CompartmentUI`(구 `InventoryUI`) 연결 완료. 씬 오브젝트 이름 자체는 리네임 안 됨(코드만 Compartment로 정리됨) |
| FrontPocketGrid | Screen Space | 680 × 120 | UI_Inventory 상단 중앙 고정(top-anchor, 위에서 20px 아래), `_closedPeekHeight`(160)만큼 항상 peek되어 패널이 닫혀 있어도 보임. Grid Layout Group(5칸, FixedColumnCount) |
| SlotGrid | Screen Space | 820 × 540 | UI_Inventory 하단 영역 중앙(bottom-anchor, 바닥에서 80px 위) — 패널이 닫히면 peek 영역 밖이라 안 보임 |
| Prefab_ItemSlot(구 Prefab_InventorySlot) | Screen Space | 120 × 120 | Compartment 8×4=32칸/FrontPocket 5칸 공용, Spacing 20×20. `ItemSlotUI`(구 `InventorySlotUI`) 부착, 드래그 앤 드롭으로 슬롯 간 아이템 이동/스왑 가능(Compartment ↔ FrontPocket 포함) |
| Prefab_ItemSlot/CountText | Screen Space | 60 × 30 | 슬롯 우하단 정렬, 아이템 개수 표시 |
| Room 프리팹 (DungeonGenerator) | World Space | 방마다 아트에 맞게 제작 | 그리드 셀 간격(`_cellSize`) 26 unit 기준(방과 방 사이 4칸 간격), N/E/S/W 문 소켓은 방 원점 기준 (0, 9.5)/(9.5, 0)/(0, -9.5)/(-9.5, 0) |
| Prefab_Door | World Space | 4 × 1 (world unit) | 남북(North/South) 연결 기준 로컬 스케일, 동서 연결이면 90도 회전되어 축이 뒤바뀜. 간격 4칸 통로를 정확히 막도록 길이 맞춤 |
| LoadingScreen | Screen Space | 1920 × 1080 (풀스크린) | `Canvas_ScreenSpace` 하위, 검정 단색 `Image`. 씬 시작 시 기본 활성 상태 |
| Prefab_Enemy_WaterBottle | World Space | `Prefab_Enemy_Dummy`와 동일 스케일(1×1 unit) | `EnemyDummy`와 달리 물리 이동을 위해 `Rigidbody2D` 필요(Body Type: Dynamic, Gravity Scale: 0). `MeleeEnemy` 상속 |
| Prefab_Enemy_ProteinScoop | World Space | `Prefab_Enemy_Dummy`와 동일 스케일(1×1 unit) | 첫 원거리 몬스터 자리표시자. `RangedEnemy` 상속, `Rigidbody2D` 필요(Body Type: Dynamic, Gravity Scale: 0) |
| Prefab_Enemy_Projectile | World Space | 0.5×0.5 unit (자리표시자, 아트 확정 시 조정) | `RangedEnemy`가 발사하는 투사체. `Collider2D`는 Is Trigger 체크, `Rigidbody2D`는 `EnemyProjectile.Awake()`가 런타임에 Kinematic으로 강제 전환 |
| Prefab_Enemy_Dumbbell/Book/Scissors | World Space | `Prefab_Enemy_Dummy`와 동일 스케일(1×1 unit) | 각각 `MeleeEnemy` 상속, `Rigidbody2D` 필요(Body Type: Dynamic, Gravity Scale: 0). 자리표시자 스프라이트에 색만 다르게 적용(회색/갈색/은색) |
| Prefab_Enemy_Laptop | World Space | `Prefab_Enemy_Dummy`와 동일 스케일(1×1 unit) | `RangedEnemy` 상속, 기존 `Prefab_Enemy_Projectile` 재사용. `Rigidbody2D` 필요(Body Type: Dynamic, Gravity Scale: 0) |
| Prefab_AttackTelegraph | World Space | 기본 1×1 unit 스프라이트, 런타임에 `_attackRange*2`로 스케일 조정됨 | `MeleeEnemy`가 공격 전 정지 상태에서 자식으로 Instantiate. 빨간 반투명 원(placeholder), Collider 없음, SortingOrder 1(적 스프라이트 SortingOrder 4보다 아래) |


## 소비 아이템 5종 (체력 회복 / 다음 방 한정 버프)
`ItemData` 하위에 효과별 재사용 가능한 클래스 4개(`HealItemData`, `AttackPowerBuffItemData`, `AttackSpeedBuffItemData`, `CritChanceBuffItemData`)를 추가하고, `Assets/ScriptableObjects/Items/`에 아이템 5개 에셋(`RedWaterBottle`, `Dumbbell`, `Book`, `Laptop`, `Scissors`)을 코드로 직접 생성했습니다. 아이콘 스프라이트는 준비되어 있지 않아 비워뒀고(`_itemIcon: {fileID: 0}`), Player에는 `PlayerCombatStats`(공격력/공속/치명타 관리) 컴포넌트를 새로 부착했습니다.

## 몬스터 4종 (아령/책/가위 근접, 노트북 원거리)
`EnemyWaterBottle`/`EnemyProteinScoop` 패턴을 그대로 따라 `EnemyDumbbell`/`EnemyBook`/`EnemyScissors`(`MeleeEnemy` 상속)와 `EnemyLaptop`(`RangedEnemy` 상속) 빈 구현체를 추가하고, `Prefab_Enemy_Dumbbell`/`Prefab_Enemy_Book`/`Prefab_Enemy_Scissors`/`Prefab_Enemy_Laptop` 프리팹을 코드로 직접 생성했습니다. 각 프리팹의 `_dropItemData`는 같은 이름의 소비 아이템 에셋(`Dumbbell`/`Book`/`Scissors`/`Laptop.asset`)으로 이미 연결해뒀습니다 — 처치 시 해당 아이템을 드롭합니다. 스프라이트는 `Prefab_Enemy_Dummy`와 동일한 자리표시자(원형)에 색만 다르게 입혀뒀습니다. `Prefab_Room_Boss`에는 스폰 포인트 7개가 전부 더미가 아닌 실제 몬스터(Dumbbell/Laptop/ProteinScoop×2/WaterBottle_Yellow/Scissors/Book)로 연결된 상태입니다(에디터에서 이미 반영 완료) — 단, Normal 방 프리팹들에는 아직 `EnemySpawnPoint`가 하나도 배치되지 않았습니다.

- [ ] 4개 프리팹에 실제 아이콘/스프라이트(아령, 책, 가위, 노트북 아트) 연결 — 현재는 `Prefab_Enemy_Dummy`와 같은 원형 자리표시자에 색만 다름
- [ ] `Prefab_Enemy_Laptop`의 `_projectilePrefab`이 기존 `Prefab_Enemy_Projectile`을 그대로 참조 중 — 노트북 전용 투사체 아트/이펙트가 필요하면 별도 프리팹으로 교체
- [ ] Normal 방 프리팹들(`Prefab_Room_Normal_*`)에도 `EnemySpawnPoint`를 배치할지 결정 및 반영 (현재 몬스터가 배치된 방은 Boss 방뿐)
- [ ] Play 모드 → 근접 3종(아령/책/가위)이 `MeleeEnemy` FSM대로 감지 범위 진입 시 추적/범위 공격을 하는지, 원거리(노트북)가 `RangedEnemy` FSM대로 사거리 유지하며 투사체를 발사하는지 확인
- [ ] 처치 시 콘솔에 드롭 로그가 뜨고 매칭되는 아이템이 실제로 드롭되는지 확인(아령→아령 아이템, 책→책 아이템, 가위→가위 아이템, 노트북→노트북 아이템)

## 근접 공격 시스템 개편 (접근 후 정지 + 빨간 장판 예고)
`MeleeEnemy`를 Idle → Chase(원거리처럼 접근만 하고 사거리 안에서도 물러나지 않음) → Telegraph(제자리 정지 + 빨간 장판 표시) → 공격 실행 → 다시 Chase로 순환하는 구조로 재작성했습니다. 기존 물리 충돌 기반 접촉 데미지(`OnCollisionEnter2D`)는 제거됐습니다. 공격 판정은 `protected virtual void PerformAttack()`으로 분리해뒀으니, 나중에 돌진/범위 공격 같은 몬스터별 기믹은 각 `EnemyXxx` 클래스가 이 메서드를 오버라이드해서 구현하면 됩니다(현재 `EnemyWaterBottle`/`EnemyDumbbell`/`EnemyBook`/`EnemyScissors`는 전부 기본 구현 그대로 사용 — 제자리에서 즉시 데미지). 장판 예고 시간(`_telegraphDuration`) 동안 플레이어가 범위 밖으로 피하면 공격이 빗나갑니다. 신규 `Prefab_AttackTelegraph`를 만들어 기존 근접 몬스터 6개 프리팹(`Prefab_Enemy_WaterBottle_Blue/Red/Yellow`, `Prefab_Enemy_Dumbbell`, `Prefab_Enemy_Book`, `Prefab_Enemy_Scissors`) 모두에 연결해뒀습니다.

`_attackRange`(추적을 멈추고 장판 예고를 시작하는 탐지용 사거리, 6개 프리팹 전부 1.5→3으로 이미 수동 조정됨)와 실제 데미지 판정 범위를 분리하기 위해 `_attackAreaRadius`(신규, 기본값 4.5) 필드를 추가했습니다. 장판(`Prefab_AttackTelegraph`) 크기와 `PerformAttack()`의 명중 판정 모두 이제 `_attackAreaRadius` 기준으로 동작합니다 — `_attackRange`보다 크게 잡으면 예고가 시작된 시점보다 플레이어가 더 깊이 들어와야(또는 더 넓은 영역에 있어도) 실제로 맞는 방식이 됩니다.

- [ ] 6개 프리팹 전부 `_attackAreaRadius` 값을 확인/조정 (신규 필드라 아직 프리팹에 저장 안 된 상태면 코드 기본값 4.5로 동작 — `_attackRange`인 3보다 커야 의도한 대로 동작함)
- [ ] Play 모드 → 근접 몬스터가 감지 범위(`_detectionRange`) 진입 시 접근하다가, 공격 사거리(`_attackRange`)에서 멈추고 빨간 장판이 뜬 뒤(`_telegraphDuration`, 기본 0.5초) 공격하는지, 장판 크기가 `_attackAreaRadius` 기준으로 `_attackRange`보다 넓게 표시되는지 확인
- [ ] 장판이 뜬 상태에서 플레이어가 `_attackAreaRadius` 범위 밖으로 이동하면 공격이 빗나가는지(콘솔에 "빗나감" 로그) 확인
- [ ] 장판 스프라이트가 현재 자리표시자(빨간 반투명 원)로 표시되는지 확인 — 정식 장판 아트로 교체 필요
- [ ] 공격 쿨타임(`_attackInterval`, 기본 1.5초) 동안에는 몬스터가 사거리 안에서 물러나지 않고 가만히 대기하는지 확인
- [ ] Play 모드 → 장판이 떠 있는 동안(Telegraph) 플레이어나 다른 몬스터가 부딪혀도 밀려나지 않고 완전히 제자리에 고정되는지 확인(Dynamic Rigidbody2D 충돌 임펄스로 밀리던 문제를 `_rigidbody.linearVelocity = Vector2.zero`로 매 틱 고정해서 수정)
- [ ] 추후 아령(돌진)/가위(범위 공격) 등 몬스터별 공격 기믹을 추가하고 싶다면 해당 `EnemyXxx.cs`에서 `PerformAttack()`을 오버라이드

## 몬스터 애니메이션 (Idle / Attack)
`Enemy.cs`에 `Animator.StringToHash("Attack")`으로 캐싱한 Trigger 파라미터 하나(`Attack`)와, 이를 재생하는 `protected void PlayAttackAnimation()`을 추가했습니다. `MeleeEnemy.StartTelegraph()`(빨간 장판이 뜨는 시점, 즉 0.5초 예고 시작 시점)와 `RangedEnemy.FireAt()`(투사체 발사 시점)에서 각각 호출하도록 이미 연결해뒀습니다. `Animator` 컴포넌트가 없는 몬스터(`EnemyDummy` 등)는 `PlayAttackAnimation()`이 조용히 무시하므로 에러 없이 넘어갑니다. Idle은 별도 파라미터가 필요 없고 Animator Controller의 **기본 상태(Default State)** 자체가 Idle 역할을 합니다.

Animator Controller에 만들어야 할 것 (몬스터마다 반복). 현재 진행 상황: `Assets/Animations/Enemy/Sissor/scissorAnimation.controller`가 생성되어 있지만 Parameters/States가 비어있고, `Prefab_Enemy_WaterBottle_Yellow`에는 `Animator` 컴포넌트가 이미 추가돼 있지만 `Controller` 필드가 비어있는 상태(둘 다 아래 작업이 아직 안 끝난 중간 상태). 나머지 몬스터 프리팹(Dumbbell/Book/Laptop/WaterBottle_Blue/Red/ProteinScoop)에는 `Animator` 컴포넌트 자체가 없습니다.
- [ ] Parameters 탭에서 **Trigger** 타입 파라미터 `Attack` 추가 (이름 철자/대소문자 정확히 일치해야 함 — 코드가 `Animator.StringToHash("Attack")`로 참조)
- [ ] State `Idle` 생성 후 우클릭 → `Set as Layer Default State`로 기본 상태 지정, Idle 애니메이션 클립 연결
- [ ] State `Attack` 생성, 공격 모션 클립 연결
- [ ] 전환 `Any State → Attack`: Conditions에 `Attack`(Trigger) 추가, `Has Exit Time` 체크 해제(즉시 전환), Transition Duration은 0에 가깝게(끊기지 않게 살짝만, 예: 0.05)
- [ ] 전환 `Attack → Idle`: Conditions는 비워둠(조건 없음), `Has Exit Time` 체크, `Exit Time = 1`(클립 전체 재생 후 복귀) — `PlayerBagBounce`의 `PickupBag` 상태와 동일한 패턴(트리거는 진입 시 바로 소모되므로 복귀 전환에 같은 조건을 걸면 안 됨, 과거 이 문제로 애니메이션이 안 끝나고 갇히는 버그가 있었음)
- [ ] 해당 몬스터의 프리팹(`Prefab_Enemy_*`)에 `Animator` 컴포넌트가 있는지 확인하고, 방금 만든 Controller를 `Controller` 필드에 연결
- [ ] Play 모드 → 몬스터가 감지 범위에서 Idle 애니메이션을 재생하다가, 공격 사거리에 들어와 빨간 장판이 뜨는 순간 Attack 애니메이션으로 전환되고, 장판이 사라지는 시점(약 0.5초 후)에 다시 Idle로 자연스럽게 복귀하는지 확인
- [ ] (선택) 몬스터가 늘어날 때마다 상태/전환을 매번 새로 구성하기 번거로우면, 위 구조로 만든 Controller 하나를 base로 두고 몬스터별로는 **Animator Override Controller**(Base Controller 참조 + Idle/Attack 클립만 교체)를 만들어 재사용하는 방법도 있음(전환 로직 중복 없이 클립만 다르게)

