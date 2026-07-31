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
| Prefab_ItemSlot/LockedOverlay(신규) | Screen Space | 120 × 120(슬롯 전체 크기, 정중앙 겹침) | 지퍼 엉킴(ZipperTangle) 상태이상으로 잠긴 Compartment 슬롯을 완전히 덮는 오버레이. `Image` 컴포넌트(기본 비활성, Simple 타입), Color 기본 `(0.15, 0.1, 0.25, 0.75)` - `ItemSlotUI._lockedOverlayImage`에 연결까지 프리팹에 이미 반영 완료(자동 생성). 색/투명도는 취향껏 조정 가능 - 아래 "지퍼 엉킴 - 인벤토리 슬롯 잠금" 항목 참고 |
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
| Panel_GameClear | Screen Space | 1920 × 1080 (풀스크린) | `Canvas_ScreenSpace` 하위, 배경 `Image`(`GameResultPanelUI._backgroundImage`, GameScene에 이미 연결됨 - 기본은 `LoadingScreen`과 같은 검정 반투명, `ClearBackground`/`GameOverBackground` 스프라이트가 채워져 있으면 상황에 맞게 갈아끼워짐, 신규). 기본 비활성. 게임 클리어/게임 오버 공용 패널(`GameResultPanelUI`, 아래 항목 참고) — 텍스트/배경만 바꿔서 재사용, 별도의 Panel_GameOver는 만들지 않음 |
| Panel_GameClear/Text_Clear | Screen Space | 500 × 200 | 화면 중앙 `(0, 0)`. `TextMeshProUGUI`, `GameResultPanelUI._titleText`에 연결됨. 기본 텍스트 "Clear"는 `ShowClear()`/`ShowGameOver()` 호출 시 코드가 덮어씀 |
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
`EnemyScissors.GetTelegraphRotation()`). 부채꼴 스프라이트(`Fan-shaped_Indicator_60degree.png`/`90degree.png`,
`Assets/Resources/`)와 전용 장판 프리팹(`Prefab_AttackTelegraph 1.prefab`, `Prefab_Enemy_Scissors._telegraphPrefab`에
이미 연결됨)까지 준비 완료.

애초에 코드는 "스프라이트가 위쪽(+Y, 12시)을 향해 그려져 있다"고 가정했는데, 실제로 그린 스프라이트는
그 기준이 아니라 시계 방향으로 6시(남쪽)/8시 방향으로 그려짐 - 이 어긋남을 하드코딩 대신 `EnemyScissors`에
새로 추가한 `Sprite Base Angle`(`_spriteBaseAngle`, 기본 -90 = 남쪽/6시 기준)로 보정하도록 변경(코드 반영 완료,
`WhipAttackVisual._invertCurlDirection`과 동일하게 "재빌드 없이 인스펙터에서 바로 조정 가능"한 관례를 따름).

- [ ] **(권장)** 실제로 플레이 모드에서 Scissors 근처로 접근해 공격을 맞아보고 부채꼴이 플레이어 쪽을 정확히 향하는지 확인 - `Sprite Base Angle`은 이제 가장자리가 아니라 부채꼴 "가운데(이등분선)" 기준(`-120`)으로 맞춰둠(가장자리 기준으로 잡으면 목표 기준 절반 각도만큼 한쪽으로 치우쳐 보이는 문제가 있었음 - "공격이 왼쪽으로 향한다"는 리포트로 발견). 그래도 어긋나 있으면 조금씩 더 조정
- [ ] 부채꼴이 위아래/좌우가 뒤집혀 보이면(180도 반대) `Sprite Base Angle`에 180을 더하거나 빼서 맞추면 됨
- [ ] `Attack Area Scale`(부채꼴 크기·비율)은 필요에 따라 조정 - 부채꼴이 넓을수록(각도) 스프라이트 자체를 넓게 그려야 함(코드에는 별도 각도 파라미터가 없고 스프라이트/`Collider2D` 모양 자체가 곧 판정 범위)
- [ ] 회전축 확인 - `EnemyScissors`가 이제 이동 방향으로 몸체를 회전시키지만(아래 "이동 방향 몸체 회전" 항목 참고), `Instantiate(prefab, position, rotation, parent)`의 `rotation` 인자는 부모(몬스터)의 회전과 무관하게 항상 월드 기준으로 적용되고, Telegraph 상태 동안은 몬스터가 더 이상 이동/회전하지 않으므로(장판이 떠 있는 내내 부모 회전이 고정됨) 부채꼴 방향은 몬스터 몸체 회전과 무관하게 항상 `GetTelegraphRotation()` 계산값(플레이어 방향) 그대로 유지됨(코드 확인 완료, 실제 플레이로 재확인 권장)

### 이동 방향으로 몸체 회전 (신규)
Scissors가 이동하는 동안 실제 이동 방향(=Chase 상태에서 항상 플레이어 방향)을 바라보도록 몸체
(`transform.rotation`)를 회전시킴(코드 반영 완료: `MeleeEnemy.OnMove(Vector2)` 훅 + `EnemyScissors`
오버라이드). `Rigidbody2D`의 `Constraints`가 `Freeze Rotation`으로 설정돼 있어도(물리 충돌로 인한
회전은 계속 차단됨) 스크립트가 `transform.rotation`을 직접 갱신하므로 정상적으로 이동 방향을 향함.
부채꼴 장판 회전과는 완전히 별개 필드(`_bodySpriteBaseAngle`, 기본 180 - 본체 스프라이트가 왼쪽을
보고 그려져 있다는 가정)로 계산되므로 서로 간섭하지 않음.

- [ ] 실제 플레이로 Scissors를 여러 방향으로 이동시켜보며 몸체가 이동 방향을 정확히 바라보는지 확인 - 반대/엇나간 방향을 보면 `EnemyScissors._bodySpriteBaseAngle`을 조정
- [ ] 공격(장판 예고~판정) 도중에는 몸체 회전이 멈춰야 정상(이동을 멈추므로) - 부채꼴 방향이 이 정지된 몸체 회전과 무관하게 여전히 플레이어 쪽을 정확히 향하는지 함께 확인

### 부채꼴 스프라이트 회전축(Pivot) (신규)
스프라이트 기본 Pivot이 Center(도형 정중앙)라 회전 시 시전 위치가 아니라 도형 한가운데를 축으로 돌고
있었음 - 두 스프라이트 모두 꼭짓점이 오른쪽 위라는 확인에 따라 Custom Pivot을 `(0.97, 1)`로 통일
(`.meta` 파일에 반영 완료, 처음엔 픽셀 분석으로 왼쪽 위/왼쪽 중간으로 잘못 추정했다가 정정됨).

- [ ] **(필수)** Sprite Editor로 두 스프라이트를 열어(Assets/Resources에서 선택 → Inspector → Sprite Editor) 초록 피벗 핸들이 실제 꼭짓점(뾰족한 지점) 위에 정확히 있는지 육안으로 확인 - 픽셀 분석 기반 추정치라 오차가 있을 수 있음, 어긋나 있으면 핸들을 드래그해서 미세 조정
- [ ] **(필수, 중요)** `Prefab_AttackTelegraph 1.prefab`의 `PolygonCollider2D`(`m_Points`)는 예전 Pivot(Center) 기준으로 만들어진 좌표라서, Pivot을 옮긴 지금은 시각적 스프라이트와 실제 판정 범위(Collider)가 서로 어긋나 있을 가능성이 높음 - Sprite Editor에서 "Generate Physics Shape"를 다시 실행하거나, `PolygonCollider2D`의 "Edit Collider"로 점들을 새 스프라이트 모양에 맞게 다시 그려야 함
- [ ] 재조정 후 반드시 플레이 모드에서 실제로 맞아보며 판정 범위가 눈에 보이는 부채꼴 모양과 일치하는지 확인

## 상태이상 전면 재개편 (수정)
"젖음(물병)=공속감소 / 지퍼 엉킴(축구공)=인벤토리 랜덤 칸수 잠금 / 찢어짐(가위)=방 이동마다 아이템 분실 /
더러움(분필·지우개)=이동속도감소" 요청에 따라 `StatusEffectType`/`PlayerStatusEffects`를 전면 교체(코드 반영
완료). `Dirty`(더러움)가 새 enum 값으로 추가됨(맨 뒤 인덱스 3 - 씬에 저장된 기존 값 인덱스 유지 목적).
`GameScene`의 `StatusEffectBarUI._iconEntries`도 직접 갱신: Type2(찢어짐)는 가위 아이템 아이콘 재사용, Type3
(더러움, 신규)은 기존에 Type2에 잘못 붙어있던 "더러움" 라벨/아이콘을 그대로 옮겨옴.

- [ ] 실제 플레이로 4종 몬스터(물병/축구공/가위/분필/지우개)에게 맞아보고 상태이상 아이콘 4개가 각각 올바른 이름/설명으로 뜨는지 확인
- [ ] `Icon Entries` 각 항목의 아이콘 스프라이트가 마음에 안 들면(자동으로 다른 아이템 아이콘을 재사용해 임시로 채워둔 것들이 있음) 원하는 스프라이트로 교체
- [ ] `PlayerStatusEffects`의 각 지속시간/배율(`Zipper Tangle Duration` 등)은 기본값으로 채워져 있으니 밸런스에 맞게 조정

## 지퍼 엉킴 - 앞주머니(핫바) 랜덤 슬롯 잠금 (수정)
축구공(`EnemySoccerBall`)의 접촉 데미지/점프 착지 공격에 맞으면 70% 확률로(`_zipperTangleChance`,
인스펙터에서 조정 가능) 걸리도록 변경됨. 잠금 대상은 메인 인벤토리(Compartment)가 아니라 앞주머니
(FrontPocket, 5칸)이며, 전체가 아니라 무작위 1~2칸만(`PlayerStatusEffects._zipperTangleLockedSlotCountMin/Max`,
기본 1~2) 잠김 - 걸려있는 동안 잠긴 칸의 숫자키(핫바) 입력만 무시되고(`FrontPocketManager.UseSlot`이
해당 인덱스에서 즉시 반환) 나머지 칸은 정상 사용 가능. 잠긴 칸에만 `LockedOverlay`가 표시됨(코드 반영
완료: `FrontPocketManager._lockedSlots`/`LockRandomSlots`/`UnlockAllSlots`, `FrontPocketGridUI.Refresh`가
`Compartment GridUI`와 동일하게 인덱스별로 `IsSlotLocked` 폴링). `Prefab_ItemSlot`의 `LockedOverlay`는
Compartment/FrontPocket 두 그리드가 같은 프리팹을 재사용하므로 이미 앞주머니 슬롯에도 존재함(별도
프리팹 작업 불필요).

- [ ] 실제 플레이로 축구공에게 여러 번 맞아보고 대략 70% 빈도로 지퍼 엉킴이 걸리는지, 걸린 동안 앞주머니 1~2칸에만 잠금 오버레이가 뜨고 그 칸의 숫자키만 먹통이 되는지(나머지 칸은 정상 사용) 확인
- [ ] 시간이 지나 상태이상이 풀리면 잠겼던 칸의 핫바가 다시 정상 작동하는지 확인

## 시계 폭탄 - 폭발 시점 애니메이션 위상 동기화 수정 (수정)
`EnemyClockBomb`의 째깍거리는 애니메이션이 투척되는 동안부터 이미 루프 재생 중이었는데, 착지 시점의
`SyncAnimationToFuse()`가 `Animator.speed`만 재조정하고 재생 위치(위상)는 그대로 둬서, 폭발 시점에
정확히 1바퀴가 지나 항상 "착지 시점과 같았던 임의의 위상"으로 되돌아올 뿐 마지막 프레임과는 무관했던
버그 수정. 착지 시점에 `Animator.Play(stateInfo.fullPathHash, 0, 0f)`로 위상을 0으로 강제 리셋한 뒤
speed를 맞추도록 변경(코드 반영 완료) - 이제 폭발 순간에 정확히 마지막 프레임이 재생됨.

- [ ] 실제 플레이로 시계 몬스터의 폭탄을 여러 번 맞아보며(또는 관찰하며) 착지 후 째깍거리다가 폭발하는 순간 애니메이션이 정확히 마지막 프레임에서 터지는지 확인

## 게임 클리어/오버 화면 - 화면 잘림 수정 + 제목 텍스트 제거 (수정)
`Panel_GameClear`(`GameResultPanelUI`)의 `RectTransform`이 앵커 (0.5,0.5)~(0.5,0.5) + `SizeDelta`
1920x1080(레퍼런스 해상도 크기로 고정)으로 되어 있어, 실제 화면 비율이 16:9(1920x1080)가 아닌
기기(특히 Android, 종횡비가 제각각)에서는 Canvas Scaler(Match 0.5)가 계산하는 실제 캔버스 크기가
1920x1080보다 한쪽 축이 작아지면서 패널 상/하 또는 좌/우 끝부분이 화면 밖으로 밀려나 잘려 보이는
문제가 있었음 - 앵커를 (0,0)~(1,1) + `SizeDelta` (0,0)(부모를 항상 꽉 채우는 스트레치)로 변경해 어떤
종횡비에서도 절대 잘리지 않도록 수정(코드 반영 완료, 배경 아트가 약간 늘어나 보일 수는 있으나 화면
밖으로 잘리지는 않음). 슬라이드 연출(`_dropDistance`만큼 위에서 내려오는 애니메이션)은 `anchoredPosition`
오프셋만 사용하므로 스트레치 앵커에서도 그대로 동작함.

제목 텍스트(`Text_Clear`, "GAME CLEAR"/"GAME OVER" 표시)는 완전히 삭제됨 - `victory_main.png`/
`defeat_main.png` 배경 아트 자체가 상황을 충분히 전달한다고 판단(코드 반영 완료: `GameResultPanelUI._titleText`
필드 및 `Show()`의 텍스트 설정 로직 제거, 씬에서 `Text_Clear` 오브젝트 삭제).

`_backgroundImage`는 `GameScene`에 이미 연결돼 있고, `Clear Background`에는 `victory_main.png`,
`Game Over Background`에는 `defeat_main.png`가 연결되어 있음(둘 다 완료, 별도 작업 불필요).

- [ ] 플레이해서 게임 클리어/오버 화면을 각각 띄워보고 배경 이미지가 화면 어디에서도(특히 세로로 긴/가로로 넓은 해상도로 Game 뷰를 바꿔가며) 잘리지 않고 전체를 채우는지 확인
- [ ] 제목 텍스트가 사라진 자리가 허전하면 배경 이미지 교체 또는 새로운 UI 요소 추가는 별도 요청 시 진행
