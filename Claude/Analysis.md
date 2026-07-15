# Architecture Analysis

## Genre
Unity 2D 탑뷰(Top-down) 로그라이크. 맵은 Tilemap으로 구성. (기존 카페 시뮬레이션 콘셉트에서 장르 전환됨)

## Systems
- **Player** (`Assets/Scripts/Player/PlayerController.cs`, `PlayerBagBounce.cs`)
  - New Input System의 `Player/Move` 액션(Vector2, WASD 포함)을 읽어 `Rigidbody2D.MovePosition`으로 이동.
  - 벽/장애물 충돌은 Player의 Collider2D와 타일맵의 `TilemapCollider2D` 간 물리 충돌로 처리. 에디터 설정은 `Claude/UNITY_EDITOR_SETTINGS.md` 참고.
  - `Rigidbody2D.interpolation = Interpolate` 설정으로 FixedUpdate/렌더링 주기 불일치로 인한 이동 시 떨림(jitter) 현상 방지.
  - `Animator`(`Assets/Animations/PlayerAnimation.controller`, Idle 상태 + `Move` Blend Tree(2D Freeform Directional) 두 상태, bool 파라미터 `isMoved` + float 파라미터 `MoveX`/`MoveY`)를 `Awake`에서 `GetComponent`로 캐싱. `Update`에서 `_moveInput.sqrMagnitude`가 0보다 크면 `isMoved`를 true로 설정해 Idle↔Move를 전환하고, 이동 중일 때만 `MoveX`/`MoveY`에 입력 벡터를 반영(정지 시 덮어쓰지 않아 Blend Tree가 마지막으로 바라보던 방향을 유지). `isMoved`는 즉시 false로 내려가지 않고 `_stopGraceDuration`(기본 0.1초) 동안 마지막 이동 시점을 기억했다가 유예시간이 지나야 false가 되도록 디바운스 처리됨 — WASD가 디지털 Dpad 컴포지트라 방향키를 바꿔 누를 때(예: D를 떼고 S를 누르는 사이) 한 프레임 입력이 정확히 (0,0)이 되어 Move→Idle→Move로 재진입하면 Blend Tree(Move 상태)의 재생 시간이 0으로 리셋되어 방향 전환 시마다 스프라이트가 첫 프레임부터 다시 재생되는 것처럼 보이는 문제를 방지. 파라미터 이름은 `Animator.StringToHash`로 캐싱해 매 프레임 문자열 비교를 피함. `Move` Blend Tree는 8방향 이동 클립(`Assets/Animations/Move_North.anim` 등 8개, `rucksack_*` 스프라이트 시트 기반)을 방향 단위 벡터 위치에 배치해 대각선 이동 시에도 자연스럽게 보간됨. 에디터 설정은 `Claude/UNITY_EDITOR_SETTINGS.md`의 "Player 8방향 이동 애니메이션" 항목 참고.
  - Player 본체는 더 이상 마우스 방향으로 회전하지 않음(스프라이트/애니메이션이 항상 정면 고정). 마우스 조준 회전은 `RotationAxis`(아래 항목)로 분리됨.
  - `Teleport(Vector3 position)`: 이동이 아닌 즉시 순간이동용 공개 API. `Rigidbody2D.position`을 직접 설정해 `Interpolate` 보간 잔상 없이 반영됨. `DungeonGenerator`가 던전 생성 직후 플레이어를 시작 방으로 배치할 때 사용(아래 Room 생성 알고리즘 항목 참고).
  - `PlayerBagBounce`(`Assets/Scripts/Player/PlayerBagBounce.cs`): 아이템을 주울 때(가방에 들어갈 때) 재생되는 스퀴시&스트레치 펀치 스케일 연출. `OnEnable`에서 `InventoryManager.Instance.OnInventoryChanged`(스택 추가/새 슬롯 성공 시에만 발행되는 이벤트)를 구독해, 발행될 때마다 `Coroutine`으로 `transform.localScale`을 `_bounceCurve`(기본 0→1→0 삼각형 곡선) 기준 `_bounceScale`까지 짧게(`_bounceDuration`, 기본 0.3초) 부풀렸다가 원래 크기로 되돌림(`InventoryUI`와 동일하게 `AnimationCurve` + `Coroutine` 애니메이션 패턴 재사용). `OnDisable`에서는 `InventoryGridUI`와 동일하게 `InventoryManager.Instance != null`을 확인한 뒤 구독 해제(씬 종료 시 파괴 순서 문제 방지). **주의**: 플레이어에 별도의 "가방"만 그리는 스프라이트/자식 오브젝트가 없고(`rucksack_*` 스프라이트 시트는 몸 전체가 한 장으로 그려진 걷기 애니메이션 프레임이라 가방만 따로 뗄 수 없음), Player 루트의 `transform.localScale`을 직접 애니메이션하므로 몸 전체가 짧게 통통 튀는 것으로 구현됨(자식인 `RotationAxis`/`FirePoint`도 함께 살짝 스케일됨, 0.3초 내 짧은 연출이라 조준에 감지될 정도의 영향은 없음). 나중에 가방만 별도 레이어/스프라이트로 분리되면 그 자식 오브젝트의 `transform`만 애니메이션하도록 `_bounceCurve` 등 그대로 옮기면 됨.
- **Player 조준 회전** (`Assets/Scripts/Player/RotationAxis.cs`)
  - Player의 자식 오브젝트 `RotationAxis`에 부착. 마우스 스크린 좌표를 자신의 z평면 기준 월드 좌표로 변환해 방향을 구하고 `Update`에서 자신의 `transform.rotation`만 갱신 (Player 본체의 Rigidbody2D는 건드리지 않음). `FirePoint`가 이 오브젝트의 자식으로 재배치되어, 회전축만 돌면서 총구(FirePoint)의 월드 위치/방향이 마우스를 향하게 됨. `PlayerAttack`의 공격 방향 계산 자체는 기존처럼 Player 위치 기준으로 마우스 방향을 독립적으로 계산하므로 변경 없음.
- **Camera** (`Assets/Scripts/Camera/CameraFollow.cs`)
  - `Vector3.SmoothDamp`으로 `_target`(Player) 위치를 부드럽게 추적. `_smoothTime`으로 추적 속도 조절, 카메라 Z값은 고정.
- **Enemy** (`Assets/Scripts/Enemy/Enemy.cs`, `EnemyDummy.cs`, `MeleeEnemy.cs`, `RangedEnemy.cs`, `EnemyProjectile.cs`, `EnemyProteinScoop.cs`)
  - `Enemy`: 모든 적 타입의 추상 베이스 클래스. 체력(`_maxHealth`), 이동속도(`_moveSpeed`), 공격력(`_attackPower`), 드롭 아이템 데이터(`_dropItemData`, `ItemData` 타입)를 공통으로 가짐. `TakeDamage(float)`로 피해를 받고 0 이하가 되면 `Die()`에서 `ItemManager.Instance.SpawnItemPickup(_dropItemData, transform.position)` 호출 후 `Destroy`. `TryGetPlayer(out Transform)` 보호 메서드를 공통으로 제공 — `PlayerController`가 Singleton이 아니므로 `Singleton<T>.Instance`와 동일한 지연 캐싱 방식(`FindFirstObjectByType<PlayerController>()`를 처음 필요할 때 한 번만 찾아 캐싱)으로 구현, 플레이어를 추적/조준해야 하는 모든 하위 클래스(`MeleeEnemy`/`RangedEnemy` 등)가 각자 구현하지 않고 재사용함.
  - `EnemyDummy`: `Enemy`를 상속만 하는 더미 구현체 (이동/AI 없음). 전투 시스템 테스트용.
  - `MeleeEnemy`(`Assets/Scripts/Enemy/MeleeEnemy.cs`, 근접 몬스터 공통 추상 클래스, 구 `EnemyChaser`/`EnemyWaterBottle`에서 로직 이전): `Enemy`를 상속하는 실제 이동/추적 적의 공통 뼈대. `Idle → Chase` 2상태 FSM을 `enum State` + `switch`로 구현(별도 상태 클래스 없이 한 컴포넌트 안에서 처리 — 상태별 로직이 짧아 상태 패턴으로 분리할 근거가 없음). `FixedUpdate`에서 매 틱 플레이어와의 거리로 상태를 판정: `Idle`은 `_detectionRange` 이내로 들어오면 `Chase`로 전환. `Chase`는 한 번 진입하면 거리와 무관하게 다시 `Idle`로 돌아가지 않고 `Rigidbody2D.MovePosition`으로 플레이어 방향 이동을 계속함(한 번 발견하면 놓치지 않는 의도적 설계, 추후 은신 등 별도 기믹이 명시적으로 `Chase`를 끊을 때만 `Idle`로 복귀시키는 방식으로 확장 예정 — 아직 미구현이라 현재는 `Chase`가 사실상 영구 상태). 별도의 공격 사거리 판정은 없고, 공격은 거리 기반 타이머 대신 실제 물리 접촉으로 처리 — `OnCollisionEnter2D`/`OnCollisionStay2D`에서 부딪힌 `Collider2D`의 `PlayerHealth`를 `GetComponent`로 찾아(없으면 조용히 무시) `TakeDamage(_attackPower)` 호출, `_attackInterval` 간격의 내부 타이머(`_nextAttackTime`)로 접촉 중 매 프레임 피해가 들어가지 않게 제한(`CapsuleCollider2D`가 `Is Trigger = false`라 플레이어와 실제로 물리적으로 부딪히며 이 콜백이 발생). `Rigidbody2D`가 `[RequireComponent]`로 추가 요구됨(`EnemyDummy`와 달리 물리 이동이 필요).
  - `EnemyWaterBottle`(`Assets/Scripts/Enemy/EnemyWaterBottle.cs`): `MeleeEnemy`를 상속만 하는 첫 근접 몬스터 구현체(현재는 `EnemyDummy`와 동일하게 빈 클래스 — 모든 로직이 `MeleeEnemy`에 있고 데이터/스탯만 프리팹에서 오버라이드됨). 이후 근접 몬스터가 실제로 다른 행동(돌진 등)을 필요로 할 때만 이 클래스에 오버라이드를 추가하고, 스탯만 다른 근접 몬스터는 `MeleeEnemy`를 상속하는 새 빈 클래스 + 별도 프리팹으로 추가.
  - `RangedEnemy`(`Assets/Scripts/Enemy/RangedEnemy.cs`, 원거리 몬스터 공통 추상 클래스): `Enemy`를 상속. `Idle → Chase/Attack/Retreat` 상태로 동작 — `Idle`에서 `_detectionRange` 이내로 들어오면 교전 상태로 전환되고(이후 `MeleeEnemy`와 동일하게 `Idle`로 복귀하지 않음), 교전 중에는 매 틱 `_attackRange`와 공격 쿨타임(`_nextAttackTime`)만으로 셋 중 하나를 결정: 사거리 밖(`distance > _attackRange`)이면 `Chase`(플레이어 방향 이동), 사거리 안이고 쿨타임이 끝났으면 `Attack`(이동 멈추고 `EnemyProjectile`을 플레이어 방향으로 `Instantiate` + `Init(direction, _attackPower)`, `_attackInterval`만큼 쿨타임 갱신), 사거리 안인데 쿨타임 중이면 `Retreat`(플레이어 반대 방향으로 이동해 사거리 바깥쪽 경계를 향해 후퇴). 세 상태 사이에 별도 디바운스 없이 거리/쿨타임 조건으로만 전환되므로 사거리 경계 부근에서 Chase↔Retreat 전환이 프레임 단위로 여러 번 발생할 수 있음(의도됨 — 사거리 가장자리에 붙어서 견제하는 카이팅 움직임으로 자연스럽게 보임). `Rigidbody2D`가 `[RequireComponent]`로 요구됨.
  - `EnemyProteinScoop`(`Assets/Scripts/Enemy/EnemyProteinScoop.cs`, 프로틴 스쿱, 구 `EnemyRangedDummy`에서 이름 변경): `RangedEnemy`를 상속만 하는 첫 원거리 몬스터 구현체(`EnemyWaterBottle`과 동일하게 빈 클래스).
  - `EnemyProjectile`(`Assets/Scripts/Enemy/EnemyProjectile.cs`): `RangedEnemy`가 발사하는 투사체. `Player.SwordProjectile`과 동일한 구조(Kinematic `Rigidbody2D` + `Init(Vector2 direction, float damage)`로 방향/피해량 주입, `Update`에서 등속 직선 이동, `_lifetime` 경과 시 자동 파괴)지만 역방향으로 상대의 `PlayerHealth`를 노려 `OnTriggerEnter2D`에서 `TakeDamage` 호출. `SwordProjectile`과 달리 관통하지 않고 플레이어를 맞추면 즉시 `Destroy`(적 투사체가 플레이어 한 명만 존재하는 상황에서 굳이 관통시킬 이유가 없어 단순하게 유지). `OnTriggerEnter2D`에서 `PlayerHealth`가 없을 때 상대의 `TilemapCollider2D` 유무도 확인해 벽에 맞으면 함께 `Destroy`(초기 구현은 `PlayerHealth`가 없으면 그냥 무시하고 반환해 벽을 뚫고 `_lifetime`까지 계속 날아가는 버그가 있었음 — `SwordProjectile`에도 동일한 패턴이 있으나 이번 요청 범위가 아니라 그대로 둠).
  - `Prefab_Enemy_ProteinScoop`/`Prefab_Enemy_Projectile`은 Unity 에디터가 아니라 코드로 직접 작성된 프리팹(YAML을 손으로 작성, `Prefab_Enemy_Dummy`/`Prefab_SwordProjectile` 구조를 그대로 본떠 GUID만 새로 발급)이라, 에디터로 처음 열었을 때 정상 임포트되는지 확인이 필요함 — 체크리스트는 `Claude/UNITY_EDITOR_SETTINGS.md`의 "몬스터 AI FSM" 항목 참고.
  - `EnemyManager` (`Singleton<EnemyManager>`): 적 스폰과 체력바 생성 매커니즘을 위임받음. `SpawnEnemy(Vector3)`가 `_enemyPrefab`을 생성하고, `HealthBarUI.Create`로 월드 스페이스 캔버스 아래에 체력바를 붙여줌.
- **Common** (`Assets/Scripts/Common/`)
  - `Singleton<T>`: 모든 Manager가 공통으로 사용하는 싱글턴 베이스 (CLAUDE.md의 "Managers에 Singleton 패턴 적용" 컨벤션 구현). `Instance` getter는 값이 없으면 `FindFirstObjectByType<T>()`로 씬에서 즉시 찾아 캐싱함 — 서로 다른 GameObject 간 `Awake()` 실행 순서가 보장되지 않아, 다른 매니저의 `OnEnable`이 해당 매니저의 `Awake`보다 먼저 실행되며 `Instance`를 참조할 때 `NullReferenceException`이 나는 문제를 방지.
  - `IHealthProvider`: `CurrentHealth`/`MaxHealth`를 노출하는 인터페이스. `Enemy`와 `PlayerHealth`가 구현하며, `HealthBarUI`가 이를 통해 체력 정보를 읽음.
- **UI** (`Assets/Scripts/UI/HealthBarUI.cs`)
  - World Space Canvas 하위에 생성되는 체력바. `Create(...)` 정적 팩토리로 타겟 Transform과 `IHealthProvider`를 받아 `LateUpdate`에서 위치 추적 + fillAmount 갱신. 타겟이 파괴되면 자신도 함께 파괴됨.
- **Player 체력** (`Assets/Scripts/Player/PlayerHealth.cs`)
  - `IHealthProvider` 구현. `Start()`에서 자신의 체력바를 생성. `TakeDamage`는 0 이하로 내려가지 않게 클램프만 하고 사망 처리는 아직 없음 (게임오버 흐름은 추후 결정).
- **Player 공격** (`Assets/Scripts/Player/PlayerAttack.cs`, `SwordProjectile.cs`)
  - `PlayerAttack`: New Input System의 `Player/Attack` 액션(마우스 좌클릭/터치/게임패드 버튼)이 발생하면, 마우스 스크린 좌표를 플레이어 z평면 기준 월드 좌표로 변환해 공격 방향을 계산하고 `SwordProjectile`을 생성. `_attacksPerSecond`(초당 공격 가능 횟수, 기본 1)로 공격 속도를 제한하며, `Time.time`이 `_nextAttackTime`을 넘기 전까지는 공격이 무시됨.
  - `SwordProjectile`: 지정된 방향으로 일정 속도(`_moveSpeed`)로 이동하는 투사체(검기). `Collider2D`(Trigger) + Kinematic `Rigidbody2D`로 구성되어, `OnTriggerEnter2D`에서 상대 오브젝트의 `Enemy` 컴포넌트를 찾아 `TakeDamage(float)`를 호출. 적을 맞춰도 스스로 파괴되지 않고 관통하며 계속 날아감(`_lifetime` 경과 시에만 자동 파괴). 이미 피해를 준 적은 `_hitEnemies`(`HashSet<Enemy>`)에 기록해 같은 적을 중복 히트하지 않고, 다른 적은 계속 관통하며 각각 한 번씩만 맞춤.
- **UI - Inventory** (`Assets/Scripts/UI/InventoryUI.cs`)
  - `InputSystem_Actions`의 `Player/Inventory` 액션(`<Keyboard>/e`, 단순 Press)이 발생하면 패널을 토글. 기존 `Player/Interact` 액션(`<Keyboard>/e`, Hold)과 같은 키를 공유하므로 짧게 누르면 인벤토리 토글, 길게 누르면 상호작용이라는 구도가 됨.
  - `Awake()` 시점에 인스펙터에 배치된 위치(에디터에서 화면을 가리지 않도록 미리 내려둔 위치, 예: y=-500)를 '닫힘' 위치로 간주하고, 패널 높이(`RectTransform.rect.height`)에서 `_closedPeekHeight`(기본 200, 맨 윗줄 슬롯이 살짝 보이는 높이)를 뺀 만큼 위로 올린 좌표를 '열림' 위치로 계산 (완전히 안 보이게 내리지 않고 첫 줄이 화면 아래쪽에 살짝 걸쳐 보임). 토글 시 `Coroutine` + `AnimationCurve`로 두 위치 사이를 보간해 하단→상단 슬라이드 연출. `Time.unscaledDeltaTime` 사용으로 추후 인벤토리 오픈 중 게임 일시정지 연출과도 호환.
  - 슬롯 그리드는 `InventoryGridUI`가 담당 (아래 항목 참고). 인벤토리 데이터(실제 아이템 보유 목록) 연동은 아직 없음, 추후 결정.
- **UI - Inventory Grid** (`Assets/Scripts/UI/InventoryGridUI.cs`, `InventorySlotUI.cs`)
  - `InventoryGridUI`: `_columns` × `_rows`개의 `InventorySlotUI`를 `Awake()`에서 `_slotPrefab`으로부터 `_slotParent`에 동적 생성 (코드 기본값은 6×4지만, 실제 씬 인스턴스는 인스펙터에서 8×4=32칸으로 오버라이드됨). 실제 격자 배치는 `_slotParent`에 붙은 Unity `GridLayoutGroup`(에디터 설정)이 담당하고, 코드는 개수만큼 인스턴스화하는 역할만 함. `OnEnable`에서 `InventoryManager.Instance.OnInventoryChanged` 이벤트를 구독해 `Refresh()`로 슬롯을 갱신(스택 인덱스 `i` < `Stacks.Count`면 `SetItem(icon, count)`, 아니면 `Clear()`). `OnDisable`에서는 구독 해제 전 `InventoryManager.Instance != null`을 확인함 — 씬 종료/플레이 모드 정지 시 오브젝트 파괴 순서가 보장되지 않아 `InventoryManager`가 먼저 파괴된 상태일 수 있기 때문(이 경우를 대비하지 않으면 간헐적으로 `NullReferenceException` 발생). `Slots`(읽기 전용)로 슬롯 목록도 노출.
  - `InventorySlotUI`: 슬롯 하나의 아이콘 + 개수 표시를 담당. `SetItem(Sprite, int)`로 아이콘과 개수 텍스트(`TextMeshProUGUI`, `com.unity.ugui` 2.0에 TMP가 내장되어 있어 별도 패키지 추가 불필요)를 함께 갱신 (아이템이 없거나 개수가 0이면 아이콘/텍스트 모두 비활성화), `Clear()`로 비우기.
  - 참고: 기준 해상도가 1080×1920(세로)에서 1920×1080(가로 FHD)으로 변경됨. `Claude/UNITY_EDITOR_SETTINGS.md`의 모든 UI 크기는 가로 기준으로 갱신됨.
- **Item** (`Assets/Scripts/Item/`)
  - `ItemData`: 모든 아이템 데이터의 추상 베이스 `ScriptableObject`. `_itemIcon`(Sprite) + `_isStackable`(bool, 기본 true)을 보유 (Enemy/EnemyDummy와 동일한 부모-자식 구조). `IsStackable`이 false인 아이템은 같은 아이템이라도 스택에 합쳐지지 않고 항상 새 슬롯을 차지함(`InventoryManager.AddItem` 참고).
  - `SwordItemData`: `ItemData`를 상속만 하는 검 아이템 데이터 (`[CreateAssetMenu]`로 애셋 생성 가능). 실제 데이터 애셋은 `Assets/ScriptableObjects/Items/Sword.asset`.
  - `ItemPickup`: 월드에 놓이는 범용 아이템 픽업. `Awake`에서 `Collider2D`를 트리거로 설정하고 `_itemData.ItemIcon`을 `SpriteRenderer`에 반영. `Init(ItemData)`로 스폰 시점에 데이터를 주입할 수 있어 아이템별 프리팹 없이 하나의 프리팹(`Assets/Prefabs/ItemPickup.prefab`)을 재사용. `OnTriggerEnter2D`에서 `PlayerController`를 감지하면 `InventoryManager.Instance.AddItem(_itemData)`를 호출하고, 성공(용량 여유 있음)한 경우에만 `Destroy`. 인벤토리가 가득 찬 경우 픽업은 월드에 그대로 남음.
  - `ItemManager` (`Singleton<ItemManager>`): `_itemPickupPrefab`을 보유하고 `SpawnItemPickup(ItemData, Vector3)`로 픽업을 생성 + `Init` 호출. `Enemy.Die()`가 여기에 위임해 적 처치 시 아이템을 드롭.
  - `InventoryManager` (`Singleton<InventoryManager>`): 보유 아이템을 `InventoryStack`(아이템 + 개수) 목록으로 관리하는 순수 데이터 매니저. `_capacity`(슬롯 수 상한, 기본 32)와 `_maxStackCount`(스택당 최대 개수, 기본 99)로 제한. `AddItem(ItemData)`는 `item.IsStackable`이 true일 때만 같은 아이템의 스택 중 아직 99 미만인 것을 찾아 `Count`를 늘리고(스택 불가 아이템은 이 탐색 자체를 건너뜀), 그 외에는 슬롯 여유가 있을 때만 새 스택(`Count = 1`)을 추가, 아니면 `false` 반환. 성공 시 `OnInventoryChanged` 이벤트 발행. UI(`InventoryGridUI`)는 이 이벤트를 구독해 렌더링만 담당하고, `ItemPickup` 등 데이터 변경 주체는 UI를 직접 참조하지 않음 (이벤트 기반 결합도 최소화).
  - `InventoryStack`: `ItemData Item`(읽기 전용) + `int Count`만 갖는 순수 데이터 클래스. UI/매니저가 공유하는 최소 단위.
- **Room** (`Assets/Scripts/Room/RoomController.cs`, `Door.cs`, `RoomManager.cs`)
  - `RoomController`: 방 전체를 덮는 `Collider2D`(Is Trigger 체크 필요)를 가진 오브젝트에 부착. `OnTriggerEnter2D`에서 상대의 `PlayerController` 컴포넌트를 확인해 플레이어 진입을 감지하고, 아직 활성화/클리어되지 않은 상태(`_isActive`/`_isCleared` 모두 false)이면서 `RoomManager.Instance.TryStartRoom(this)`가 허가할 때만 `StartEncounter()`를 실행(전역에 이미 진행 중인 다른 방이 있으면 무시됨). `StartEncounter()`는 `_pendingCount`(스폰 대기 + 생존 합)를 `_enemySpawnPoints.Length`로 초기화한 뒤, **스폰 포인트가 0개면 죽일 적이 없어 `HandleEnemyDied`가 절대 호출되지 않으므로 문을 닫지 않고 바로 `ClearRoom()`을 호출해 종료**(Start/Tent처럼 전투 없는 방에서 문이 영구히 닫힌 채 플레이어가 갇히는 것을 방지). 1개 이상이면 `_doors`(연결된 `Door[]`)를 모두 `Close()`하고, 스폰 포인트마다 `SpawnAfterDelay` 코루틴을 시작해 각 스폰 지점에 지정된 `SpawnDelay`만큼 기다린 뒤 `EnemyManager.Instance.SpawnEnemy(prefab, position)`로 몬스터를 생성하고 `Enemy.OnDied`를 구독. 스폰 지연 중에는 아직 생성되지 않은 적도 "처리해야 할 적"으로 셈해야 하므로(먼저 스폰된 적이 죽었다고 방을 성급히 클리어 처리하면 안 됨) `_aliveEnemies`(생존 중) 개수가 아니라 `_pendingCount`(각 사망마다 1씩 감소)가 0이 됐을 때 `ClearRoom()`을 호출. `ClearRoom()`은 문을 전부 `Open()`하고 `_isCleared = true`로 영구 고정(재입장해도 다시 스폰되지 않음, 젤다식 던전 방 패턴), `_stairs`(`GameObject`, 클리어 후 다음 층으로 가는 계단이 있는 방에만 연결 — 보통 보스 방)가 있으면 `SetActive(true)`로 드러낸 뒤 `RoomManager.Instance.NotifyRoomCleared(this)`로 전역 잠금을 해제. `_floorVisual`(`Transform`, `FloorVisual` 프로퍼티로 노출): 바닥 타일맵(또는 그 부모) 참조 — 방향성 없는 바닥 아트가 방 자체의 회전(아래 Room 생성 알고리즘 항목 참고)과 무관하게 항상 정방향으로 보이도록 `DungeonGenerator`가 역회전시키는 대상. 문 위치가 걸린 벽 타일맵은 이 필드에 연결하지 않고 방과 함께 그대로 회전해야 함(바닥/벽은 반드시 별도 Tilemap 자식으로 분리).
  - `Staircase`(`Assets/Scripts/Room/Staircase.cs`): `_stairs`로 연결되는 실제 계단 오브젝트에 부착(`Collider2D` Is Trigger 필요, 프리팹은 처음엔 비활성 상태로 배치). `OnTriggerEnter2D`에서 `PlayerController`를 감지하면 `_isTriggered` 플래그로 중복 트리거만 막고(같은 프레임에 다음 던전 생성이 시작되며 이 오브젝트를 포함한 이전 던전 전체가 곧 파괴되므로 별도 리셋 불필요) `DungeonGenerator.Instance.GenerateNextDungeon()`을 호출.
  - `RoomManager` (`Singleton<RoomManager>`): "현재 진행 중인 방" 하나만 저장하는 전역 게이트. `TryStartRoom(RoomController)`은 진행 중인 방이 없을 때만 그 방을 현재 방으로 등록하고 true를 반환(있으면 false, 시작 거부). `NotifyRoomCleared(RoomController)`는 그 방이 현재 등록된 방일 때만 잠금을 해제. "맵 전체에서 전투방은 동시에 하나만 진행될 수 있다"는 게임 규칙을 강제하며, 이 규칙 덕분에 인접한 두 방이 문 하나를 공유해도(양쪽 `RoomController._doors`에 같은 `Door` 인스턴스를 넣어도) 한쪽이 아직 진행 중인데 다른 쪽이 먼저 열려버리는 문제가 구조적으로 발생하지 않음(애초에 두 방이 동시에 활성화될 수 없으므로).
  - `EnemySpawnPoint`: 스폰 지점 오브젝트(기존에는 시각화용 스프라이트만 있던 빈 오브젝트)에 부착하는 순수 데이터 컴포넌트. `_enemyPrefab`(`Enemy`, 이 지점에서 스폰할 적 프리팹)과 `_spawnDelay`(방 활성화 시점 기준 스폰까지 대기 시간, 초)를 인스펙터에서 지정. `EnemyManager.SpawnEnemy(Enemy, Vector3)` 오버로드가 추가되어(기존 `SpawnEnemy(Vector3)`는 매니저 자신의 `_enemyPrefab`을 쓰는 채로 이 오버로드에 위임) 스폰 지점마다 서로 다른 적 프리팹을 스폰할 수 있음.
  - `Door`: `Collider2D`(비-트리거, 평소 통행을 막는 벽 역할) + 선택적 `SpriteRenderer`를 가진 프리팹. `Open()`은 콜라이더를 비활성화해 통과 가능하게 하고 스프라이트 색상 알파를 `_openAlpha`(기본 0.3)로 낮춰 반투명하게 표시하며, `Close()`는 콜라이더를 다시 켜고 알파를 `Awake()` 시점에 캐싱해둔 원래 값(`_closedAlpha`, 보통 1)으로 복원. `Awake()`에서 자기 자신을 자동으로 `Open()` 상태로 초기화하므로 별도 에디터 설정 없이 항상 "열림"으로 시작함(방 진입 시 `RoomController`가 `Close()` 호출). 인접한 두 방이 통로를 공유하는 경우, `Door` 인스턴스 하나를 양쪽 `RoomController`의 `_doors` 배열에 함께 등록하면 됨(문마다 별도로 만들 필요 없음).
  - `Enemy`에 `event Action<Enemy> OnDied`가 추가되어(`Enemy.cs`), `Die()`에서 `Destroy(gameObject)` 직전에 발행됨. `RoomController`처럼 몬스터 처치를 구독해야 하는 시스템이 `Update`에서 매 프레임 생존 여부를 폴링하지 않고 이벤트로만 알 수 있게 함.
- **Room 생성 알고리즘** (`Assets/Scripts/Room/Generation/`, `Assets/Scripts/Room/DungeonGenerator.cs`)
  - 아이작(Binding of Isaac) 스타일로 특수 방(Boss → Tent 순)을 먼저 배치한 뒤 목표 개수만큼 일반 방으로 채우는 절차적 던전 레이아웃 생성. 씬/프리팹과 완전히 무관한 순수 C# 알고리즘(`RoomGraphGenerator`)과, 그 결과를 실제 프리팹으로 배치하는 MonoBehaviour(`DungeonGenerator`)로 분리됨.
  - `Direction`(North/East/South/West) + `DirectionUtility`(`Opposite()`, `ToVector2Int()`): 그리드 좌표계 이동/반대 방향 계산 공용 유틸.
  - `RoomType`: `Start`/`Normal`/`Boss`/`Tent`. `RoomNode`: 그리드 좌표 + 타입 + 연결된 `Direction` 집합만 갖는 순수 데이터 클래스(생성 알고리즘 전용, `MonoBehaviour` 아님).
  - `RoomGenerationSettings`(`[Serializable]`): `GridRadius`(그리드 반경, 기본 2 → 5x5), `TargetRoomCount`(Start/Boss/Tent 포함 총 목표 방 개수, 기본 10), `MinSpecialRoomDistance`(특수 방이 분기점에서 떨어져야 하는 최소 칸 수, 기본 2), `Seed`(0이면 매번 랜덤).
  - `RoomGraphGenerator.Generate(RoomGenerationSettings)`: (0,0)에 Start 배치 → Boss 배치(랜덤 워크로 경로를 만들고 마지막 칸만 Boss, 중간 경유 칸은 Normal로 등록해 통로 역할) → Tent도 동일 방식으로 배치(단, Boss/Tent 자신은 분기 출발점 후보에서 제외해 항상 막다른 방 형태 유지) → 목표 개수에 도달할 때까지 Boss/Tent가 아닌 배치된 방 중 빈 인접 칸이 있는 곳을 무작위로 골라 일반 방을 하나씩 붙여 확장. 특수 방 배치/확장이 막혀 목표 개수에 못 미치면 최대 50회까지 시드를 바꿔 처음부터 재시도.
  - `RoomShape`(`DeadEnd`/`Straight`/`Corner`/`TJunction`/`Cross`) + `RoomShapeUtility.TryClassify(Connections, out shape, out rotationDegrees)`: 절대 방향 연결 집합(예: {North, East})을 문 개수/배치 패턴 카테고리와, 그 카테고리의 기준(0도, 무회전) 프리팹을 몇 도(0/90/180/270) 회전해야 실제 연결과 일치하는지로 변환하는 순수 C# 유틸(생성 알고리즘 전용). 기준(0도) 문 배치: `DeadEnd`=North, `Straight`=North+South, `Corner`=North+East, `TJunction`=North+West+East(South만 막힘), `Cross`=전방향. 2연결은 반대 방향 쌍이면 `Straight`, 인접 방향 쌍이면 `Corner`로 세분화. `Direction`은 North→East→South→West 순(화면 기준 시계 방향)으로 정의돼 있지만 `DungeonGenerator`가 적용하는 `Quaternion.Euler(0,0,rotationDegrees)`는 Unity에서 양수 Z 회전이 화면 기준 반시계 방향이라, 내부 회전 계산(`RotateForPositiveZRotation`)은 enum 인덱스를 더하지 않고 뺀다(이 부호를 반대로 하면 셰이프 판정 자체는 통과하지만 실제 배치 각도가 90도 단위로 어긋나는 버그가 생김 — 최초 구현 때 실제로 발생했던 버그). Boss/Tent는 `RoomGraphGenerator` 설계상 항상 연결이 1개(막다른 방)로 고정되므로 항상 `DeadEnd`로 분류됨 — 특수 방 프리팹은 문 방향이 어디든 이 회전 계산 덕분에 자동으로 실제 연결 방향에 맞춰짐.
  - `RoomShapePrefabSet`(`[Serializable]`, `Assets/Scripts/Room/RoomShapePrefabSet.cs`): `RoomShape` 카테고리별 `RoomController[]` 후보군을 갖고 `GetRandomPrefab(RoomShape)`로 그중 무작위 하나를 반환. Start/Normal처럼 칸마다 연결 개수/패턴이 달라지는 타입에 사용(카테고리별로 여러 아트 variant 등록 가능).
  - `DungeonGenerator`(`Singleton<DungeonGenerator>`, `EnemyManager`와 동일하게 프리팹 참조 보유 + `[ContextMenu("Generate Dungeon")]` 테스트 훅): `RoomGraphGenerator`의 결과 그래프를 순회하며 각 칸의 `Connections`를 `RoomShapeUtility.TryClassify`로 셰이프+회전각을 구한 뒤, 타입별 프리팹(`_startRoomPrefabs`/`_normalRoomPrefabs`는 `RoomShapePrefabSet`, `_bossRoomPrefab`/`_tentRoomPrefab`은 항상 `DeadEnd` 셰이프라 단일 `RoomController`)을 그리드 좌표 × `_cellSize`(기본 26, 방 간격 4칸 기준) 위치에 계산된 회전값(`Quaternion.Euler(0,0,rotationDegrees)`)으로 Instantiate. Instantiate 직후 `room.FloorVisual`이 있으면 그 월드 회전을 `Quaternion.identity`로 되돌려, 방 자체는 문 방향에 맞춰 회전하되 바닥 타일 아트만 항상 정방향으로 보이게 함(벽 타일맵은 `FloorVisual`이 아니므로 방과 함께 회전 유지, 문 위치가 실제 연결 방향과 계속 일치). 각 연결 엣지(중복 처리 방지)마다 두 방 중점에 `Prefab_Door`(로컬 스케일 4×1, 남북 연결 기준 X축이 길이 4칸 — 동서 연결이면 90도 회전해서 축이 뒤바뀜)를 Instantiate하고 양쪽 방의 door 목록에 공유 등록, 마지막에 각 `RoomController.Initialize(Door[])`로 주입. 셰이프 분류 실패(이론상 발생 안 함, 그래프 생성 알고리즘이 항상 1~4개의 유효한 연결만 만듦)는 `InvalidOperationException`으로 즉시 드러냄. `_player`(`PlayerController`)가 연결돼 있으면 모든 방/문 배치가 끝난 뒤 그래프에서 `RoomType.Start`인 칸을 찾아 그 방의 월드 좌표로 `_player.Teleport(...)`를 호출해 플레이어를 시작 방에 배치. `Start()`는 `Generate()`를 직접 부르지 않고 `GenerateWithLoadingScreen()` 코루틴을 실행함 — `Generate()` 자체는 코루틴 없이 한 프레임 안에 즉시 끝나기 때문에, `_loadingScreen`(풀스크린 UI `GameObject`, 씬에는 `Canvas_ScreenSpace` 하위 `LoadingScreen`)을 켜고 같은 프레임에 바로 끄면 화면에 한 번도 표시되지 않고 사라지는 문제가 있어, `_minLoadingDuration`(기본 1초)만큼 `WaitForSeconds`로 최소 노출 시간을 보장한 뒤 끔(생성이 그보다 오래 걸리면 추가 대기 없이 바로 끔). `[ContextMenu("Generate Dungeon")]`은 로딩화면 없이 `Generate()`를 바로 실행하는 에디터 수동 재생성 테스트용으로 유지. `GenerateNextDungeon()`(공개 메서드): `Staircase`처럼 다음 던전으로 넘어가야 하는 외부 트리거가 호출하는 진입점, `Start()`와 동일하게 `GenerateWithLoadingScreen()` 코루틴을 실행. `Generate()`는 맨 앞에서 `ClearExistingDungeon()`을 호출해 이전 던전을 정리한 뒤 새로 생성함 — 자신의 자식(이전 방/문)을 전부 `Destroy`하는 것은 물론, `EnemyManager.SpawnEnemy`/`ItemManager.SpawnItemPickup`이 부모 없이 씬 루트에 스폰하는 몬스터/아이템 드롭까지 `FindObjectsByType`으로 찾아 같이 파괴함(이전 층에서 안 들어간 방의 몬스터/아이템이 다음 층까지 남지 않도록). 이 정리 로직 덕분에 재생성을 여러 번 호출해도(초기 생성, 계단을 통한 다음 층 생성, 에디터 수동 재실행 모두) 항상 깨끗한 상태에서 시작함.
  - `RoomController.Initialize(Door[] doors)`(추가): 인스펙터에서 미리 door를 연결해둔 기존 수동 배치 방식은 그대로 유지하고, 프로시저럴 스폰 시에만 이 API로 런타임 주입하는 additive 변경.
  - 실제 방 타일맵 아트/프리팹(Start/Normal/Boss/Tent 타입별 `RoomController` 프리팹, N/E/S/W 문 소켓 위치)은 아직 없음 — Unity 에디터에서 수동 제작 필요, 체크리스트는 `Claude/UNITY_EDITOR_SETTINGS.md`의 "Room 프리팹 (DungeonGenerator)" 항목 참고.

## Pending Tasks (할 일)
- (완료) 몬스터 AI 상태(FSM): `Enemy` 하위에 `MeleeEnemy`/`RangedEnemy` 두 갈래 추상 클래스로 정리됨. 위 Enemy 항목 참고. `MeleeEnemy`는 `EnemyWaterBottle`, `RangedEnemy`는 `EnemyProteinScoop`으로 각각 프리팹까지 제작 완료. 남은 확인 항목은 `Claude/UNITY_EDITOR_SETTINGS.md`의 "몬스터 AI FSM" 체크리스트 참고(특히 `EnemyProteinScoop` 관련 프리팹은 에디터 밖에서 만들어져 첫 임포트 확인이 필요함).
- (예정) 보스 몬스터: 보스마다 `Enemy` 바로 하위에 별도 클래스로 두기로 논의됨(스킬 등 행동이 보스마다 크게 갈릴 것으로 예상되어 `MeleeEnemy`/`RangedEnemy`처럼 공유 로직을 위한 중간 추상 클래스는 만들지 않음). 실제 보스 로직/프리팹은 아직 착수 전.

## Change History
| Commit | Description |
|---|---|
| 972b9d0 | PlayerController 추가 (WASD 이동 + Rigidbody2D/Tilemap 충돌) |
| a343679 | CameraFollow 추가 (SmoothDamp 기반 부드러운 추적) |
| d08a47c | Rigidbody2D 보간 적용으로 이동 시 떨림 현상 수정 |
| 0e240b1 | EnemyDummy 추가 (체력/피격/사망 처리) |
| 4865547 | Enemy 베이스 클래스로 리팩터링 (체력/이동속도/공격력/드롭아이템 공통화) |
| 65cd8aa | World Space 체력바(HealthBarUI) + EnemyManager 추가, Singleton/IHealthProvider 공통화 |
| 50c4c6e | EnemyManager에 인스펙터 호출용 Spawn Enemy 컨텍스트 메뉴 추가 |
| eaef2e5 | PlayerAttack + SwordProjectile 추가 (마우스 클릭 방향 검기 발사, 피격 시 Enemy.TakeDamage 호출) |
| 8eb9fe2 | SwordProjectile의 Adbagture.Enemy 네임스페이스/Enemy 클래스명 충돌(CS0118) 컴파일 오류 수정 |
| ec4ac12 | PlayerController에 이동 방향 회전(Rigidbody2D.MoveRotation) 기능 추가 |
| e3dd796 | PlayerController 회전 기준을 이동 방향에서 마우스 커서 방향으로 변경 |
| 763aa49 | PlayerAttack에 초당 공격 가능 횟수(_attacksPerSecond) 기반 공격 속도 제한 추가 |
| 450ea7d | ItemData(부모)/SwordItemData(자식) ScriptableObject 구조 추가, Sword 아이템 데이터 애셋 생성 |
| 7e00144 | Enemy 드롭 아이템을 ItemData(SO) 기반으로 변경, 범용 ItemPickup 프리팹 + ItemManager 추가 |
| 13bd5b3 | 인벤토리 패널 하단 슬라이드 업 연출(InventoryUI, Player/Inventory 액션) 추가 |
| 29e8049 | 기준 해상도 1920×1080(가로 FHD) 전환, 인벤토리 슬롯 그리드(InventoryGridUI/InventorySlotUI, 6×4) 추가 |
| 8181367 | 인벤토리 슬롯 8×4=32칸 씬 반영, 닫힘 시 맨 윗줄 슬롯이 보이도록 InventoryUI에 _closedPeekHeight 추가 |
| a2ed096 | InventoryManager 추가(아이템 획득 → 인벤토리 데이터 연동, 이벤트 기반), ItemPickup/InventoryGridUI가 이를 구독하도록 연결 |
| 38c37d6 | InventoryUI 위치 계산 기준 반전: 인스펙터 위치를 '닫힘' 기준으로 삼고 '열림' 위치를 위로 계산하도록 수정 (에디터에서 화면 안 가리게 패널을 y=-500으로 미리 내려둔 것에 맞춤) |
| 918b754 | 인벤토리 아이템 스택(InventoryStack) 도입, 같은 아이템 최대 99개까지 겹치고 슬롯에 개수 표시 |
| 3e2fa12 | InventorySlotUI 개수 텍스트를 레거시 Text에서 TextMeshProUGUI로 변경 |
| c0537e0 | ItemPickup 아이템 획득 로그 제거, InventorySlot 프리팹 CountText 연결 등 에디터 설정 반영 |
| ef12144 | PlayerController에 Animator 연동 추가, isMoved bool로 Idle/Move 애니메이션 전환 (PlayerAnimation.controller) |
| 63c63d7 | Singleton.Instance가 Awake 실행 순서에 관계없이 FindFirstObjectByType으로 자가 복구하도록 수정 (InventoryGridUI.OnEnable NullReferenceException 해결) |
| 89b5ce8 | PlayerController에서 마우스 방향 회전 로직 제거, RotationAxis(신규) 자식 오브젝트가 FirePoint만 회전하도록 분리 |
| 2756018 | SwordProjectile이 적을 맞춰도 파괴되지 않고 관통하도록 변경, HashSet으로 같은 적 중복 히트 방지 |
| b263927 | InventoryGridUI.OnDisable에서 InventoryManager null 체크 추가 (씬 종료 시 간헐적 NullReferenceException 해결) |
| 6c4bab4 | 방 전체 트리거 기반 Door/RoomController 시스템 추가 (입장 시 문 닫힘+몬스터 스폰, 전멸 시 문 영구 개방), Enemy에 OnDied 이벤트 추가 |
| dc6a050 | RoomManager 추가로 전투방이 맵 전체에서 동시에 하나만 진행되도록 게이팅 (TryStartRoom/NotifyRoomCleared) |
| 1c04a68 | Door가 SpriteRenderer 비활성화 대신 알파값으로 열림/닫힘을 표현하도록 변경, Awake에서 자동으로 Open() 상태로 초기화 |
| b6acc24 | EnemySpawnPoint 추가로 스폰 지점마다 적 프리팹/스폰 지연 지정 가능, RoomController가 코루틴 기반으로 지연 스폰 처리 |
| cf41d3d | 8방향 이동 스프라이트/애니메이션 클립 추가, PlayerController가 MoveX/MoveY 파라미터로 Move Blend Tree(2D Freeform Directional)에 이동 방향 전달 |
| 95e9855 | 방향키 전환 시 입력이 잠깐 (0,0)이 되어 Move→Idle→Move로 재진입하며 애니메이션이 처음부터 재생되는 문제를 isMoved 디바운스(_stopGraceDuration)로 수정 |
| 80f724e | ItemData에 IsStackable(_isStackable) 변수 추가, InventoryManager.AddItem이 스택 불가 아이템은 새 슬롯을 쓰도록 반영 |
| 3a78566 | 아이작 스타일 특수 방(Boss->Tent) 우선 배치 후 일반 방으로 채우는 순수 C# 던전 생성 알고리즘(RoomGraphGenerator) + 실제 프리팹 배치(DungeonGenerator) 추가, RoomController에 런타임 door 주입용 Initialize 추가 |
| aabc67f | RoomShapeUtility로 방의 연결 방향 집합을 문 개수/배치 패턴(DeadEnd/Straight/Corner/TJunction/Cross)+회전각으로 분류, DungeonGenerator가 이 값으로 프리팹을 자동 회전 배치하도록 변경(Boss/Tent 문 방향도 자동으로 맞춰짐), Start/Normal 프리팹 참조를 RoomShapePrefabSet로 교체 |
| 9e34672 | RoomShapeUtility 회전 방향 계산 버그 수정(Quaternion.Euler 양수 Z회전이 Unity에서 반시계 방향인데 시계 방향으로 잘못 가정), TJunction 기준 문 배치를 North+West+East(South 막힘)로 수정 |
| eccd1fc | RoomController에 _floorVisual 필드 추가, DungeonGenerator가 방 회전 배치 직후 이 Transform의 월드 회전만 되돌려 바닥 타일 아트가 항상 정방향으로 보이게 함(벽 타일맵은 대상 제외, 방과 함께 회전 유지) |
| 33264f9 | 스폰 포인트가 0개인 방(Start/Tent 등) 진입 시 문이 영구히 닫힌 채 플레이어가 갇히던 버그 수정, StartEncounter()가 즉시 ClearRoom() 호출하도록 변경 |
| 342df98 | 방 사이 간격을 3칸에서 4칸으로 늘림(DungeonGenerator._cellSize 25->26), Prefab_Door 크기를 4x1로 확대해 넓어진 통로를 정확히 막도록 함 |
| dc1ba96 | DungeonGenerator.Start()에서 Generate() 자동 호출, 그래프의 Start 방 좌표로 PlayerController.Teleport() 호출해 플레이어를 시작 방에 자동 배치 |
| 2b6ba14 | 던전 생성 시작 시 최소 1초 로딩화면(Canvas_ScreenSpace/LoadingScreen)으로 화면을 가리도록 추가, DungeonGenerator.Start()가 GenerateWithLoadingScreen 코루틴으로 최소 노출 시간 보장 |
| 21eb23c | RoomController에 _stairs 필드 추가(ClearRoom 시 활성화), Staircase 컴포넌트가 플레이어 진입 시 DungeonGenerator.GenerateNextDungeon() 호출하도록 추가, Generate()가 ClearExistingDungeon()으로 이전 던전의 방/문/몬스터/아이템을 정리한 뒤 재생성하도록 변경 |
| 6d03638 | Prefab_Staircase 생성 및 Prefab_Room_Boss에 배치/RoomController._stairs 연결(에디터 수동 설정 반영), 누락됐던 Staircase.cs.meta 커밋, UNITY_EDITOR_SETTINGS.md 완료 체크리스트 정리 중 남은 문장 조각 제거 |
| f688090 | EnemyChaser 추가: Enemy를 상속하는 Idle→Chase→Attack FSM 기반 이동/추적 적 구현 |
| a2a2576 | EnemyChaser를 EnemyWaterBottle로 이름 변경(스크립트+프리팹), 공격 판정을 사거리 타이머에서 물리 접촉(OnCollisionEnter2D/Stay2D) 기반으로 변경 |
| 2c00141 | Enemy 하위에 MeleeEnemy/RangedEnemy 추상 클래스 분리 추가(Enemy.TryGetPlayer 공용화), EnemyWaterBottle을 MeleeEnemy 상속 빈 구현체로 축소, RangedEnemy용 EnemyProjectile 투사체 추가 |
| 8e48dd8 | 첫 원거리 몬스터 EnemyRangedDummy(RangedEnemy 상속 빈 구현체) 추가, Prefab_Enemy_RangedDummy/Prefab_Enemy_Projectile 프리팹 제작 및 상호 연결 |
| c4098a5 | EnemyRangedDummy를 EnemyProteinScoop(프로틴 스쿱)로 이름 변경(스크립트+프리팹, GUID 유지) |
| aa7e195 | Prefab_Room_Boss에 Prefab_Enemy_Dummy를 임시 참조하는 EnemySpawnPoint (1) 추가(에디터 반영) |
| 7228779 | PlayerBagBounce 추가(아이템 획득 시 펀치 스케일 연출), EnemyProjectile이 벽(TilemapCollider2D)에 맞으면 파괴되도록 수정 |
| 1fb3544 | Prefab_Enemy_ProteinScoop _attackRange 값 조정(5 -> 10, 에디터 반영) |
