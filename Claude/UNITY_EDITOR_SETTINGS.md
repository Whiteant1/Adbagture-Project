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
| Room 프리팹 (DungeonGenerator) | World Space | 방마다 아트에 맞게 제작 | 그리드 셀 간격(`DungeonGenerator._settings.RoomSpacing`, Room Generation Settings 안의 `Room Spacing`) 26 unit 기준(방과 방 사이 4칸 간격), N/E/S/W 문 소켓은 방 원점 기준 (0, 9.5)/(9.5, 0)/(0, -9.5)/(-9.5, 0) |
| Prefab_Door | World Space | 4 × 1 (world unit) | 남북(North/South) 연결 기준 로컬 스케일, 동서 연결이면 90도 회전되어 축이 뒤바뀜. 간격 4칸 통로를 정확히 막도록 길이 맞춤. 두 짝(`Door_1`/`Door_2`)으로 나뉜 스프라이트 구조 — `Door._spriteRenderers`(배열)에 둘 다 연결해야 열렸을 때 함께 숨겨짐, 아래 "Door 스프라이트 숨김" 항목 참고 |
| LoadingScreen | Screen Space | 1920 × 1080 (풀스크린) | `Canvas_ScreenSpace` 하위, 검정 단색 `Image`. 씬 시작 시 기본 활성 상태 |
| Prefab_Enemy_WaterBottle | World Space | `Prefab_Enemy_Dummy`와 동일 스케일(1×1 unit) | `EnemyDummy`와 달리 물리 이동을 위해 `Rigidbody2D` 필요(Body Type: Dynamic, Gravity Scale: 0). `MeleeEnemy` 상속 |
| Prefab_Enemy_ProteinScoop | World Space | `Prefab_Enemy_Dummy`와 동일 스케일(1×1 unit) | 첫 원거리 몬스터 자리표시자. `RangedEnemy` 상속, `Rigidbody2D` 필요(Body Type: Dynamic, Gravity Scale: 0) |
| Prefab_Enemy_Clock | World Space | `Prefab_Enemy_Dummy`와 동일 스케일(1×1 unit, 자리표시자) | 시계 몬스터. `EnemyClock`(`RangedEnemy` 상속) 부착, `Rigidbody2D` 필요(Body Type: Dynamic, Gravity Scale: 0), `_bombPrefab`에 `Prefab_EnemyClockBomb` 연결 |
| Prefab_EnemyClockBomb | World Space | 기본 1×1 unit(자리표시자), 폭발 판정 범위는 `PolygonCollider2D` 모양 그대로 사용 | `EnemyClock`이 목표 지점에 투척하는 시한폭탄. `AttackAreaTelegraph`(`SpriteRenderer`+`PolygonCollider2D` 필수, `Prefab_AttackTelegraph`와 동일 구성) + `EnemyClockBomb` 부착 - 아래 "시계 몬스터" 항목 참고 |
| Prefab_Enemy_Projectile | World Space | 0.5×0.5 unit (자리표시자, 아트 확정 시 조정) | `RangedEnemy`가 발사하는 투사체. `Collider2D`는 Is Trigger 체크, `Rigidbody2D`는 `EnemyProjectile.Awake()`가 런타임에 Kinematic으로 강제 전환 |
| Prefab_Enemy_Dumbbell/Book/Scissors | World Space | `Prefab_Enemy_Dummy`와 동일 스케일(1×1 unit) | 각각 `MeleeEnemy` 상속, `Rigidbody2D` 필요(Body Type: Dynamic, Gravity Scale: 0). 자리표시자 스프라이트에 색만 다르게 적용(회색/갈색/은색) |
| Prefab_Enemy_Laptop | World Space | `Prefab_Enemy_Dummy`와 동일 스케일(1×1 unit) | `RangedEnemy` 상속, 기존 `Prefab_Enemy_Projectile` 재사용. `Rigidbody2D` 필요(Body Type: Dynamic, Gravity Scale: 0) |
| Prefab_Enemy_Chalk | World Space | `Prefab_Enemy_Dummy`와 동일 스케일(1×1 unit) | 분필 몬스터. `EnemyChalk`(`RangedEnemy` 상속, 오버라이드 없음) 부착, `Rigidbody2D` 필요(Body Type: Dynamic, Gravity Scale: 0), `_projectilePrefab`에 `Prefab_EnemyChalkProjectile` 연결 |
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
| Panel_GameClear | Screen Space | 1920 × 1080 (풀스크린) | `Canvas_ScreenSpace` 하위, 검정 반투명(`LoadingScreen`과 같은 관례) `Image` 배경. 기본 비활성, `DungeonGenerator._gameClearScreen`이 5층 보스 클리어 후 계단 진입 시 `SetActive(true)` |
| Panel_GameClear/Text_Title | Screen Space | 700 × 150 | 화면 중앙 `(0, 80)`. "GAME CLEAR" |
| Panel_GameClear/Button_MainMenu | Screen Space | 300 × 80 | 화면 중앙 `(0, -80)`. "메인 메뉴로", `OnClick`을 `SceneTransitionManager.LoadMainScene`에 연결 |

## 몬스터 공격 범위 모양 (AttackAreaTelegraph)
- `MeleeEnemy`의 공격 판정이 원형 반지름(`_attackAreaRadius`, 삭제됨) 방식에서 `AttackAreaTelegraph`(`Assets/Scripts/Enemy/AttackAreaTelegraph.cs`, `PolygonCollider2D.OverlapPoint`로 판정) 방식으로 바뀜 — 장판 스프라이트 모양이 곧 실제 데미지 판정 범위가 되므로, 몬스터마다 원형/사각형/부채꼴 등 서로 다른 모양의 스프라이트만 갈아끼우면 판정 로직 수정 없이 그대로 반영됨. `_telegraphPrefab` 필드 타입이 `SpriteRenderer`에서 `AttackAreaTelegraph`로 바뀌어서 기존 6개 근접 몬스터 프리팹(`Prefab_Enemy_WaterBottle_Red/Yellow/Blue`, `Prefab_Enemy_Scissors`, `Prefab_Enemy_Dumbbell`, `Prefab_Enemy_Book`)의 `_telegraphPrefab` 연결이 타입 불일치로 전부 끊어짐 — 아래 순서대로 재연결 필요.
- 6개 근접 몬스터 프리팹(`Prefab_Enemy_WaterBottle_Red/Yellow/Blue`, `Prefab_Enemy_Scissors`, `Prefab_Enemy_Dumbbell`, `Prefab_Enemy_Book`)의 `_telegraphPrefab`을 `Prefab_AttackTelegraph`의 `AttackAreaTelegraph` 컴포넌트로 재연결하고(기존엔 타입이 바뀌기 전 `SpriteRenderer` 컴포넌트를 가리키고 있어 끊어진 상태였음), `_attackAreaRadius`(삭제된 필드) 자리를 `_attackAreaScale: (9, 9)`로 교체 완료(.prefab 파일 직접 수정) — 기존 반지름 4.5(지름 9)와 동일한 판정 크기 유지.
- [ ] `Prefab_AttackTelegraph`의 스프라이트 Import Settings → `Physics Shape` 탭에서 원 모양대로 외곽선이 잡혀 있는지 확인(현재 `PolygonCollider2D`엔 19점짜리 원형 외곽선이 이미 자동 생성되어 있음 — Unity가 스프라이트 알파 모양으로 자동 생성한 것으로 보이며, 에디터에서 `Edit Collider`로 실제 형태가 원에 가까운지 육안 확인만 필요)
- [ ] Play 모드에서 근접 몬스터가 공격 예고 후 판정 범위 안에 있을 때만 명중(Debug.Log로 "Player를 공격함"/"빗나감" 확인)하는지 테스트

### 장판이 작게 시작해서 점점 커지는 연출 (AttackAreaTelegraph._growthSprites)
- `AttackAreaTelegraph`에 `_growthSprites`(`Sprite[]`) 필드와 `PlayGrowthAnimation(duration)` 추가됨 - `MeleeEnemy.StartTelegraph()`가 장판을 Instantiate한 직후 `_telegraphDuration`을 넘겨 자동 호출하므로 별도 코드 연결 불필요. **판정 범위(`PolygonCollider2D`)는 이 연출과 무관하게 처음부터 `_attackAreaScale`로 정해진 최종 크기로 고정됨** - 이 필드는 순수하게 보이는 스프라이트만 작은 것→큰 것 순서로 갈아끼우는 시각 연출임.
- [ ] 장판을 쓰는 프리팹(`Prefab_AttackTelegraph`, 색상별 `Prefab_Puddle_*` 등)의 `AttackAreaTelegraph` Inspector → `_growthSprites` 배열에 작은 크기부터 큰 크기 순서로 스프라이트를 등록(비워두면 기존처럼 스프라이트가 고정된 채로 표시됨 - 하위 호환)
- [ ] Play 모드에서 공격 예고 시작 시 작은 스프라이트로 나타났다가 `_telegraphDuration` 동안 점점 큰 스프라이트로 바뀌는지, 그리고 실제 판정(명중/빗나감)은 시각적 크기와 무관하게 `_attackAreaScale` 기준 최종 범위로 일정하게 동작하는지 확인

## 물병(EnemyWaterBottle) 공격 애니메이션 + 물웅덩이 장판(DamageZone)
- 공격 예고 장판(`AttackAreaTelegraph`, 3색 공통 `Prefab_AttackTelegraph`)은 기존처럼 판정 후 파괴되고, 그 자리에 별도의 `_puddlePrefab`(색상별로 다른 스프라이트 지정 가능)을 새로 배치해 `DamageZone`을 부착하는 방식으로 구현됨(`MeleeEnemy.HandleTelegraphAfterAttack` 가상 메서드 + `EnemyWaterBottle` 오버라이드) — 예고 장판과 물웅덩이가 서로 다른 스프라이트를 쓸 수 있음.
- **물웅덩이 크기/커지는 연출**: 물웅덩이 크기는 더 이상 예고 장판 스케일을 물려받지 않고 `EnemyWaterBottle._puddleScale`(`Vector2`, 기본 `(1, 3.5)`)로 별도 지정 — 물웅덩이 리소스(`BottleR/Y/B_pool`)가 요청하신 대로 x:y = 1:3.5 비율로 표시됨. 리소스 프레임 자체는 크기 차이 없이 만들어져 있어도, `_puddleGrowthDuration`(기본 1초) 동안 `AttackAreaTelegraph.PlayGrowthAnimation(duration, targetScale)`(스케일 오버로드)가 `_puddlePrefab`의 `_growthSprites`를 순서대로 보여주면서 `transform.localScale`도 `_puddleScale`까지 코드로 함께 키워 실제로 커지는 것처럼 보이게 함.
- **지속시간**: 물웅덩이는 `_puddleDuration`(기본 10초) 경과 시 `DamageZone`이 스스로 사라짐(`Destroy(gameObject, duration)`) — 몬스터가 다시 공격하는지 여부와 무관하게 고정 시간으로 동작(한때 "다음 공격 전까지 유지"로 구현했다가 다시 되돌림).
- `Assets/Resources/Enemy/BottleR_pool.png`/`BottleY_pool.png`/`BottleB_pool.png`(이미 프로젝트에 추가된 색상별 물웅덩이 아트)를 각 물병 색상의 `_puddlePrefab`으로 연결하려면 아래 순서대로 프리팹을 만들어야 함:
- [ ] `Prefab_AttackTelegraph`를 3번 복제해 `Prefab_Puddle_Red`/`Prefab_Puddle_Yellow`/`Prefab_Puddle_Blue`로 이름 변경(복제하면 `PolygonCollider2D`+`AttackAreaTelegraph` 컴포넌트가 이미 붙어있는 상태로 같이 복제됨) — 이미 만들어두신 `Prefab_AttackTelegraph_Red/Yellow/Blue`가 있다면 그걸 그대로 써도 됨(이름은 무관, 컴포넌트 구성만 맞으면 됨)
- [ ] 각 복제본의 `SpriteRenderer.Sprite`를 `BottleR_pool`/`BottleY_pool`/`BottleB_pool`로 교체
- [ ] 교체한 스프라이트의 Import Settings → `Physics Shape`이 새 웅덩이 모양대로 잡혀 있는지 확인하고 `PolygonCollider2D`의 `Edit Collider`로 필요하면 보정(웅덩이 모양이 원래 원형 장판과 다르면 자동 생성된 외곽선이 어긋날 수 있음)
- [ ] (선택) 커지는 연출을 쓰려면 각 웅덩이 프리팹의 `AttackAreaTelegraph._growthSprites`에 작은→큰 순서로 프레임을 등록(비워두면 성장 애니메이션 없이 `_puddleScale` 크기로 바로 나타남 - 그래도 비율은 적용됨)
- [ ] `Prefab_Enemy_WaterBottle_Red/Yellow/Blue` 각각의 `EnemyWaterBottle` Inspector → `_puddlePrefab`에 자기 색깔의 웅덩이 프리팹을 연결(비워두면 물웅덩이 없이 예고 장판만 파괴되고 끝남)
- [ ] (선택) 같은 3개 프리팹의 `_puddleScale`(기본 `(1, 3.5)`)/`_puddleGrowthDuration`(기본 1초)/`_puddleDamagePerTick`(기본 1)/`_puddleTickInterval`(기본 1초)/`_puddleDuration`(기본 10초)을 색상별로 다르게 튜닝하고 싶으면 Inspector에서 조정
- [ ] Play 모드에서 물병 공격 후 예고 장판이 사라진 자리에 색상에 맞는 물웅덩이가 작게 나타났다가 점점 커지는지, 그 안에 서 있으면 매 `_puddleTickInterval`마다 피해를 받는지, `_puddleDuration`(10초) 후 자연히 사라지는지 확인
- 물병 공격 애니메이션은 이미 존재하는 `Enemy.PlayAttackAnimation()`(Animator의 `Attack` Trigger)이 `MeleeEnemy.StartTelegraph()` 시점에 자동 호출되므로 코드 연결은 이미 되어 있음 - 실제 물병 전용 공격 모션(클립/Animator Controller 상태)만 에디터에서 제작하면 됨. `Prefab_Enemy_WaterBottle_Red/Yellow/Blue`는 이미 서로 다른 `Animator Controller` 애셋을 쓰고 있어(색상 틴트가 아니라 각자 별도 컨트롤러) 색상별 공격 클립을 각자의 컨트롤러에 넣어도 다른 색상에 영향 없음.
- [ ] 물병 `Animator Controller`(색상별로 각자)에 공격 모션 State 추가하고 `Attack` Trigger로 전환되도록 연결(다른 몬스터가 이미 쓰는 관례와 동일 - `Claude/Analysis.md`의 Enemy 항목 참고)
- [ ] Play 모드에서 각 색상 물병이 자기 색의 몸통/공격 모션/물웅덩이로 공격하는지 확인

## 시계 몬스터 (EnemyClock / EnemyClockBomb) - 질리언 Q 스타일 투척 시한폭탄
- `EnemyClock`(`RangedEnemy` 상속)이 사거리 안에서 공격 시점이 되면 `EnemyClockBomb`을 몬스터 위치에 생성해 그 순간의 플레이어 위치(목표 지점, 이후 추적하지 않음)로 던짐. `EnemyClockBomb`이 `_travelDuration`(기본 0.5초) 동안 날아가 목표 지점에 도착한 뒤, `_fuseDuration`(기본 2초) 동안 대기하다 터져서(순간 AoE 데미지, 지속 피해 아님) 그 시점에 범위 안에 있는 플레이어에게 피해를 줌 - 범위는 `AttackAreaTelegraph`의 `PolygonCollider2D` 모양 그대로(다른 장판들과 같은 관례).
- `Prefab_Enemy_Dummy`/`Prefab_Enemy_ProteinScoop`처럼 아직 확정 아트가 없어 자리표시자로 제작 필요. 순서:
- [ ] `Prefab_Enemy_Dummy`를 복제해 `Prefab_Enemy_Clock`으로 이름 변경 → `EnemyDummy` 컴포넌트 제거, `Rigidbody2D`(Body Type: Dynamic, Gravity Scale: 0) 추가, `EnemyClock` 컴포넌트 추가(`RangedEnemy` 계열이라 `Prefab_Enemy_ProteinScoop`과 같은 구성)
- [ ] `Prefab_AttackTelegraph`를 복제해 `Prefab_EnemyClockBomb`으로 이름 변경(복제하면 `PolygonCollider2D`+`AttackAreaTelegraph`가 이미 붙은 상태로 같이 복제됨) → `EnemyClockBomb` 컴포넌트 추가(같은 오브젝트에 `AttackAreaTelegraph`가 있어야 하므로 `[RequireComponent]`가 자동으로 확인)
- [ ] `Prefab_Enemy_Clock`의 `EnemyClock` Inspector → `_bombPrefab`에 `Prefab_EnemyClockBomb` 연결
- [ ] `Prefab_Enemy_Clock`의 `RangedEnemy` 필드(`_detectionRange`/`_attackRange`/`_attackInterval`) 및 `Enemy` 공통 필드(`_maxHealth`/`_moveSpeed`/`_attackPower`/`_dropItemData`) 값 설정(다른 원거리 몬스터 프리팹 참고)
- [ ] (선택) `Prefab_EnemyClockBomb`의 `EnemyClockBomb` Inspector → `_travelDuration`(기본 0.5초)/`_fuseDuration`(기본 2초) 조정, `AttackAreaTelegraph._growthSprites`에 시계가 째깍거리는 프레임을 등록하면 퓨즈 대기 동안 순서대로 재생됨(비워두면 무변화)
- [ ] `Prefab_EnemyClockBomb`의 스프라이트 Import Settings → `Physics Shape`으로 폭발 판정 범위 모양 확인(원형 그대로 쓰면 `Prefab_AttackTelegraph`에서 복제된 외곽선 그대로 사용 가능)
- [ ] Enemy Manager/Room의 `EnemySpawnPoint`에 `Prefab_Enemy_Clock`을 연결해 스폰 테스트
- [ ] Play 모드에서 시계 몬스터가 사거리 밖에서는 접근, 사거리 안에서는 멈춰서 폭탄을 던지고 후퇴(카이팅)하는지, 던져진 폭탄이 목표 지점까지 날아가 떨어진 뒤 `_fuseDuration` 후 터지는지, 터질 때 그 자리에 있으면 피해를 입고 미리 벗어나면 빗나가는지(Debug.Log로 "폭발하며 피해를 입힘"/"빗나감" 확인) 확인
- 공격 애니메이션은 다른 몬스터와 동일하게 `Enemy.PlayAttackAnimation()`(Animator `Attack` Trigger)이 `RangedEnemy.FireAt()` 시점에 자동 호출됨 - 실제 투척 모션(클립/Animator Controller 상태)만 에디터에서 제작하면 됨

## 분필 몬스터 (EnemyChalk) - 발사할 때마다 랜덤 스프라이트로 바뀌는 투사체
- `EnemyChalk`은 `RangedEnemy`의 기본 직선 투사체 공격(`LaunchAttack` 오버라이드 없음)을 그대로 사용하는 몬스터 자체(`EnemyProteinScoop`과 동일 구조). 랜덤 스프라이트 기능은 몬스터가 아니라 `EnemyProjectile._randomSprites`(신규 필드)에 있어, 다른 원거리 몬스터도 전용 투사체 프리팹만 만들면 같은 기능을 재사용 가능.
- `EnemyProjectile.Awake()`에서 `_randomSprites`가 비어있지 않으면 그 중 하나를 무작위로 골라 `SpriteRenderer.sprite`에 반영(비워두면 기존처럼 프리팹의 스프라이트 고정 - 하위 호환, `Prefab_Enemy_Projectile`/`Prefab_Enemy_Laptop` 등 기존 프리팹은 변경 없이 그대로 동작).
- [ ] `Prefab_Enemy_Dummy`를 복제해 `Prefab_Enemy_Chalk`으로 이름 변경 → `EnemyDummy` 컴포넌트 제거, `Rigidbody2D`(Body Type: Dynamic, Gravity Scale: 0) 추가, `EnemyChalk` 컴포넌트 추가
- [ ] `Prefab_Enemy_Projectile`을 복제해 `Prefab_EnemyChalkProjectile`로 이름 변경 → `EnemyProjectile` Inspector의 `_randomSprites`에 분필 색상별 스프라이트를 모두 등록
- [ ] `Prefab_Enemy_Chalk`의 `RangedEnemy` Inspector → `_projectilePrefab`에 `Prefab_EnemyChalkProjectile` 연결
- [ ] `Prefab_Enemy_Chalk`의 `RangedEnemy` 필드(`_detectionRange`/`_attackRange`/`_attackInterval`) 및 `Enemy` 공통 필드(`_maxHealth`/`_moveSpeed`/`_attackPower`/`_dropItemData`) 값 설정(다른 원거리 몬스터 프리팹 참고)
- [ ] Enemy Manager/Room의 `EnemySpawnPoint`에 `Prefab_Enemy_Chalk`을 연결해 스폰 테스트
- [ ] Play 모드에서 분필 몬스터가 공격할 때마다(여러 번 발사해서) 투사체 스프라이트가 매번 무작위로 바뀌는지 확인

## Player 체력바 좌상단 고정 (PlayerHealthBarUI)
- 기존 `PlayerHealth`는 `HealthBarUI`(World Space, 몬스터 체력바와 동일한 방식)로 Player 머리 위를 따라다니는 체력바를 생성했으나, 화면 좌상단에 고정된 형태로 변경됨. `PlayerHealth`에서 `_healthBarPrefab`/`_worldSpaceCanvas`/`_healthBarOffset` 필드와 생성 코드를 제거하고, 새 `PlayerHealthBarUI`(Screen Space)가 `StatusEffectBarUI`와 동일하게 매 프레임 `PlayerHealth.CurrentHealth`/`MaxHealth`를 폴링해 `Image.fillAmount`만 갱신.
- [ ] GameScene의 Player 오브젝트 → `PlayerHealth` Inspector에서 기존 `_healthBarPrefab`/`_worldSpaceCanvas`/`_healthBarOffset` 참조는 스크립트에서 제거됐으므로 Inspector에 더 이상 안 보임(정상, 별도 조치 불필요)
- [ ] 기존에 Player 머리 위에 떠 있던 World Space 체력바 프리팹 인스턴스가 씬에 남아있다면 삭제(더 이상 코드가 생성하지 않으므로 중복 표시 방지)
- [ ] `Canvas_ScreenSpace` 하위에 `PlayerHealthBar`(400×60) 생성, Anchor/Pivot `(0, 1)`(좌상단 기준), Anchored Position `(40, -40)` — 위 치트시트 표 참고
- [ ] `PlayerHealthBar` 하위에 배경 `Image` + 체력 표시용 `Image`(Image Type: Filled, Fill Method: Horizontal) 배치
- [ ] `PlayerHealthBar`에 `PlayerHealthBarUI` 컴포넌트 부착 → `_playerHealth`에 Player의 `PlayerHealth` 연결, `_fillImage`에 체력 표시용 `Image` 연결
- [ ] Play 모드에서 적에게 맞아 체력이 줄어들 때 좌상단 체력바가 즉시 반영되는지, Player가 이동해도 체력바 위치가 화면에 고정된 채 그대로인지 확인
- 공격 애니메이션은 다른 몬스터와 동일하게 `Enemy.PlayAttackAnimation()`(Animator `Attack` Trigger)이 `RangedEnemy.FireAt()` 시점에 자동 호출됨 - 실제 투척 모션(클립/Animator Controller 상태)만 에디터에서 제작하면 됨

