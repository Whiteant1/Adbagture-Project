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


## 소비 아이템 5종 (체력 회복 / 다음 방 한정 버프)
`ItemData` 하위에 효과별 재사용 가능한 클래스 4개(`HealItemData`, `AttackPowerBuffItemData`, `AttackSpeedBuffItemData`, `CritChanceBuffItemData`)를 추가하고, `Assets/ScriptableObjects/Items/`에 아이템 5개 에셋(`RedWaterBottle`, `Dumbbell`, `Book`, `Laptop`, `Scissors`)을 코드로 직접 생성했습니다. 아이콘 스프라이트는 준비되어 있지 않아 비워뒀고(`_itemIcon: {fileID: 0}`), Player에는 `PlayerCombatStats`(공격력/공속/치명타 관리) 컴포넌트를 새로 부착했습니다.

## 몬스터 4종 (아령/책/가위 근접, 노트북 원거리)
`EnemyWaterBottle`/`EnemyProteinScoop` 패턴을 그대로 따라 `EnemyDumbbell`/`EnemyBook`/`EnemyScissors`(`MeleeEnemy` 상속)와 `EnemyLaptop`(`RangedEnemy` 상속) 빈 구현체를 추가하고, `Prefab_Enemy_Dumbbell`/`Prefab_Enemy_Book`/`Prefab_Enemy_Scissors`/`Prefab_Enemy_Laptop` 프리팹을 코드로 직접 생성했습니다. 각 프리팹의 `_dropItemData`는 같은 이름의 소비 아이템 에셋(`Dumbbell`/`Book`/`Scissors`/`Laptop.asset`)으로 이미 연결해뒀습니다 — 처치 시 해당 아이템을 드롭합니다. 스프라이트는 `Prefab_Enemy_Dummy`와 동일한 자리표시자(원형)에 색만 다르게 입혀뒀습니다.

- [ ] Unity 에디터에서 씬을 열어 `EnemyDumbbell`/`EnemyBook`/`EnemyScissors`/`EnemyLaptop` 스크립트와 4개 프리팹이 오류 없이 임포트되는지 확인
- [ ] 4개 프리팹에 실제 아이콘/스프라이트(아령, 책, 가위, 노트북 아트) 연결 — 현재는 `Prefab_Enemy_Dummy`와 같은 원형 자리표시자에 색만 다름
- [ ] `Prefab_Enemy_Laptop`의 `_projectilePrefab`이 기존 `Prefab_Enemy_Projectile`을 그대로 참조 중 — 노트북 전용 투사체 아트/이펙트가 필요하면 별도 프리팹으로 교체
- [ ] 던전 방(`EnemySpawnPoint`)에 4개 프리팹을 배치해 실제로 스폰/전투/드롭이 정상 동작하는지 확인(현재는 스크립트+프리팹만 생성됐고 어떤 방에도 아직 배치되지 않음)
- [ ] Play 모드 → 근접 3종(아령/책/가위)이 `MeleeEnemy` FSM대로 감지 범위 진입 시 추적/접촉 데미지를 주는지, 원거리(노트북)가 `RangedEnemy` FSM대로 사거리 유지하며 투사체를 발사하는지 확인
- [ ] 처치 시 콘솔에 드롭 로그가 뜨고 매칭되는 아이템이 실제로 드롭되는지 확인(아령→아령 아이템, 책→책 아이템, 가위→가위 아이템, 노트북→노트북 아이템)

