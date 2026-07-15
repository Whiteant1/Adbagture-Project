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

## 인벤토리 슬롯 드래그 앤 드롭
`ItemSlotUI`에 `IBeginDragHandler`/`IDragHandler`/`IEndDragHandler`/`IDropHandler`를 구현해 슬롯 간 아이템 이동(스왑)을 코드로 추가했습니다. 별도 프리팹 수정 없이(슬롯 루트에 이미 있던 배경 `Image`를 드롭 히트테스트에 재사용) 스크립트만으로 동작하지만, 저장 구조가 `List`에서 고정 배열로 바뀌었으니 확인이 필요합니다:

- [ ] Unity 에디터에서 씬을 열어 `CompartmentManager`/`FrontPocketManager`/`ItemSlotUI`/`CompartmentGridUI`/`FrontPocketGridUI` 스크립트가 오류 없이 다시 컴파일되는지 확인
- [ ] Play 모드 → Compartment 슬롯끼리 아이템을 드래그해서 자리를 바꿀 수 있는지 확인
- [ ] Compartment ↔ FrontPocket 사이로 아이템을 드래그했을 때도 정상적으로 이동/스왑되는지 확인(둘 다 열려 있어야 함, `E`로 인벤토리를 연 상태에서 테스트)
- [ ] 빈 슬롯으로 드래그했을 때도(아이템이 없어도) 정상적으로 드롭되는지 확인
- [ ] 아이템이 없는 슬롯에서 드래그를 시작해도 아무 일도 안 일어나는지(다른 슬롯의 아이템이 지워지지 않는지) 확인
- [ ] 드래그 중간에 인벤토리 바깥이나 화면 밖으로 놓쳐도(드롭 실패) 원래 아이템이 그대로 남아있는지 확인

## 소비 아이템 5종 (체력 회복 / 다음 방 한정 버프)
`ItemData` 하위에 효과별 재사용 가능한 클래스 4개(`HealItemData`, `AttackPowerBuffItemData`, `AttackSpeedBuffItemData`, `CritChanceBuffItemData`)를 추가하고, `Assets/ScriptableObjects/Items/`에 아이템 5개 에셋(`RedWaterBottle`, `Dumbbell`, `Book`, `Laptop`, `Scissors`)을 코드로 직접 생성했습니다. 아이콘 스프라이트는 준비되어 있지 않아 비워뒀고(`_itemIcon: {fileID: 0}`), Player에는 `PlayerCombatStats`(공격력/공속/치명타 관리) 컴포넌트를 새로 부착했습니다.

- [ ] Unity 에디터에서 씬을 열어 `PlayerCombatStats`/`HealItemData`/`AttackPowerBuffItemData`/`AttackSpeedBuffItemData`/`CritChanceBuffItemData` 스크립트가 오류 없이 컴파일되는지 확인
- [ ] `Assets/ScriptableObjects/Items/RedWaterBottle.asset`에 빨간 물통 아이콘 스프라이트 연결, `_healAmount` 값 확인(기본 5)
- [ ] `Dumbbell.asset`에 아령 아이콘 연결, `_attackPowerBonus` 값 확인(기본 3)
- [ ] `Book.asset`에 책 아이콘 연결, `_attackSpeedBonus` 값 확인(기본 0.5)
- [ ] `Laptop.asset`에 노트북 아이콘 연결, `_attackSpeedBonus` 값 확인(기본 2, "대폭 증가" 컨셉이라 Book보다 4배 크게 설정함 — 밸런스 조정 필요시 인스펙터에서 직접 수정)
- [ ] `Scissors.asset`에 가위 아이콘 연결, `_critChanceBonus` 값 확인(기본 0.3 = 30%p)
- [ ] Player 오브젝트의 `PlayerCombatStats` 컴포넌트가 기존 `PlayerAttack`의 `_damage`(5)/`_attacksPerSecond`(1) 값을 그대로 이어받았는지 확인(밸런스 변경 없음)
- [ ] 5개 아이템을 실제로 필드에 배치하고 싶다면 `ItemPickup` 프리팹을 만들어 `_item` 필드에 각 에셋을 연결(기존 `Sword`/드롭 아이템 프리팹 참고)
- [ ] Play 모드 → 아이템을 FrontPocket에 넣고 숫자키(1~5)로 사용했을 때 콘솔에 회복/버프 로그가 정상 출력되는지 확인
- [ ] 공격력/공속/치명타 버프 아이템 사용 후 방을 하나 클리어하면(`RoomManager.OnRoomCleared`) 버프가 초기화되는지 확인
