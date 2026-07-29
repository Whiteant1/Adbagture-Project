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
| Prefab_EnemyClockBomb | World Space | 기본 1×1 unit(자리표시자), 폭발 판정 범위는 `PolygonCollider2D` 모양 그대로 사용 | `EnemyClock`이 목표 지점에 투척하는 시한폭탄. `AttackAreaTelegraph`(`SpriteRenderer`+`PolygonCollider2D` 필수, `Prefab_AttackTelegraph`와 동일 구성) + `EnemyClockBomb` 부착 - 아래 "시계 몬스터" 항목 참고 |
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

## 몬스터 공격 범위 모양 (AttackAreaTelegraph)
- `MeleeEnemy`의 공격 판정이 원형 반지름(`_attackAreaRadius`, 삭제됨) 방식에서 `AttackAreaTelegraph`(`Assets/Scripts/Enemy/AttackAreaTelegraph.cs`, `PolygonCollider2D.OverlapPoint`로 판정) 방식으로 바뀜 — 장판 스프라이트 모양이 곧 실제 데미지 판정 범위가 되므로, 몬스터마다 원형/사각형/부채꼴 등 서로 다른 모양의 스프라이트만 갈아끼우면 판정 로직 수정 없이 그대로 반영됨. `_telegraphPrefab` 필드 타입이 `SpriteRenderer`에서 `AttackAreaTelegraph`로 바뀌어서 기존 6개 근접 몬스터 프리팹(`Prefab_Enemy_WaterBottle_Red/Yellow/Blue`, `Prefab_Enemy_Scissors`, `Prefab_Enemy_Dumbbell`, `Prefab_Enemy_Book`)의 `_telegraphPrefab` 연결이 타입 불일치로 전부 끊어짐 — 아래 순서대로 재연결 필요.
- 6개 근접 몬스터 프리팹(`Prefab_Enemy_WaterBottle_Red/Yellow/Blue`, `Prefab_Enemy_Scissors`, `Prefab_Enemy_Dumbbell`, `Prefab_Enemy_Book`)의 `_telegraphPrefab`을 `Prefab_AttackTelegraph`의 `AttackAreaTelegraph` 컴포넌트로 재연결하고(기존엔 타입이 바뀌기 전 `SpriteRenderer` 컴포넌트를 가리키고 있어 끊어진 상태였음), `_attackAreaRadius`(삭제된 필드) 자리를 `_attackAreaScale: (9, 9)`로 교체 완료(.prefab 파일 직접 수정) — 기존 반지름 4.5(지름 9)와 동일한 판정 크기 유지.
- [ ] `Prefab_AttackTelegraph`의 스프라이트 Import Settings → `Physics Shape` 탭에서 원 모양대로 외곽선이 잡혀 있는지 확인(현재 `PolygonCollider2D`엔 19점짜리 원형 외곽선이 이미 자동 생성되어 있음 — Unity가 스프라이트 알파 모양으로 자동 생성한 것으로 보이며, 에디터에서 `Edit Collider`로 실제 형태가 원에 가까운지 육안 확인만 필요)
- [ ] Play 모드에서 근접 몬스터가 공격 예고 후 판정 범위 안에 있을 때만 명중(Debug.Log로 "Player를 공격함"/"빗나감" 확인)하는지 테스트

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

## Eraser 몬스터 (EnemyEraser)
- `EnemyEraser`(`Assets/Scripts/Enemy/EnemyEraser.cs`)는 `MeleeEnemy`를 상속만 하는 빈 구현체("가까이 다가가면 범위공격하면 끝" 요구 그대로 - 기존 `EnemyDumbbell`/`EnemyBook`과 동일 구조) - 접근(Chase) → 정지 후 장판 예고(Telegraph) → 장판 범위 안이면 피해 순으로 동작하는 `MeleeEnemy`의 기본 FSM을 그대로 사용, 상태이상이나 특수 기믹은 없음.
- [ ] `Prefab_Enemy_Dummy`(또는 다른 근접 몬스터 프리팹)를 복제해 `Prefab_Enemy_Eraser`로 이름 변경 → `EnemyDummy` 컴포넌트가 있다면 제거, `Rigidbody2D`(Body Type: Dynamic, Gravity Scale: 0) 추가, `EnemyEraser` 컴포넌트 추가
- [ ] `Prefab_Enemy_Eraser`의 `MeleeEnemy` Inspector → `_telegraphPrefab`에 `Prefab_AttackTelegraph` 연결 필수(비워두면 항상 빗나감), `_detectionRange`/`_attackRange`/`_attackAreaScale`/`_telegraphDuration`/`_attackInterval` 값 설정(다른 근접 몬스터 프리팹 참고)
- [ ] `Enemy` 공통 필드(`_maxHealth`/`_moveSpeed`/`_attackPower`/`_dropItemData`) 값 설정
- [ ] Room의 `EnemySpawnPoint`에 `Prefab_Enemy_Eraser`를 연결해 스폰 테스트
- [ ] Play 모드에서 플레이어가 접근하면 멈춰서 장판으로 범위를 예고한 뒤, 그 범위 안에 있을 때만 피해가 들어가는지 확인

## Player 공격 - 채찍 휘두르기 (PlayerAttack / WhipAttackVisual)
- 기존 `SwordProjectile`(직선으로 날아가는 투사체) 방식을 제거하고, 마우스 방향을 중심으로 한 부채꼴(cone) 범위를 공격 순간 즉시 판정하는 방식으로 교체됨. 스프라이트/프리팹 없이 `LineRenderer`만으로 시각 연출. 판정(사거리/각도)은 그대로 두기로 함 - 이 항목은 시각 연출 관련 설정만 다룸.
- `PlayerAttack.HitEnemiesInCone()`: `Physics2D.OverlapCircleAll(origin, _attackRange)`로 사거리 안의 모든 콜라이더를 1차로 거른 뒤, `Vector2.Angle(공격방향, 적방향) <= _attackAngle * 0.5f`인 적에게만 즉시 `TakeDamage` 호출. 예고/장판 없이 클릭 순간 판정이 끝남(몬스터의 `MeleeEnemy` 텔레그래프 방식과 다름).
- `WhipAttackVisual`(`[RequireComponent(typeof(LineRenderer))]`, `FirePoint` 오브젝트에 부착됨): 판정에는 관여하지 않고 시각 연출만 담당. `Play(origin, direction, angle)` 호출 시 반대S(준비) → S(파동 전달) → 파동 전진(가속) → 반대C(임팩트) 4단계 `ShapeKeyframe`(각각 `AnimationCurve BendCurve` + `LengthMultiplier` + `WidthMultiplier`)를 시간에 따라 블렌딩해서 그림. C(가속) 단계는 한때 삭제됐다가("C자를 없애고 반대C로") "프레임 2와 3 사이에 프레임 하나 더"라는 요청으로 반대C와 같은 방향(약한 세기)의 커브를 추가했으나, "역C가 아니라 2S에서 파동이 끝쪽으로 더 이동하는 느낌"이라는 정정에 따라 `_frame3WaveAdvance`(새로운 굽음 방향이 아니라 Frame2의 파동 봉우리가 채찍 끝 쪽으로 더 흘러간 상태, t=0→t≈0.65로 봉우리 위치만 이동, 부호는 그대로)로 교체됨 - Frame3/4가 같은 방향으로만 굽어 방향이 여러 번 뒤바뀌지 않으면서 가속 단계가 하나 더 생김. 반동(잔여 파동, 옛 Frame4/5) 단계는 "마지막 4프레임 없애줘" 요청대로 여전히 없음 - 임팩트(현재 Frame4) 홀드가 끝나면 곧바로 `FadeOutRoutine()`으로 넘어감(`_recoilDuration` 필드 없음). 타이밍은 `_windUpHoldDuration`(Frame1 홀드, 기본 0.05초) → `_forwardSwingDuration`(Frame1→2→3→4 가속 스윙, 기본 0.10초, `_accelerationCurve`로 이징 + `_frame2ArrivalRatio`/`_frame3ArrivalRatio`로 각 프레임 도달 시점) → `_impactHoldDuration`(Frame4 강한 임팩트 홀드, 기본 0.03초, 종료 즉시 페이드아웃) 순서로 구성. 라인 길이는 `_length`(자체 필드, `_attackRange`와 무관하게 조절 가능)에 각 프레임의 `LengthMultiplier`가 곱해짐(Frame4는 기본 1.15배로 임팩트 순간 살짝 늘어나는 스트레치 연출). 두께는 `LineRenderer.widthMultiplier`에 각 프레임의 `WidthMultiplier`가 곱해짐(Frame4는 기본 1.4배로 타격감 강조). 끝(tip)은 항상 현재 스윙 각도를 그대로 따라가고, 밑동에 가까울수록 두 키프레임의 `BendCurve` 블렌딩 값 × `_trailBend`(도)만큼 처지게 그려 채찍이 휘어지는 느낌을 냄. `Pause()`/`Resume()`/`Stop()` 공개 API와 `[ContextMenu("Test Swing")]`(정면 방향 테스트 재생)을 추가해 Play 모드에서 커브 튜닝 테스트 가능. Frame4(임팩트) 홀드 종료 후 라인이 즉시 사라지지 않고 `_fadeOutDuration`(기본 0.15초) 동안 `_fadeOutCurve`(알파 배율 커브)로 서서히 투명해지며 사라짐(위치/모양은 마지막 상태로 고정, 알파만 변함). 파동 봉우리(`_waveStartPos`(기본 -0.15) → `_waveEndPos`(기본 1.15), 폭 `_waveWidth`, 세기 `_waveAmplitude`)는 가속 구간(`_forwardSwingDuration`) 전체에 걸쳐 손잡이→채찍 끝으로 계속 이동함 - 끝에 도달하는 시점이 Frame4(반대C) 임팩트 시작과 맞물림. Frame4(반대C)의 봉우리는 손잡이(t=0, 반지름 0이라 안 보임)가 아니라 중간 지점(t≈0.35, 반지름이 실제로 보이는 구간)에 있어야 반대 방향 굽음이 눈에 띔. **`_invertCurlDirection`(체크박스)**: 위/아래/좌/우 등 공격 방향에 따라 C/반대C의 절대 화면상 방향이 사람 눈에는 다르게 읽힐 수 있어, 코드 재수정 없이 Inspector에서 즉시 전체 굽음 방향을 뒤집어 확인할 수 있도록 추가됨. **`_swingDirectionOffset`(기본 15도, 옛 `_startAngleOffset`)**: 채찍 스윙 전체(준비 자세~임팩트 각도 전부)를 오른쪽(시계 방향)으로 추가 회전 - `PlayerAttack`이 실제로 사용하는 마우스 조준 방향에는 영향 없이 시각 연출만 회전됨.
- **공격 경직(Stiffen)**: `PlayerAttack`이 공격할 때마다 `PlayerController.Stiffen(_stiffenRatio / _combatStats.AttacksPerSecond)`(신규, `_stiffenRatio` 기본 0.3)를 호출해 잠깐 이동 불가 상태를 만듦 - 공격 간격(1/AttacksPerSecond)에 비례해 공격속도가 빠를수록 경직도 짧아짐. `PlayerController`가 `[RequireComponent(typeof(PlayerController))]`로 같은 GameObject(Player)에서 자동으로 찾으므로 별도 Inspector 연결 불필요.
- **히트박스 에디터 표시 기능 제거**: 한때 `OnDrawGizmos()` + `Handles.DrawSolidArc`로 판정 범위를 옅게 표시했으나("히트박스가 안 보이는데 살짝만 보이게"), 회전 방향 버그를 고친 후에도 "히트박스에 보이는것대로 안 맞네"라는 피드백으로 완전히 제거됨(`_showHitboxGizmo`/`_hitboxGizmoColor` 필드 및 `#if UNITY_EDITOR` 블록 삭제). 대신 `_attackRange`(실제 판정 사거리)가 `WhipAttackVisual._length`(시각 연출 길이)보다 짧았던 것이 근본 원인으로 보고 `_attackRange` 기본값을 3→4로 올려 시각 연출 길이와 맞춤 - GameScene의 기존 `PlayerAttack._attackRange` 값도 함께 4로 갱신됨(`_showHitboxGizmo`/`_hitboxGizmoColor`의 씬 직렬화 값도 함께 제거).
- `SwordProjectile.cs`와 `Prefab_SwordProjectile.prefab`은 더 이상 사용되지 않음 - 스크립트는 삭제됨, 프리팹은 에디터에서 직접 삭제해도 됨(참조하는 곳 없음).
- **주의**: `LineRenderer`를 새로 추가하면 `Materials` 슬롯이 비어있는 채로 남는 경우가 있는데, 비어있으면 라인이 전혀 렌더링되지 않음(판정은 정상인데 시각 연출만 안 보이는 문제의 원인이었음) - 반드시 머티리얼을 지정할 것(Unity 내장 `Default-Line` 또는 `Sprites-Default`로 지정, GameScene의 `FirePoint`는 `Default-Line`으로 채워 해결 완료).
- [x] `FirePoint`(Player 하위)에 `LineRenderer` + `WhipAttackVisual` 컴포넌트 부착, `Materials`에 `Default-Line` 지정(GameScene 반영 완료)
- [x] `Player`의 `PlayerAttack` Inspector → `_whipVisual`에 `FirePoint` 연결됨(GameScene 반영 완료). `_attackRange`/`_attackAngle`(기본 3 / 90도, 실제 피해 판정용)은 원하는 값으로 조정
- [ ] `FirePoint`의 `WhipAttackVisual` Inspector → `_length`(라인의 시각적 길이)/`Width`(LineRenderer 자체 두께)/`Color` 등 원하는 값으로 조정
- [ ] `_windUpHoldDuration`/`_forwardSwingDuration`/`_impactHoldDuration` 타이밍 값을 원하는 속도감으로 재조정
- [ ] 4단계 `ShapeKeyframe`(`_frame1ReverseS`/`_frame2S`/`_frame3WaveAdvance`/`_frame4ReverseC`)의 `BendCurve`를 Inspector 커브 에디터에서 직접 눈으로 보며 반대S/S/파동전진/반대C 실루엣으로 다듬기(기본값은 3점 커브로 대략적인 형태만 잡아둔 상태)
- [ ] Play 모드에서 마우스 방향으로 클릭 시 부채꼴 범위 안의 적만 피해를 입는지, `WhipAttackVisual`의 `[ContextMenu] Test Swing`(정면 방향 테스트 재생)으로 반대S→S→파동전진→반대C 4단계 연출 후 곧바로 페이드아웃되는지(반동 프레임 없음) 확인
- [ ] **위쪽 방향으로 공격했을 때** Frame4가 실제로 반대C로 보이는지 확인 - 아니라면 `_invertCurlDirection` 체크박스를 켜서 전체 방향을 뒤집어볼 것(코드 수정 불필요)
- [ ] `_swingDirectionOffset`으로 스윙 전체가 오른쪽으로 살짝 더 돌아간 채 재생되는지 확인, 원하는 각도로 재조정
- [ ] `_fadeOutDuration`/`_fadeOutCurve`로 스윙 종료 후 라인이 즉시 끊기지 않고 서서히 사라지는지 확인(원하는 속도로 `_fadeOutDuration` 재조정 가능)
- [ ] Play 모드에서 공격 시 잠깐 이동이 안 되는지(경직), 공격속도 버프/디버프로 `AttacksPerSecond`가 바뀌면 경직시간도 그에 맞춰(짧아지거나 길어지게) 변하는지 확인, `PlayerAttack._stiffenRatio`로 강도 재조정
- [ ] Play 모드에서 채찍이 시각적으로 닿아 보이는 지점까지 실제로 피해가 들어가는지 확인(`_attackRange`를 `WhipAttackVisual._length`에 맞춰 4로 조정함), 필요하면 `_attackRange` 재조정
- [ ] `_waveStartPos`/`_waveEndPos`/`_waveWidth`/`_waveAmplitude`로 가속 구간 전체에 걸쳐 파동 봉우리가 손잡이→채찍 끝으로 자연스럽게 흘러가는지 확인, 원하는 폭/세기로 재조정
- [ ] (선택) 더 이상 쓰이지 않는 `Assets/Prefabs/Prefab_SwordProjectile.prefab`(및 `Assets/newsource`의 실험용 `PlayerAttack_Custom.cs`/`SwordProjectile_Custom.cs`, 이미 `#if false`로 비활성화됨) 정리 여부 결정
