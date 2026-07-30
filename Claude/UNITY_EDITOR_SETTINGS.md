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

## 아이템 버프 아이콘 (신규)
"다음 방 한정" 버프 아이템(아령=공격력/책·노트북=공속/가위=치명타확률)을 사용하면, 기존 디버프(Wet/ZipperTangle/Torn)
아이콘과 완전히 같은 영역(`StatusEffectBar`)에 같은 방식으로 아이콘이 뜨도록 확장됨(코드 반영 완료).

- [ ] 씬의 `StatusEffectBar` 오브젝트에서 `StatusEffectBarUI`의 `Combat Stats`(`_combatStats`)에 Player의 `PlayerCombatStats` 컴포넌트 연결(기존 `Status Effects` 필드 바로 아래에 새로 생김)
- [x] `Buff Icon Entries`(`_buffIconEntries`) 배열: `AttackPower`→분필 아이콘, `AttackSpeed`→가위 아이콘, `MaxHealth`→책 아이콘(GameScene에 이미 반영). **`CritChance` 항목은 삭제됨**(어떤 아이템도 치명타 확률을 주지 않아 죽은 항목이었음 - 아래 "영구 버프 스택 카운트 표시" 항목 참고)
- [ ] 버프 아이콘은 초 단위 카운트다운이 없고(방을 클리어해야 사라짐) 잔여시간 텍스트가 자동으로 숨겨지므로 별도 설정 불필요
- [ ] `Icon Entries`/`Buff Icon Entries` 배열의 각 항목에 `Display Name`/`Description` 채워넣기 - 아이템 툴팁처럼 마우스를 올리면 표시됨(비워두면 아무것도 안 뜸, 아이콘은 그대로 보임)
- [ ] `Prefab_StatusEffectIcon`의 아이콘 `Image`(또는 슬롯 배경)에 `Raycast Target`이 켜져 있는지 확인 - 꺼져 있으면 마우스 호버 이벤트 자체가 안 잡혀 툴팁이 안 뜸(`Prefab_ItemSlot`과 동일한 요구사항)

## 지속시간 아이템 버프 아이콘(축구공/시계) (신규)
축구공(공격 사거리 +20%, 1분 지속)/시계(이동 속도 +30%, 1분 지속)는 "다음 방 한정" 버프(아령/책/가위)와 달리
실제 초 단위로 풀리는 지속시간 버프라서, 디버프 아이콘과 동일하게 카운트다운이 함께 표시되도록 별도 배열로
추가함(`BuffType`에 `AttackRange`/`MoveSpeed` 추가, `PlayerItemBuffs.GetRemainingDuration` 신규, 코드 반영 완료).

- [x] 씬의 `StatusEffectBar` 오브젝트에서 `StatusEffectBarUI`의 `Item Buffs`(`_itemBuffs`)에 Player의 `PlayerItemBuffs` 컴포넌트 연결(씬 파일에 이미 존재하는 fileID 참조라 코드로 직접 연결, GameScene 반영 완료)
- [x] `Timed Buff Icon Entries`(`_timedBuffIconEntries`) 배열에 `AttackRange`→축구공 아이콘, `MoveSpeed`→시계 아이콘 등록 완료(GameScene 반영). ※ 이 배열에 `AttackPower`(분필)/`AttackSpeed`(가위) 타입 항목도 섞여 들어가 있는데, 이 둘은 시간제한 버프가 아니라서(`PlayerItemBuffs.GetRemainingDuration`이 처리 못 함) 절대 활성화되지 않는 죽은 항목임 - 정리하려면 배열에서 제거해도 되고 방치해도 동작엔 문제 없음
- [ ] 두 항목 모두 `Display Name`/`Description`을 채워넣으면 마우스 호버 시 툴팁으로 표시됨(SoccerBall.asset/Clock.asset의 `_displayName`/`_description`과 같은 문구 사용 권장)
- [ ] 이 아이콘들은 `Icon Entries`(디버프)와 동일하게 카운트다운 텍스트가 자동으로 표시되므로 별도 설정 불필요(`Buff Icon Entries`처럼 숨겨지지 않음)

## 무효화 보호막 아이콘(지우개) (신규)
지우개(`ShieldItemData`)로 생성하는 무효화 보호막(`PlayerHealth.ActivateShield`/`_hasShield`)도 상태이상 바에
아이콘으로 표시되도록 추가함 - 지속시간이 아니라 "피격 1회로 소모"되는 방식이라 축구공/시계처럼 카운트다운은
없고, 아령/책/가위(영구 버프)와 동일하게 켜짐/꺼짐(bool)만 표시됨(코드 반영 완료).

- [x] 씬의 `StatusEffectBar` 오브젝트에서 `StatusEffectBarUI`의 `Player Health`(`_playerHealth`)에 Player의 `PlayerHealth` 컴포넌트 연결(씬 파일에 이미 존재하는 fileID 참조라 코드로 직접 연결, GameScene 반영 완료)
- [x] `Shield Icon Entry`(`_shieldIconEntry`)에 Eraser.asset과 동일한 아이콘/이름/설명 등록 완료(GameScene 반영)
- [ ] 카운트다운 텍스트는 자동으로 숨겨지므로(`HideRemainingTime`) 별도 설정 불필요

## 영구 버프 스택 카운트 표시 (신규)
분필(공격력)/가위(공격속도)/책(최대체력)은 여러 개를 먹으면 효과가 계속 누적되는 스택형 영구 버프인데,
기존엔 아이콘이 켜짐/꺼짐만 표시하고 몇 번 먹었는지는 안 보였음 - 이제 `StatusEffectIconUI`에 스택 카운트
텍스트("x2", "x3"...)가 추가되어 몇 번 누적됐는지 함께 표시됨(`PlayerCombatStats.GetBuffStackCount`,
`PlayerHealth.MaxHealthBuffStackCount` 신규, 코드 반영 완료). 1회만 먹었을 때는 "x1"을 굳이 안 띄우고 숨김.
`BuffType`에 `MaxHealth`(기존 `CritChance` 자리 그대로 두고 맨 뒤에 추가 - 씬에 저장된 기존 값들의 정수
인덱스가 깨지지 않도록)가 추가돼 책도 이제 이 배열로 아이콘이 뜸(`GameScene`에 이미 반영됨).

- [x] `Prefab_StatusEffectIcon`에 `StackCountText`(`TextMeshProUGUI`) 자식 오브젝트 추가 및 `StatusEffectIconUI._stackCountText` 연결 완료(프리팹 파일에 직접 반영, 별도 작업 불필요) - **이 필드가 비어있던 상태에서 실제로 `NullReferenceException`이 발생했고, `StatusEffectBarUI.Update()`의 아이콘 캐싱 순서 버그와 겹쳐 아이콘이 매 프레임 무한 복제되는 문제로 이어졌던 것을 확인, 함께 수정함**(아래 "버그: 상태이상 아이콘 무한 복제" 항목 참고)
- [ ] 다른 아이콘 종류(디버프/시간제한 버프/보호막)는 코드가 알아서 `HideStackCount()`를 호출해 텍스트를 숨기므로 별도 설정 불필요

## 아이템 쿨타임 오버레이(축구공/시계/지우개) (신규)
쿨타임형 아이템(사용해도 소비되지 않는 축구공/시계/지우개, 위 "재사용형 아이템" 항목 참고)을 사용하면
앞주머니/메인 인벤토리 슬롯의 아이콘이 어두워지고, 쿨타임이 돌아갈수록 시계방향으로 밝아지는 방사형
오버레이가 표시되도록 함(`ItemData.GetCooldownDuration`/`GetCooldownRemaining` 신규 훅, `ItemSlotUI`가
매 프레임 폴링해 `Image.fillAmount` 갱신, 코드 반영 완료). 쿨타임이 없는 아이템(물통/분필/책/가위)은
오버레이가 항상 꺼져 있어 기존 모습 그대로 보임.

- [x] `Prefab_ItemSlot`에 `CooldownOverlay`(`Image`, 기본 비활성) 자식 오브젝트 추가 완료 - Image_Icon과 동일 크기로 겹쳐놓고 `CountText`보다 먼저(= 렌더링 순서상 아래) 배치해 개수 텍스트가 가려지지 않도록 함, Type: Filled / Fill Method: Radial 360 / Fill Origin: Top / Clockwise 설정 및 `ItemSlotUI._cooldownOverlayImage` 연결까지 프리팹 파일에 직접 반영(별도 작업 불필요)
- [ ] 색상/투명도(현재 검정 `(0,0,0,0.7)`)가 마음에 안 들면 `CooldownOverlay`의 `Image.Color`만 취향껏 조정
- [x] Compartment/FrontPocket 양쪽 그리드가 같은 `Prefab_ItemSlot`을 공유하므로 프리팹 하나만 고치면 양쪽 모두 적용됨(별도 작업 불필요)

## 버그: 상태이상 아이콘 무한 복제 (수정됨)
`Prefab_StatusEffectIcon`에 `StackCountText`가 아직 연결 안 된 상태로 플레이하면 `StatusEffectIconUI.HideStackCount()`가
`NullReferenceException`을 던지는데, `StatusEffectBarUI.Update()`가 새 아이콘을 `Instantiate`한 직후 딕셔너리에
캐싱하기 **전에** 이 예외를 던지는 호출을 먼저 하고 있었음 - 그래서 캐싱 줄까지 도달하지 못하고, 다음 프레임에
같은 조건으로 또 `Instantiate`가 실행되며 아이콘이 매 프레임 하나씩 끝없이 늘어나는 버그로 이어졌음
("Prefab_StatusEffectIcon이 계속 복제되는데" 리포트로 발견). `StatusEffectBarUI`의 세 `Instantiate` 지점 모두
"Instantiate → 딕셔너리 캐싱 → 나머지 Set* 호출" 순서로 재정렬해 수정 - 이제 `Set*` 호출 중 하나가 예외를
던지더라도 아이콘은 이미 캐싱된 상태라 다음 프레임에 재사용될 뿐 다시 생성되지 않음.

- [ ] 씬을 플레이했다가 중단해 이미 복제된 아이콘이 쌓여있다면(Hierarchy에서 `StatusEffectBar` 하위에
      `Prefab_StatusEffectIcon(Clone)`이 여러 개 보이는 경우) 플레이 모드는 런타임 생성 오브젝트라 씬 에셋에는
      저장되지 않으므로 플레이를 중단하기만 하면 자동으로 사라짐 - 별도 정리 불필요

## 아이템 툴팁 (신규)
아이템 슬롯(Compartment/FrontPocket 공용, `Prefab_ItemSlot`)에 마우스를 올리면 이름/설명을 보여주는 툴팁.
텍스트는 `ItemData` 에셋(SO) 자체에 직접 적어넣는 방식.

- [ ] `Canvas_ScreenSpace` 하위에 `Panel_ItemTooltip`(위 치트시트 표 크기 참고) 생성 - 배경 `Image`(반투명 어두운 색 권장) + 자식으로 `Text_Name`/`Text_Description`(둘 다 `TextMeshProUGUI`) 배치
- [ ] `Panel_ItemTooltip`에 `ItemTooltipUI` 컴포넌트와 `CanvasGroup` 컴포넌트 부착(`CanvasGroup`은 `[RequireComponent]`로 자동 추가됨)
- [ ] `ItemTooltipUI._nameText`에 `Text_Name`, `_descriptionText`에 `Text_Description` 연결
- [ ] `Panel_ItemTooltip`은 항상 활성(Active) 상태로 유지할 것 - `ItemTooltipUI`가 Singleton이라 `SetActive(false)`로 꺼두면 다른 스크립트가 `Instance`를 찾지 못함(내부적으로 `CanvasGroup.alpha`로만 표시/숨김을 제어하므로 GameObject 자체를 끌 필요 없음)
- [ ] 기존에 만들어둔 `ItemData` 에셋들(`HealItemData`/`AttackPowerBuffItemData` 등 인스턴스)에 `Display Name`/`Description` 필드를 채워넣을 것 - 비워두면 툴팁에 에셋 파일명이 그대로 노출됨(예: "HealItemData_Red" 같은 개발용 이름)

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

## 보스 전용 체력바 (신규)
Eraser/Clock/SoccerBall/Bag(현재 보스로 쓰이는 4종)는 `Enemy._isBoss`가 체크되어 있어(코드에서 이미 반영됨),
`EnemyManager`가 스폰할 때 일반 몬스터용 `_healthBarPrefab` 대신 `_bossHealthBarPrefab`을 사용하도록 분기해둠.
크기/위치/구조는 기존 체력바와 완전히 동일하고 스프라이트만 다르게 하는 것으로 확인함(월드 스페이스 유지).

- [ ] `Prefab_HealthBar`(`Assets/Prefabs/Prefab_HealthBar.prefab`)를 복제해 `Prefab_HealthBar_Boss` 생성
- [ ] 복제본의 `Image_bg`/`Image_bg2`/`Image_fill`(3개 자식 Image) 스프라이트를 보스 전용 아트로 교체(구조·`RectTransform` 크기·`HealthBarUI._fillImage` 연결은 그대로 유지 - 셋 다 손대지 않아도 원본 그대로 상속됨)
- [ ] `EnemyManager` 컴포넌트(씬에 배치된 인스턴스)의 `Boss Health Bar Prefab`(`_bossHealthBarPrefab`)에 `Prefab_HealthBar_Boss` 연결 - 비워두면 보스도 일반 체력바로 표시됨(하위 호환, 강제 아님)
- [ ] `Boss Health Bar Offset`(`_bossHealthBarOffset`, 기본 (0,3,0))이 보스 스프라이트 크기보다 충분히 위인지 확인 - 보스는 대부분 일반 몬스터보다 스프라이트/스케일이 훨씬 커서(예: Eraser 6×6 world unit) 기존 일반 몬스터용 오프셋(1)만 쓰면 체력바가 보스 자신의 스프라이트에 가려 화면에 안 보임(실제 발견된 버그) - 보스마다 크기가 다르면 이 값을 공통으로 맞추기보다 가장 큰 보스 기준으로 넉넉하게 잡을 것
- [ ] 새로 만드는 보스 몬스터가 있으면 해당 `Enemy` 파생 컴포넌트의 `Is Boss` 체크박스를 켜야 이 체력바가 적용됨(현재 Eraser/Clock/SoccerBall/Bag 4종 프리팹은 이미 체크되어 있음)

## Prefab_Enemy_Scissors - 원형에서 부채꼴 공격으로 변경 (수정)
Scissors의 공격 범위가 원형에서 그웬(LoL) Q처럼 플레이어를 향한 부채꼴로 바뀜(코드 반영 완료,
`EnemyScissors.GetTelegraphRotation()`). 장판 프리팹 자체를 부채꼴 모양으로 새로 만들어야 함.

- [ ] Scissors 전용 부채꼴 장판 프리팹 제작 - 스프라이트와 `Collider2D`(Polygon 권장) 모두 부채꼴 모양으로, **기준(0도) 방향이 반드시 위쪽(+Y)을 향하도록** 그릴 것(다른 Room 프리팹의 문 방향과 동일한 관례 - 코드가 이 기준으로 실제 플레이어 방향만큼 회전시킴). 좌우 대칭이어야 회전 시 어색하지 않음
- [ ] `EnemyScissors`의 `Attack Range`/`Telegraph Prefab`(위 새 부채꼴 프리팹)/`Attack Area Scale`(부채꼴 크기·비율) 연결 및 조정 - 부채꼴이 넓을수록(각도) 스프라이트 자체를 넓게 그려야 함(코드에는 별도 각도 파라미터가 없고 스프라이트/Collider2D 모양 자체가 곧 판정 범위)
- [ ] 회전축 확인 - 몬스터 자신의 자식으로 생성되므로 몬스터 프리팹 자체가 회전돼 있으면(현재는 없음) 부채꼴 방향이 그만큼 같이 틀어짐

## 앞주머니 6번 슬롯 - 아이템 안 들어가고 단축키도 없던 문제 (수정) - 필수 작업 있음
`FrontPocketGridUI._slotCount`(6)와 `FrontPocketManager._capacity`(5로 남아있었음)가 어긋나 있어서
UI엔 6칸이 보이는데 실제 데이터 슬롯은 5개뿐이었음(`_capacity`를 6으로 수정 완료). 거기에 더해
숫자키 6번 단축키(`HotbarSlot6`) 자체가 입력 액션에 아예 없었음 - `InputSystem_Actions.inputactions`에
추가해뒀음(코드는 반영 완료).

- [ ] **(필수)** `InputSystem_Actions` 애셋을 에디터에서 한 번 열어(또는 그냥 포커스만 줘도) 재임포트되게 하여 `HotbarSlot6` 액션이 실제로 생성됐는지 확인
- [ ] **(필수)** Player의 `PlayerHotbar._slotActions` 배열에 새로 생긴 `HotbarSlot6` 액션을 6번째 항목으로 드래그해서 연결 - 코드로 GUID 참조까지는 안전하게 못 넣어서 직접 연결 필요(안 하면 6번 키를 눌러도 반응 없음)
- [ ] `FrontPocketManager._capacity`(6)/`FrontPocketGridUI._slotCount`(6)가 계속 같은 값으로 유지되는지 확인 - 앞으로 슬롯 개수를 바꿀 때는 이 두 값을 항상 같이 바꿔야 함(각각 독립된 컴포넌트라 자동으로 맞춰지지 않음)

## Player 체력바 수치 표시 (신규) - 필수 작업 있음
`PlayerHealthBarUI`가 이제 `fillAmount`뿐 아니라 "현재체력/최대체력" 텍스트도 갱신함.

- [ ] **(필수)** `PlayerHealthBar`(`Panel_PlayerHP`) 아래에 `TextMeshProUGUI` 오브젝트를 추가하고 `PlayerHealthBarUI._healthText`에 연결 - 다른 텍스트 필드(`Prefab_ItemSlot._countText` 등)와 동일하게 null 체크 없이 바로 쓰므로, 연결 안 하면 체력 변화 시(`TakeDamage`/`Heal`/책 아이템 사용 등) `NullReferenceException` 발생
- [ ] 텍스트는 정수로 반올림되어 `250/250` 형태로 표시됨(소수점 없음)

## 아이템 효과 전면 개편 (수정) - 필수 작업 있음
"다음 방 한정" 버프를 전부 영구/시간제한(쿨타임 포함) 방식으로 바꾸고, 몬스터별 드롭 아이템 효과를
전면 재배정함. `Claude/Analysis.md`의 `ItemData` 항목에 아이템별 효과 표가 정리돼 있음.

- [ ] **(필수) Player GameObject에 `PlayerItemBuffs` 컴포넌트 추가** - `PlayerAttack`이 이제 이 컴포넌트를 `[RequireComponent]`로 요구하고 매 공격마다 `GetComponent`로 읽어옴. 씬에 미리 붙어있지 않으면 공격 시 `NullReferenceException` 발생(Unity가 스크립트 재컴파일 시 자동으로 추가해줬을 수도 있으니 Player 인스펙터에서 먼저 확인)
- [ ] `Assets/ScriptableObjects/Items/Chalk.asset`/`SoccerBall.asset`/`Eraser.asset`/`Clock.asset`(전부 신규 생성됨) - `Item Icon` 필드가 비어있으니 아이콘 스프라이트 연결 필요
- [ ] `Book.asset`(이제 `MaxHealthBuffItemData`)/`Scissors.asset`(이제 `AttackSpeedBuffItemData`)은 컴포넌트 타입이 바뀌었으니 인스펙터에서 필드가 의도대로 보이는지 확인(`Display Name`/`Description`은 그대로 유지됨)
- [ ] 각 아이템의 수치(공격력/공속/최대체력 증가량, 사거리/이동속도 %, 지속시간, 쿨타임)는 전부 기본값 - 실제 밸런스에 맞게 조정
- [ ] `StatusEffectBarUI._buffIconEntries`에 `CritChance`(Type 2) 항목이 남아있다면 이제 어떤 아이템도 치명타 버프를 안 주므로 영원히 안 뜨는 죽은 항목임 - 정리하려면 배열에서 제거(선택 사항, 방치해도 문제는 없음)
- [ ] 소환수(EnemyBag이 소환하는 몬스터)도 위 4개 신규 아이템을 드롭하게 됨 - 의도한 대로인지 확인(원치 않으면 소환수 프리팹만 별도로 `_dropItemData`를 비우는 것은 구조상 불가능 - 같은 프리팹을 그대로 소환하므로. 필요하면 코드로 소환수 드롭을 막는 처리 요청)

## 원거리 몬스터 사거리 판정 반응속도 (수정)
`RangedEnemy`(Clock/ProteinScoop/Laptop/Chalk/Book/Bag 등 모든 원거리 몬스터)의 사거리 경계에서
Chase↔Retreat가 너무 예민하게(매 틱) 뒤바뀌던 문제를 완화하는 `Range Decision Interval`(신규,
기본 0.3초) 필드가 추가됨 - 기본값으로도 개선되지만, 특정 몬스터가 여전히 너무 예민하거나
반대로 너무 굼떠 보이면 해당 프리팹에서 개별 조정 가능(값을 키울수록 반응이 느려짐).

- [ ] 필요하면 원거리 몬스터 프리팹별로 `Range Decision Interval` 값 조정(기본 0.3초로 전부 동일하게 적용됨)

## Prefab_Enemy_Book - 근접에서 원거리로 변경 (수정)
Book의 베이스 클래스가 `MeleeEnemy`에서 `RangedEnemy`로 바뀌면서 인스펙터 필드 구성이 통째로 달라짐
(옛 `_attackAreaScale`/`_telegraphDuration`/`_telegraphPrefab`은 사라지고 `_projectilePrefab` 등으로 교체).

- [ ] `Projectile Prefab`(`_projectilePrefab`)에 투사체 프리팹 연결 필수 - **비워두면 공격해도 아무것도 발사되지 않음**(`Prefab_Enemy_Projectile` 재사용 가능, 다른 원거리 몬스터와 동일)
- [ ] `Attack Range`(현재 5)/`Detection Range`(6)/`Attack Interval`(1.5)는 임시값이니 밸런스에 맞게 조정
- [ ] `Roll Speed Multiplier`(기본 3)/`Roll Duration`(기본 0.3초) - 공격 직후 얼마나 빠르게, 얼마나 오래 뒤로 구를지 조정
- [ ] Book 전용 애니메이션(구르는 모션 등)이 필요하면 Animator Controller를 새로 만들어 연결 - 지금은 Animator 컴포넌트 자체가 없어서 `Attack` 트리거는 조용히 무시됨(다른 몬스터처럼 Animator를 추가하면 자동으로 재생됨)

## Prefab_Enemy_Eraser - 점프 슬램 공격으로 변경 (수정)
Eraser의 공격이 제자리 장판(기본 `MeleeEnemy` 동작)에서 "플레이어 위치로 장판을 그리고 그 위로 뛰어드는" 점프
슬램으로 바뀜(코드 반영 완료, `EnemyEraser.cs`). 공격 시작 시점의 플레이어 위치를 목표로 고정하고 `_telegraphDuration`
동안 그 자리로 이동하며, 도착과 동시에 장판 판정.

- [ ] `_attackRange`(현재 1.5, 접근을 멈추고 공격을 시작하는 거리)를 점프 거리로 재해석해 조정 필요 - 지금 값 그대로면 아주 가까운 거리에서만 살짝 도약하는 것처럼 보임. 더 멀리서부터 뛰어들게 하려면 값을 키울 것
- [ ] `_telegraphDuration`(현재 0.5초, 장판 노출 + 도약 이동에 걸리는 시간)을 도약 거리에 맞게 조정 - 너무 짧으면 순간이동처럼 보이고 너무 길면 플레이어가 쉽게 피함
- [ ] `_attackAreaScale`/`_telegraphPrefab`은 기존 그대로 재사용 가능(장판 자체 크기/모양 설정은 변경 없음)

## Prefab_Enemy_Bag - 최종 보스(가방) (신규)
`Prefab_Enemy_Bag`에 있던 임시 `EnemyEraser` 컴포넌트를 `EnemyBag`(`RangedEnemy` 상속)으로 코드에서 교체해뒀음.
`EnemyEraser` 시절 필드(`_telegraphPrefab` 등)는 사라지고 `RangedEnemy`/`EnemyBag` 필드로 바뀌었으니 아래 항목 확인 필요.

- [ ] `EnemyBag._summonPrefabs`(배열)에 소환할 다른 보스 몬스터 프리팹들을 등록 - `Prefab_Enemy_SoccerBall`/`Prefab_Enemy_Clock`/`Prefab_Enemy_Eraser` 등(현재 비어있음 - 채우지 않으면 공격해도 아무 일도 안 일어남)
- [ ] `_maxHealth`(50)/`_attackPower`(2)/`_detectionRange`(8)/`_attackRange`(6)/`_attackInterval`(3) 등은 임시 기본값이니 최종 보스 난이도에 맞게 조정(특히 `_attackRange`를 크게 잡을수록 "원거리로 도망다니는" 느낌이 강해짐 - `RangedEnemy`는 사거리 안이고 쿨타임이 끝났을 때만 공격하고, 쿨타임 중엔 사거리 바깥쪽으로 후퇴함)
- [ ] `_summonSpawnRadius`(자신 주변 소환 반경)/`_maxActiveSummons`(동시 소환수 제한)/`_summonDamagePercentPerTick`(초당 최대 체력 대비 감소 비율, 기본 0.03=3%)·`_summonTickInterval`(감소 틱 간격, 기본 1초) 밸런스 조정 - 3%/초 기준 소환수 생존 시간은 최대 약 33초
- [ ] 소환수는 이제 항상 체력바가 뜸(신규, `EnemyManager.CreateHealthBar` 재사용) - 소환 원본이 보스 프리팹이라도 일반 몬스터용 체력바로 표시되므로 별도 설정 불필요, 확인만 해볼 것
- [ ] `_projectilePrefab`(RangedEnemy 공용 필드)은 `EnemyBag`이 `LaunchAttack`을 완전히 대체해서 사용하지 않음 - 비워둬도 무방(연결해도 무시됨, `EnemyClock`과 동일한 패턴)
- [ ] 소환되는 보스 프리팹들의 `_dropItemData` 등은 원래 층 보스와 동일하게 유지할지 확인(소환수도 처치 시 동일한 아이템을 드롭함)

## DungeonGenerator - 층별 보스방 프리팹 (신규)
`DungeonGenerator`의 보스방 지정 방식이 공용 필드 하나(`_bossRoomPrefab`)에서 층별 필드 4개로 바뀜. 필드명이 바뀌어 기존에 인스펙터에 연결돼 있던 참조는 자동 이관되지 않으므로 반드시 재연결 필요.

- [ ] `DungeonGenerator` 컴포넌트에서 `Floor 1 Boss Room Prefab`(`_floor1BossRoomPrefab`)에 기존 보스방 프리팹(이전 `_bossRoomPrefab`에 연결돼 있던 것) 연결
- [ ] `Floor 2 Boss Room Prefab`(`_floor2BossRoomPrefab`)에 2층용 보스방 프리팹 연결(당장은 1층과 동일한 프리팹을 써도 됨)
- [ ] `Floor 3 Boss Room Prefab`(`_floor3BossRoomPrefab`)에 3층용 보스방 프리팹 연결
- [ ] `Floor 4 Boss Room Prefab`(`_floor4BossRoomPrefab`)에 4층(마지막 층) 전용의 아주 큰 보스방 프리팹 연결 - 이 층은 `RoomGraphGenerator`를 거치지 않고 시작 방 + 이 보스방 하나만 고정 스폰되므로, 프리팹 크기/문 소켓 위치가 다른 보스방과 달라도 무방함(문 소켓은 South 한쪽만 있으면 됨 - 위 "Room 프리팹 (DungeonGenerator)" 항목의 소켓 좌표 규격 참고)
- [ ] **4층은 회전 보정을 적용하지 않음**(신규) - 다른 방들은 문을 North 기준으로 그려두면 코드가 실제 연결 방향에 맞춰 자동으로 회전시키지만, 4층(시작 방+보스방 고정 레이아웃)은 항상 회전 0으로만 배치됨. 그래서 `_startRoomPrefabs`의 DeadEnd 프리팹(문이 North=위쪽)은 그대로 재사용 가능하지만, `_floor4BossRoomPrefab`은 **문이 처음부터 South(아래쪽)를 보도록 직접 그려야 함**(North로 그려두면 자동 회전이 없어 문이 위쪽으로 뒤집힌 채 나옴)
- [ ] `Total Floors`(`_totalFloors`)가 4로 설정돼 있는지 확인(기본값 변경됨 - 기존 5층 구성이었던 씬이라면 값이 5로 남아있을 수 있으므로 직접 확인)

