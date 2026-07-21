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
| StatusEffectBar | Screen Space | 300 × 100 | `Canvas_ScreenSpace` 하위, 하단 중앙 고정(bottom-anchor, 바닥에서 190px 위 — `UI_Inventory`의 닫힘 peek 높이 160px보다 위). `StatusEffectBarUI` 부착, Horizontal Layout Group으로 아이콘 자동 정렬 |
| Prefab_StatusEffectIcon | Screen Space | 80 × 80 | `StatusEffectIconUI` 부착. 아이콘 Image(80×80) + 남은시간 텍스트 |
| Prefab_StatusEffectIcon/RemainingTimeText | Screen Space | 40 × 24 | 아이콘 우하단 정렬, 남은 지속시간(초)을 정수로 표시 |

## 상태이상 시스템 (Wet / ZipperTangle / Torn)
- [ ] GameScene Player 오브젝트에 `PlayerStatusEffects` 컴포넌트 추가 (`PlayerController`/`PlayerCombatStats`와 같은 오브젝트, `[RequireComponent]`로 자동 요구됨)
- [ ] `Canvas_ScreenSpace` 하위에 `StatusEffectBar`(300×100) 생성 - 하단 중앙 고정, `UI_Inventory` peek 영역(160px)보다 위(바닥에서 190px)
- [ ] `Prefab_StatusEffectIcon`(80×80) 제작 - `Image`(아이콘) + `TextMeshProUGUI`(RemainingTimeText, 40×24, 우하단) 자식 구성, `StatusEffectIconUI`에 두 참조 연결
- [ ] `StatusEffectBar`에 `StatusEffectBarUI` 부착 후 `_statusEffects`(Player의 `PlayerStatusEffects`), `_iconPrefab`(`Prefab_StatusEffectIcon`), `_iconParent`(자기 자신 또는 Horizontal Layout Group 붙은 자식) 연결
- [ ] `_iconEntries` 배열에 `Wet`/`ZipperTangle`/`Torn` 3개 항목을 추가하고 각각 아이콘 스프라이트 연결 (아이콘 아트는 자리표시자로 시작 가능)
- [ ] `Prefab_Enemy_Scissors`의 `EnemyScissors._tornDebuffChance` 확인/튜닝 (기본 0.5)
- [ ] `PlayerStatusEffects`의 각 수치(`_wetDuration` 3초/`_wetMoveSpeedMultiplier` 0.7, `_zipperTangleDuration` 3초/`_zipperTangleAttackSpeedMultiplier` 0.7, `_tornDuration` 5초/`_tornTickInterval` 1초/`_tornChancePerTick` 0.2)는 기본값으로 구현됨 - 밸런스 확정 시 Player 인스펙터에서 조정
- [ ] ZipperTangle은 아직 담당 몬스터가 정해지지 않음 - 추후 몬스터가 정해지면 해당 `MeleeEnemy`/`RangedEnemy` 하위 클래스의 `PerformAttack()`/`FireAt()`을 오버라이드해 `PlayerStatusEffects.ApplyStatusEffect(StatusEffectType.ZipperTangle)` 호출 추가

