# Unity Editor Manual Setup Checklist

## 공통 UI 규격 치트시트
기준 해상도 1920 × 1080 (Landscape, Full HD). Screen Space 요소는 px 단위, World Space 요소는 world unit 단위.

| 요소 | 타입 | 크기 (W×H) | 비고 |
|---|---|---|---|
| Canvas_ScreenSpace | Screen Space | 1920 × 1080 | Reference Resolution, Match 0.5 |
| UI_Inventory | Screen Space | 1720 × 880 (기존 700에서 확장) | 하단 고정(가로 중앙, 양옆 50px 여백), 화면 아래→위 슬라이드. `CompartmentUI`(구 `InventoryUI`) 연결 완료. 씬 오브젝트 이름 자체는 리네임 안 됨(코드만 Compartment로 정리됨) |
| FrontPocketGrid | Screen Space | 680 × 120 | UI_Inventory 상단 중앙 고정(top-anchor, 위에서 20px 아래), `CompartmentUI._openRiseAmount`(720)만큼만 올라가므로 패널이 닫혀 있어도 항상 peek되어 보임. Grid Layout Group(현재 6칸, FixedColumnCount) — **`FrontPocketGridUI._slotCount`를 바꾸면 `FrontPocketManager._capacity`도 반드시 같은 값으로 맞춰야 함**(둘이 다르면 `Refresh()`에서 `ArgumentOutOfRangeException` 발생, 슬롯 개수 6으로 늘렸다가 `_capacity`가 5로 남아있어 겪은 적 있음) |
| SlotGrid | Screen Space | 820 × 540 | UI_Inventory 하단 영역 중앙(bottom-anchor, 바닥에서 80px 위) — 패널이 닫히면 peek 영역 밖이라 안 보임 |
| Prefab_ItemSlot(구 Prefab_InventorySlot) | Screen Space | 120 × 120 | Compartment 8×4=32칸/FrontPocket 5칸 공용, Spacing 20×20. `ItemSlotUI`(구 `InventorySlotUI`) 부착, 드래그 앤 드롭으로 슬롯 간 아이템 이동/스왑 가능(Compartment ↔ FrontPocket 포함) |
| Prefab_ItemSlot/CountText | Screen Space | 60 × 30 | 슬롯 우하단 정렬, 아이템 개수 표시 |
| Room 프리팹 (DungeonGenerator) | World Space | 방마다 아트에 맞게 제작 | 그리드 셀 간격(`DungeonGenerator._settings.RoomSpacing`, Room Generation Settings 안의 `Room Spacing`) 26 unit 기준(방과 방 사이 4칸 간격), N/E/S/W 문 소켓은 방 원점 기준 (0, 9.5)/(9.5, 0)/(0, -9.5)/(-9.5, 0) |
| Prefab_Door | World Space | 4 × 1 (world unit) | 남북(North/South) 연결 기준 로컬 스케일, 동서 연결이면 90도 회전되어 축이 뒤바뀜. 간격 4칸 통로를 정확히 막도록 길이 맞춤. 두 짝(`Door_1`/`Door_2`)으로 나뉜 스프라이트 구조 — `Door._spriteRenderers`(배열)에 둘 다 연결해야 열렸을 때 함께 숨겨짐, 아래 "Door 스프라이트 숨김" 항목 참고 |
| LoadingScreen | Screen Space | 1920 × 1080 (풀스크린) | `Canvas_ScreenSpace` 하위, 검정 단색 `Image`. 씬 시작 시 기본 활성 상태 |
| Prefab_Enemy_WaterBottle | World Space | `Prefab_Enemy_Dummy`와 동일 스케일(1×1 unit) | `EnemyDummy`와 달리 물리 이동을 위해 `Rigidbody2D` 필요(Body Type: Dynamic, Gravity Scale: 0). `MeleeEnemy` 상속 |
| Prefab_Enemy_ProteinScoop | World Space | `Prefab_Enemy_Dummy`와 동일 스케일(1×1 unit) | 첫 원거리 몬스터 자리표시자. `RangedEnemy` 상속, `Rigidbody2D` 필요(Body Type: Dynamic, Gravity Scale: 0) |
| Prefab_Enemy_Clock | World Space | `Prefab_Enemy_Dummy`와 동일 스케일(1×1 unit, 자리표시자) | 시계 몬스터. `EnemyClock`(`RangedEnemy` 상속) 부착, `Rigidbody2D` 필요(Body Type: Dynamic, Gravity Scale: 0), `_bombPrefab`에 `Prefab_EnemyClockBomb` 연결 |
| Prefab_EnemyClockBomb | World Space | 기본 1×1 unit(자리표시자) | `EnemyClock`이 목표 지점에 투척하는 시한폭탄. `AttackAreaTelegraph`(자기 자신, 째깍거리는 스프라이트 연출 전용) + `EnemyClockBomb` 부착. **`_explosionTelegraphPrefab`에 `Prefab_AttackTelegraph` 연결 필수**(비워두면 폭발 범위가 안 보이던 기존 문제 재발) - 퓨즈가 다 되면 이 프리팹을 잠깐 소환해 `_explosionAreaScale`만큼 스케일된 폭발 범위를 보여준 뒤(`_explosionTelegraphDuration`) 그 모양 기준으로 판정 |
| Prefab_Enemy_Projectile | World Space | 0.5×0.5 unit (자리표시자, 아트 확정 시 조정) | `RangedEnemy`가 발사하는 투사체. `Collider2D`는 Is Trigger 체크, `Rigidbody2D`는 `EnemyProjectile.Awake()`가 런타임에 Kinematic으로 강제 전환 |
| Prefab_Enemy_Dumbbell/Book/Scissors | World Space | `Prefab_Enemy_Dummy`와 동일 스케일(1×1 unit) | 각각 `MeleeEnemy` 상속, `Rigidbody2D` 필요(Body Type: Dynamic, Gravity Scale: 0). 자리표시자 스프라이트에 색만 다르게 적용(회색/갈색/은색) |
| Prefab_Enemy_Laptop | World Space | `Prefab_Enemy_Dummy`와 동일 스케일(1×1 unit) | `RangedEnemy` 상속, 기존 `Prefab_Enemy_Projectile` 재사용. `Rigidbody2D` 필요(Body Type: Dynamic, Gravity Scale: 0) |
| Prefab_Enemy_Chalk | World Space | `Prefab_Enemy_Dummy`와 동일 스케일(1×1 unit) | 분필 몬스터. `EnemyChalk`(`RangedEnemy` 상속, 오버라이드 없음) 부착, `Rigidbody2D` 필요(Body Type: Dynamic, Gravity Scale: 0), `_projectilePrefab`에 `Prefab_EnemyChalkProjectile` 연결 |
| Prefab_Enemy_Eraser | World Space | `Prefab_Enemy_Dummy`와 동일 스케일(1×1 unit) | 지우개 몬스터. `EnemyEraser`(`MeleeEnemy` 상속, 오버라이드 없음) 부착 - 접근해서 장판 예고 후 범위 공격만 하는 가장 단순한 근접 몬스터(`WaterBottle` 등과 동일 구조, 상태이상/특수 기믹 없음). `Rigidbody2D` 필요(Body Type: Dynamic, Gravity Scale: 0), `_telegraphPrefab`에 `Prefab_AttackTelegraph` 연결 |
| Prefab_EnemyChalkProjectile | World Space | `Prefab_Enemy_Projectile`과 동일 스케일(0.5×0.5 unit) | `Prefab_Enemy_Projectile` 복제본. `EnemyProjectile._randomSprites`에 분필 색상별 스프라이트를 등록하면 발사할 때마다 그 중 하나를 무작위로 표시 |
| Prefab_AttackTelegraph | World Space | 기본 1×1 unit 스프라이트, 런타임에 `MeleeEnemy._attackAreaScale`로 스케일 조정됨(기본값 (1,1) = 프리팹 원본 크기 그대로) | `MeleeEnemy`가 공격 전 정지 상태에서 자식으로 Instantiate. 빨간 반투명 원(placeholder), `AttackAreaTelegraph`(`SpriteRenderer`+`PolygonCollider2D` 필수) 부착, SortingOrder 1(적 스프라이트 SortingOrder 4보다 아래) — 아래 "몬스터 공격 범위 모양(AttackAreaTelegraph)" 항목 참고 |
| PlayerHealthBar | Screen Space | 400 × 60 | `Canvas_ScreenSpace` 자식, 화면 좌상단 고정(Anchor/Pivot `(0, 1)`, Anchored Position `(40, -40)`). `PlayerHealthBarUI` 부착 — `HealthBarUI`(World Space, 몬스터용)와 달리 Player를 따라다니지 않고 항상 이 위치에 고정 |
| StatusEffectBar | Screen Space | 300 × 100 | `UI_Inventory`(Panel_Inventory) 자식으로 배치, Anchor `(0.5, 1)`/Pivot `(0.5, 0)`(패널 상단 중앙 기준), Anchored Position `(0, 20)` — 패널 자체의 RectTransform에 붙어있어 `CompartmentUI`가 슬라이드시킬 때 같이 움직임(닫힘 상태에선 peek된 패널 바로 위, 열림 상태에선 열린 패널 바로 위로 따라 올라감). `StatusEffectBarUI` 부착, Horizontal Layout Group으로 아이콘 자동 정렬 |
| Prefab_StatusEffectIcon | Screen Space | 80 × 80 | `StatusEffectIconUI` 부착. 아이콘 Image(80×80) + 남은시간 텍스트 |
| Prefab_StatusEffectIcon/RemainingTimeText | Screen Space | 40 × 24 | 아이콘 우하단 정렬, 남은 지속시간(초)을 정수로 표시 |
| Panel_Settings | Screen Space | 900 × 700 | `MainScene`의 `Canvas` 자식, 화면 중앙(Anchor/Pivot `(0.5, 0.5)`, Anchored Position `(0, 0)`). `SettingsPanelUI` 부착, 기본 비활성(`Button_Option` 클릭 시 열림) |
| Panel_Settings/Text_Title | Screen Space | 700 × 100 | 패널 상단 중앙, `(0, 270)`, "Settings" |
| Panel_Settings/BgmRow (Label+Slider) | Screen Space | 라벨 200×60 + Slider 500×40 | 좌우 배치, 세로 위치 `(0, 100)`. 라벨 "BGM Volume" |
| Panel_Settings/SfxRow (Label+Slider) | Screen Space | 라벨 200×60 + Slider 500×40 | 좌우 배치, 세로 위치 `(0, 0)`. 라벨 "SFX Volume" |
| Panel_Settings/ResolutionRow (Label+Dropdown) | Screen Space | 라벨 200×60 + Dropdown 400×60 | 좌우 배치, 세로 위치 `(0, -100)`. 라벨 "Resolution", `TMP_Dropdown` |
| Panel_Settings/Button_Close | Screen Space | 200 × 70 | 패널 하단 중앙, `(0, -280)`. "Close" |
| Panel_GameClear | Screen Space | 1920 × 1080 (풀스크린) | `Canvas_ScreenSpace` 하위, 검정 반투명(`LoadingScreen`과 같은 관례) `Image` 배경. 기본 비활성. 게임 클리어/게임 오버 공용 패널(`GameResultPanelUI`, 아래 항목 참고) — 텍스트만 바꿔서 재사용, 별도의 Panel_GameOver는 만들지 않음 |
| Panel_GameClear/Text_Clear | Screen Space | 500 × 200 | 화면 중앙 `(0, 0)`. `TextMeshProUGUI`, `GameResultPanelUI._titleText`에 연결됨. 기본 텍스트 "Clear"는 `Show("GAME CLEAR")`/`Show("GAME OVER")` 호출 시 코드가 덮어씀 |
| Panel_GameClear/Button_MainMenu | Screen Space | 300 × 80 | 화면 중앙 `(0, -80)`. "메인 메뉴로", `OnClick`을 `SceneTransitionManager.LoadMainScene`에 연결 |

