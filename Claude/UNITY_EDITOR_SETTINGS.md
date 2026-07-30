# Unity Editor Manual Setup Checklist

## 공통 UI 규격 치트시트
기준 해상도 1920 × 1080 (Landscape, Full HD). Screen Space 요소는 px 단위, World Space 요소는 world unit 단위.

| 요소 | 타입 | 크기 (W×H) | 비고 |
|---|---|---|---|
| Canvas_ScreenSpace | Screen Space | 1920 × 1080 | Reference Resolution, Match 0.5 |
| UI_Inventory | Screen Space | 1720 × 880 (기존 700에서 확장) | 하단 고정(가로 중앙, 양옆 50px 여백), 화면 아래→위 슬라이드. `CompartmentUI`(구 `InventoryUI`) 연결 완료. 씬 오브젝트 이름 자체는 리네임 안 됨(코드만 Compartment로 정리됨) |
| FrontPocketGrid | Screen Space | 680 × 120 | UI_Inventory 상단 중앙 고정(top-anchor, 위에서 20px 아래), `CompartmentUI._openRiseAmount`(720)만큼만 올라가므로 패널이 닫혀 있어도 항상 peek되어 보임. Grid Layout Group(현재 6칸, FixedColumnCount) — **`FrontPocketGridUI._slotCount`를 바꾸면 `FrontPocketManager._capacity`도 반드시 같은 값으로 맞춰야 함**(둘이 다르면 `Refresh()`에서 `ArgumentOutOfRangeException` 발생, 슬롯 개수 6으로 늘렸다가 `_capacity`가 5로 남아있어 겪은 적 있음) |
| SlotGrid | Screen Space | 820 × 540 | UI_Inventory 하단 영역 중앙(bottom-anchor, 바닥에서 80px 위) — 패널이 닫히면 peek 영역 밖이라 안 보임 |
| Prefab_ItemSlot(구 Prefab_InventorySlot) | Screen Space | 120 × 120 | Compartment 8×4=32칸/FrontPocket 5칸 공용, Spacing 20×20. `ItemSlotUI`(구 `InventorySlotUI`) 부착, 드래그 앤 드롭으로 슬롯 간 아이템 이동/스왑 가능(Compartment ↔ FrontPocket 포함), 마우스 호버 시 `ItemTooltipUI` 툴팁 표시(아래 "아이템 툴팁" 항목 참고). `Image_Icon`의 `Image.Preserve Aspect`가 켜져 있어(신규) 100×100 박스에 꽉 채워 늘어나지 않고 스프라이트 원본 비율 그대로 표시됨(프리팹 반영 완료) |
| Panel_ItemTooltip | Screen Space | 320 × 120(가변, `Content Size Fitter`로 텍스트 길이에 따라 세로 자동 조정 권장) | `Canvas_ScreenSpace` 직속 자식(다른 Panel들과 동일 위치), `ItemTooltipUI` + `CanvasGroup` 부착. 커서를 따라다니므로 위치는 코드가 매 프레임 갱신 - 아래 "아이템 툴팁" 항목 참고 |
| Panel_ItemTooltip/Text_Name | Screen Space | 300 × 40 | 상단, 굵게/강조 스타일. `ItemTooltipUI._nameText`에 연결 |
| Panel_ItemTooltip/Text_Description | Screen Space | 300 × 80 | `Text_Name` 아래, 여러 줄 표시 가능(Wrapping 켬). `ItemTooltipUI._descriptionText`에 연결 - 설명이 없는 아이템은 코드가 이 오브젝트를 자동으로 비활성화함 |
| Prefab_ItemSlot/CountText | Screen Space | 60 × 30 | 슬롯 우하단 정렬, 아이템 개수 표시 |
| Prefab_ItemSlot/CooldownOverlay(신규) | Screen Space | 100 × 100(Image_Icon과 동일 크기, 정중앙 겹침) | 쿨타임형 아이템(축구공/시계/지우개) 사용 중 아이콘을 어둡게 덮는 방사형 오버레이. `Image` 컴포넌트(기본 비활성), Color 검정 반투명 `(0, 0, 0, 0.7)`, Image Type: Filled / Fill Method: Radial 360 / Fill Origin: Top / Clockwise 체크 - `ItemSlotUI._cooldownOverlayImage`에 연결까지 프리팹에 이미 반영 완료(자동 생성). 코드가 매 프레임 `fillAmount = 남은쿨타임/전체쿨타임`(1=완전히 어두움 → 0=완전히 밝음)을 갱신해 시계방향으로 밝아지는 연출을 만듦 - 아래 "아이템 쿨타임 오버레이(축구공/시계/지우개)" 항목 참고 |
| Room 프리팹 (DungeonGenerator) | World Space | 방마다 아트에 맞게 제작 | 그리드 셀 간격(`DungeonGenerator._settings.RoomSpacing`, Room Generation Settings 안의 `Room Spacing`) 26 unit 기준(방과 방 사이 4칸 간격), N/E/S/W 문 소켓은 방 원점 기준 (0, 9.5)/(9.5, 0)/(0, -9.5)/(-9.5, 0) |
| Prefab_Door | World Space | 4 × 1 (world unit) | 남북(North/South) 연결 기준 로컬 스케일, 동서 연결이면 90도 회전되어 축이 뒤바뀜. 간격 4칸 통로를 정확히 막도록 길이 맞춤. 두 짝(`Door_1`/`Door_2`)으로 나뉜 스프라이트 구조 — `Door._spriteRenderers`(배열)에 둘 다 연결해야 열렸을 때 함께 숨겨짐, 아래 "Door 스프라이트 숨김" 항목 참고 |
| LoadingScreen | Screen Space | 1920 × 1080 (풀스크린) | `Canvas_ScreenSpace` 하위, 검정 단색 `Image`. 씬 시작 시 기본 활성 상태 |
| Prefab_Enemy_WaterBottle | World Space | `Prefab_Enemy_Dummy`와 동일 스케일(1×1 unit) | `EnemyDummy`와 달리 물리 이동을 위해 `Rigidbody2D` 필요(Body Type: Dynamic, Gravity Scale: 0). `MeleeEnemy` 상속 |
| Prefab_Enemy_ProteinScoop | World Space | `Prefab_Enemy_Dummy`와 동일 스케일(1×1 unit) | 첫 원거리 몬스터 자리표시자. `RangedEnemy` 상속, `Rigidbody2D` 필요(Body Type: Dynamic, Gravity Scale: 0) |
| Prefab_Enemy_Clock | World Space | `Prefab_Enemy_Dummy`와 동일 스케일(1×1 unit, 자리표시자) | 시계 몬스터. `EnemyClock`(`RangedEnemy` 상속) 부착, `Rigidbody2D` 필요(Body Type: Dynamic, Gravity Scale: 0), `_bombPrefab`에 `Prefab_EnemyClockBomb` 연결 |
| Prefab_EnemyClockBomb | World Space | 기본 1×1 unit(자리표시자) | `EnemyClock`이 목표 지점에 투척하는 시한폭탄. `AttackAreaTelegraph`(자기 자신, 째깍거리는 스프라이트 연출 전용) + `EnemyClockBomb` 부착. **`_explosionTelegraphPrefab`에 `Prefab_AttackTelegraph` 연결 필수**(비워두면 폭발 범위가 안 보이던 기존 문제 재발) - 퓨즈가 다 되면 이 프리팹을 잠깐 소환해 `_explosionAreaScale`만큼 스케일된 폭발 범위를 보여준 뒤(`_explosionTelegraphDuration`) 그 모양 기준으로 판정 |
| Prefab_Enemy_Projectile | World Space | 0.5×0.5 unit (자리표시자, 아트 확정 시 조정) | `RangedEnemy`가 발사하는 투사체. `Collider2D`는 Is Trigger 체크, `Rigidbody2D`는 `EnemyProjectile.Awake()`가 런타임에 Kinematic으로 강제 전환 |
| Prefab_Enemy_Dumbbell/Scissors | World Space | `Prefab_Enemy_Dummy`와 동일 스케일(1×1 unit) | 각각 `MeleeEnemy` 상속, `Rigidbody2D` 필요(Body Type: Dynamic, Gravity Scale: 0). 자리표시자 스프라이트에 색만 다르게 적용(회색/은색) |
| Prefab_Enemy_Book | World Space | `Prefab_Enemy_Dummy`와 동일 스케일(1×1 unit) | `RangedEnemy` 상속(구 `MeleeEnemy`, 근접→원거리 변경됨)으로 교체됨, `Rigidbody2D` 필요(Body Type: Dynamic, Gravity Scale: 0) - 아래 "Prefab_Enemy_Book - 근접에서 원거리로 변경" 항목 참고 |
| Prefab_Enemy_Laptop | World Space | `Prefab_Enemy_Dummy`와 동일 스케일(1×1 unit) | `RangedEnemy` 상속, 기존 `Prefab_Enemy_Projectile` 재사용. `Rigidbody2D` 필요(Body Type: Dynamic, Gravity Scale: 0) |
| Prefab_Enemy_Chalk | World Space | `Prefab_Enemy_Dummy`와 동일 스케일(1×1 unit) | 분필 몬스터. `EnemyChalk`(`RangedEnemy` 상속, 오버라이드 없음) 부착, `Rigidbody2D` 필요(Body Type: Dynamic, Gravity Scale: 0), `_projectilePrefab`에 `Prefab_EnemyChalkProjectile` 연결 |
| Prefab_HealthBar_Boss(신규 제작 필요) | World Space | `Prefab_HealthBar`(300×30)와 동일 구조/크기 | `Prefab_HealthBar`를 복제해 `Image_bg`/`Image_bg2`/`Image_fill`의 스프라이트만 보스 전용으로 교체 - 구조(RectTransform 크기, `HealthBarUI._fillImage` 연결)는 원본과 동일하게 유지. `EnemyManager._bossHealthBarPrefab`에 연결 - 아래 "보스 전용 체력바" 항목 참고 |
| Prefab_Enemy_Bag | World Space | 루트 스케일 2×2, 자식 스프라이트 2장 (0.5×0.5 로컬) | 최종 보스. `EnemyBag`(`RangedEnemy` 상속) 부착 - 아래 "Prefab_Enemy_Bag - 최종 보스(가방)" 항목 참고 |
| Prefab_Enemy_SoccerBall | World Space | `Prefab_Enemy_Dummy`와 동일 스케일(1×1 unit) | `EnemySoccerBall`(`Enemy` 직접 상속, `MeleeEnemy`/`RangedEnemy` 아님) 부착. `Rigidbody2D` Dynamic/Gravity Scale 0, `CapsuleCollider2D` Is Trigger 꺼짐(접촉 데미지가 물리 충돌 기반이라 필수) - 아래 "Prefab_Enemy_SoccerBall - 축구공 몬스터" 항목 참고 |
| Prefab_Enemy_Eraser | World Space | `Prefab_Enemy_Dummy`와 동일 스케일(1×1 unit) | 지우개 몬스터. `EnemyEraser`(`MeleeEnemy` 상속, 오버라이드 없음) 부착 - 접근해서 장판 예고 후 범위 공격만 하는 가장 단순한 근접 몬스터(`WaterBottle` 등과 동일 구조, 상태이상/특수 기믹 없음). `Rigidbody2D` 필요(Body Type: Dynamic, Gravity Scale: 0), `_telegraphPrefab`에 `Prefab_AttackTelegraph` 연결 |
| Prefab_EnemyChalkProjectile | World Space | `Prefab_Enemy_Projectile`과 동일 스케일(0.5×0.5 unit) | `Prefab_Enemy_Projectile` 복제본. `EnemyProjectile._randomSprites`에 분필 색상별 스프라이트를 등록하면 발사할 때마다 그 중 하나를 무작위로 표시 |
| Prefab_AttackTelegraph | World Space | 기본 1×1 unit 스프라이트, 런타임에 `MeleeEnemy._attackAreaScale`로 스케일 조정됨(기본값 (1,1) = 프리팹 원본 크기 그대로) | `MeleeEnemy`가 공격 전 정지 상태에서 자식으로 Instantiate. 빨간 반투명 원(placeholder), `AttackAreaTelegraph`(`SpriteRenderer`+`PolygonCollider2D` 필수) 부착, SortingOrder 1(적 스프라이트 SortingOrder 4보다 아래) — 아래 "몬스터 공격 범위 모양(AttackAreaTelegraph)" 항목 참고 |
| PlayerHealthBar | Screen Space | 400 × 60 | `Canvas_ScreenSpace` 자식, 화면 좌상단 고정(Anchor/Pivot `(0, 1)`, Anchored Position `(40, -40)`). `PlayerHealthBarUI` 부착 — `HealthBarUI`(World Space, 몬스터용)와 달리 Player를 따라다니지 않고 항상 이 위치에 고정. 체력바 위/안에 수치 텍스트(`TextMeshProUGUI`, 예: 250×30) 배치해 `_healthText`에 연결 — 아래 "Player 체력바 수치 표시" 항목 참고 |
| StatusEffectBar | Screen Space | 300 × 100(아이템 버프 아이콘도 같이 뜨므로 개수가 늘면 폭 확장 검토) | `UI_Inventory`(Panel_Inventory) 자식으로 배치, Anchor `(0.5, 1)`/Pivot `(0.5, 0)`(패널 상단 중앙 기준), Anchored Position `(0, 20)` — 패널 자체의 RectTransform에 붙어있어 `CompartmentUI`가 슬라이드시킬 때 같이 움직임(닫힘 상태에선 peek된 패널 바로 위, 열림 상태에선 열린 패널 바로 위로 따라 올라감). `StatusEffectBarUI` 부착, Horizontal Layout Group으로 아이콘 자동 정렬(디버프 + 아이템 버프 아이콘이 같은 줄에 함께 표시됨) - 아래 "아이템 버프 아이콘" 항목 참고 |
| Prefab_StatusEffectIcon | Screen Space | 80 × 80 | `StatusEffectIconUI` 부착. 아이콘 Image(80×80) + 남은시간 텍스트 + 스택 카운트 텍스트 |
| Prefab_StatusEffectIcon/RemainingTimeText | Screen Space | 40 × 24 | 아이콘 우하단 정렬, 남은 지속시간(초)을 정수로 표시 |
| Prefab_StatusEffectIcon/StackCountText(신규) | Screen Space | 40 × 24 | 아이콘 좌상단 정렬(RemainingTimeText와 겹치지 않게 반대쪽), 분필/가위/책처럼 여러 번 먹을수록 누적되는 영구 버프의 누적 횟수를 "x2", "x3"처럼 표시. `StatusEffectIconUI._stackCountText`에 연결까지 프리팹에 이미 반영 완료(자동 생성) - 아래 "영구 버프 스택 카운트 표시" 항목 참고 |
| Panel_Settings | Screen Space | 900 × 700 | `MainScene`의 `Canvas` 자식, 화면 중앙(Anchor/Pivot `(0.5, 0.5)`, Anchored Position `(0, 0)`). `SettingsPanelUI` 부착, 기본 비활성(`Button_Option` 클릭 시 열림) |
| Panel_Settings/Text_Title | Screen Space | 700 × 100 | 패널 상단 중앙, `(0, 270)`, "Settings" |
| Panel_Settings/BgmRow (Label+Slider) | Screen Space | 라벨 200×60 + Slider 500×40 | 좌우 배치, 세로 위치 `(0, 100)`. 라벨 "BGM Volume" |
| Panel_Settings/SfxRow (Label+Slider) | Screen Space | 라벨 200×60 + Slider 500×40 | 좌우 배치, 세로 위치 `(0, 0)`. 라벨 "SFX Volume" |
| Panel_Settings/ResolutionRow (Label+Dropdown) | Screen Space | 라벨 200×60 + Dropdown 400×60 | 좌우 배치, 세로 위치 `(0, -100)`. 라벨 "Resolution", `TMP_Dropdown` |
| Panel_Settings/Button_Close | Screen Space | 200 × 70 | 패널 하단 중앙, `(0, -280)`. "Close" |
| Panel_GameClear | Screen Space | 1920 × 1080 (풀스크린) | `Canvas_ScreenSpace` 하위, 검정 반투명(`LoadingScreen`과 같은 관례) `Image` 배경. 기본 비활성. 게임 클리어/게임 오버 공용 패널(`GameResultPanelUI`, 아래 항목 참고) — 텍스트만 바꿔서 재사용, 별도의 Panel_GameOver는 만들지 않음 |
| Panel_GameClear/Text_Clear | Screen Space | 500 × 200 | 화면 중앙 `(0, 0)`. `TextMeshProUGUI`, `GameResultPanelUI._titleText`에 연결됨. 기본 텍스트 "Clear"는 `Show("GAME CLEAR")`/`Show("GAME OVER")` 호출 시 코드가 덮어씀 |
| Panel_GameClear/Button_MainMenu | Screen Space | 300 × 80 | 화면 중앙 `(0, -80)`. "메인 메뉴로", `OnClick`을 `SceneTransitionManager.LoadMainScene`에 연결 |

## Prefab_Enemy_SoccerBall - 축구공 몬스터 (신규)
다른 몬스터(MeleeEnemy/RangedEnemy 상속)와 달리 플레이어를 추적하지 않고 무작위 배회 + 구르기/점프 스킬을 쓰는
`EnemySoccerBall`(`Enemy` 직접 상속) 전용 구조. `Prefab_Enemy_SoccerBall`에 컴포넌트 연결까지는 코드로
반영해뒀지만, 이 몬스터는 기존 `EnemyAnimationBase`(Idle+Attack 두 상태, Attack Trigger 하나) 공용 컨트롤러로
표현이 안 되는 상태(구르기=지속되는 Bool 상태, 점프=별도 Trigger)가 필요해서 전용 Animator Controller를
새로 만들어야 함(다른 몬스터처럼 override controller로 클립만 바꾸는 방식이 아님).

- [ ] `Assets/Animations/Enemy/SoccerBall/` 폴더에 전용 `AnimatorController`(override 아님, 새 컨트롤러) 생성
- [ ] 파라미터 2개 추가: `IsRolling`(Bool), `Jump`(Trigger) - `EnemySoccerBall.cs`가 정확히 이 이름으로 `Animator.SetBool`/`SetTrigger` 호출함(오타 주의)
- [ ] 상태 3개 구성: `Idle`(기본 상태) / `Roll`(이동 애니메이션) / `Jump`(도약 애니메이션)
- [ ] 전환 - `Any State → Roll`: 조건 `IsRolling == true`, Has Exit Time 끔(즉시 전환) / `Roll → Idle`: 조건 `IsRolling == false`, Has Exit Time 끔
- [ ] 전환 - `Any State → Jump`: 조건 `Jump`(Trigger) / `Jump → Idle`: Has Exit Time 켬(클립 재생 끝나면 자동 복귀, 조건 없음 - 기존 `Attack → Idle` 전환과 동일한 관례)
- [ ] `Idle`/`Roll`/`Jump` 각 상태에 알맞은 애니메이션 클립 연결(자리표시자 스프라이트라도 무방)
- [ ] `Prefab_Enemy_SoccerBall`의 `Animator` 컴포넌트 `Controller`를 위에서 만든 전용 컨트롤러로 교체(현재 `ScissorAnimation.overrideController`가 임시로 연결돼 있음 - 다른 몬스터 프리팹을 복제해서 만든 자리표시자이므로 반드시 교체 필요)
- [ ] `EnemySoccerBall._jumpTelegraphPrefab`에 `Prefab_AttackTelegraph`(빨간 장판, 색상 변형 중 아무거나) 연결 - 비워두면 점프해도 장판/피해 없이 도약만 함
- [ ] `EnemySoccerBall`의 나머지 인스펙터 값(구르기 배율/지속시간, 점프 지속시간, 접촉 데미지 간격 등)은 기본값으로 채워져 있으니 밸런스에 맞게 조정
- [ ] `CapsuleCollider2D`가 Is Trigger **꺼짐** 상태인지 확인(접촉 데미지가 물리 충돌 `OnCollisionEnter2D`/`OnCollisionStay2D` 기반이라 트리거면 접촉 데미지가 발동하지 않음 - 기본값 그대로면 이미 꺼져 있음)
- [ ] 이 프리팹을 사용할 방의 `EnemySpawnPoint._enemyPrefab`에 연결해야 실제로 스폰됨

## Prefab_Enemy_Scissors - 원형에서 부채꼴 공격으로 변경 (수정)
Scissors의 공격 범위가 원형에서 그웬(LoL) Q처럼 플레이어를 향한 부채꼴로 바뀜(코드 반영 완료,
`EnemyScissors.GetTelegraphRotation()`). 장판 프리팹 자체를 부채꼴 모양으로 새로 만들어야 함.

- [ ] Scissors 전용 부채꼴 장판 프리팹 제작 - 스프라이트와 `Collider2D`(Polygon 권장) 모두 부채꼴 모양으로, **기준(0도) 방향이 반드시 위쪽(+Y)을 향하도록** 그릴 것(다른 Room 프리팹의 문 방향과 동일한 관례 - 코드가 이 기준으로 실제 플레이어 방향만큼 회전시킴). 좌우 대칭이어야 회전 시 어색하지 않음
- [ ] `EnemyScissors`의 `Attack Range`/`Telegraph Prefab`(위 새 부채꼴 프리팹)/`Attack Area Scale`(부채꼴 크기·비율) 연결 및 조정 - 부채꼴이 넓을수록(각도) 스프라이트 자체를 넓게 그려야 함(코드에는 별도 각도 파라미터가 없고 스프라이트/Collider2D 모양 자체가 곧 판정 범위)
- [ ] 회전축 확인 - 몬스터 자신의 자식으로 생성되므로 몬스터 프리팹 자체가 회전돼 있으면(현재는 없음) 부채꼴 방향이 그만큼 같이 틀어짐
