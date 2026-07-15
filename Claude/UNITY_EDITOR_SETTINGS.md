# Unity Editor Manual Setup Checklist

## 공통 UI 규격 치트시트
기준 해상도 1920 × 1080 (Landscape, Full HD). Screen Space 요소는 px 단위, World Space 요소는 world unit 단위.

| 요소 | 타입 | 크기 (W×H) | 비고 |
|---|---|---|---|
| Canvas_ScreenSpace | Screen Space | 1920 × 1080 | Reference Resolution, Match 0.5 |
| UI_Inventory | Screen Space | 1720 × 880 (기존 700에서 확장) | 하단 고정(가로 중앙, 양옆 50px 여백), 화면 아래→위 슬라이드. `CompartmentUI`(구 `InventoryUI`) 연결 완료. 씬 오브젝트 이름 자체는 리네임 안 됨(코드만 Compartment로 정리됨) |
| FrontPocketGrid | Screen Space | 680 × 120 | UI_Inventory 상단 중앙 고정(top-anchor, 위에서 20px 아래), `_closedPeekHeight`(160)만큼 항상 peek되어 패널이 닫혀 있어도 보임. Grid Layout Group(5칸, FixedColumnCount) |
| SlotGrid | Screen Space | 820 × 540 | UI_Inventory 하단 영역 중앙(bottom-anchor, 바닥에서 80px 위) — 패널이 닫히면 peek 영역 밖이라 안 보임 |
| Prefab_ItemSlot(구 Prefab_InventorySlot) | Screen Space | 120 × 120 | Compartment 8×4=32칸/FrontPocket 5칸 공용, Spacing 20×20. `ItemSlotUI`(구 `InventorySlotUI`) 부착 |
| Prefab_ItemSlot/CountText | Screen Space | 60 × 30 | 슬롯 우하단 정렬, 아이템 개수 표시 |
| Room 프리팹 (DungeonGenerator) | World Space | 방마다 아트에 맞게 제작 | 그리드 셀 간격(`_cellSize`) 26 unit 기준(방과 방 사이 4칸 간격), N/E/S/W 문 소켓은 방 원점 기준 (0, 9.5)/(9.5, 0)/(0, -9.5)/(-9.5, 0) |
| Prefab_Door | World Space | 4 × 1 (world unit) | 남북(North/South) 연결 기준 로컬 스케일, 동서 연결이면 90도 회전되어 축이 뒤바뀜. 간격 4칸 통로를 정확히 막도록 길이 맞춤 |
| LoadingScreen | Screen Space | 1920 × 1080 (풀스크린) | `Canvas_ScreenSpace` 하위, 검정 단색 `Image`. 씬 시작 시 기본 활성 상태 |
| Prefab_Enemy_WaterBottle | World Space | `Prefab_Enemy_Dummy`와 동일 스케일(1×1 unit) | `EnemyDummy`와 달리 물리 이동을 위해 `Rigidbody2D` 필요(Body Type: Dynamic, Gravity Scale: 0). `MeleeEnemy` 상속 |
| Prefab_Enemy_ProteinScoop | World Space | `Prefab_Enemy_Dummy`와 동일 스케일(1×1 unit) | 첫 원거리 몬스터 자리표시자. `RangedEnemy` 상속, `Rigidbody2D` 필요(Body Type: Dynamic, Gravity Scale: 0) |
| Prefab_Enemy_Projectile | World Space | 0.5×0.5 unit (자리표시자, 아트 확정 시 조정) | `RangedEnemy`가 발사하는 투사체. `Collider2D`는 Is Trigger 체크, `Rigidbody2D`는 `EnemyProjectile.Awake()`가 런타임에 Kinematic으로 강제 전환 |

## 가방 시스템 분리 (Compartment / FrontPocket)
기존 `InventoryManager` 하나였던 시스템을 가방 컨셉에 맞춰 `CompartmentManager`(메인)와 `FrontPocketManager`(단축키 앞주머니)로 분리했습니다. 스크립트/프리팹 리네임은 GUID를 유지한 채 진행되어 기존 씬의 `CompartmentUI`/`CompartmentGridUI` 연결은 자동으로 유지됩니다.

- [x] `FrontPocketManager` GameObject + 컴포넌트 추가(`_capacity` 5)
- [x] `Player`에 `PlayerHotbar` 컴포넌트 추가, `_slotActions`에 `HotbarSlot1~5` 연결
- [x] 앞주머니 UI(`FrontPocketGrid`, `FrontPocketGridUI`)를 `UI_Inventory` 패널 상단에 배치 — "인벤토리를 열기 전에 위쪽이 살짝 보이던" 자리를 앞주머니로 교체하고 Compartment 그리드는 그 아래로 내림(패널 크기 700→880, `_closedPeekHeight` 200→160으로 조정). 이 배치 작업은 Unity 에디터가 아니라 `.unity` 파일을 직접 수정해 반영됨 — 아래 항목으로 실제 배치를 확인해주세요
- [ ] Unity 에디터에서 씬을 열어(또는 다시 로드해) `FrontPocketGrid`가 오류 없이 보이는지 확인(새 스크립트 `FrontPocketGridUI.cs`가 에디터 밖에서 만들어졌으므로 처음 인식되는지 확인 필요)
- [ ] 인벤토리를 닫은 상태에서 화면 하단에 앞주머니 5칸만 peek되어 보이고, Compartment 그리드는 안 보이는지 확인
- [ ] `E` 키로 열었을 때 앞주머니가 위쪽에, Compartment 8×4 그리드가 그 아래에 함께 보이는지, 슬라이드 애니메이션이 자연스러운지 확인
- [ ] Play 모드 → 스택 가능한 아이템을 주웠을 때 기본은 Compartment(메인)로 들어가는지, 앞주머니에 이미 같은 아이템 스택이 있을 때는 앞주머니로 먼저 채워지는지, 앞주머니 UI가 실시간으로 갱신되는지 확인
- [ ] 숫자키 1~5를 누르면 해당 슬롯에서 `ItemData.Use(player)`가 호출되는지 확인(현재 `Use`는 기본이 빈 구현이라 눈에 보이는 효과는 없음 — `Debug.Log` 등을 임시로 넣어 호출 자체만 검증하거나, 실제 아이템 효과가 정해지면 `SwordItemData` 등에서 `Use`를 오버라이드)
- [ ] 참고: `FrontPocketManager.UseSlot`은 현재 아이템을 소비(개수 차감)하지 않습니다 — 사용해도 슬롯에 그대로 남아있음. 소비형 아이템이 필요해지면 `UseSlot` 또는 `ItemData.Use`의 반환값으로 소비 여부를 결정하는 방식으로 확장 필요