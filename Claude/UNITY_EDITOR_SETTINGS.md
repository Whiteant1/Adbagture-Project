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
| StatusEffectBar | Screen Space | 300 × 100 | `UI_Inventory`(Panel_Inventory) 자식으로 배치, Anchor `(0.5, 1)`/Pivot `(0.5, 0)`(패널 상단 중앙 기준), Anchored Position `(0, 20)` — 패널 자체의 RectTransform에 붙어있어 `CompartmentUI`가 슬라이드시킬 때 같이 움직임(닫힘 상태에선 peek된 패널 바로 위, 열림 상태에선 열린 패널 바로 위로 따라 올라감). `StatusEffectBarUI` 부착, Horizontal Layout Group으로 아이콘 자동 정렬 |
| Prefab_StatusEffectIcon | Screen Space | 80 × 80 | `StatusEffectIconUI` 부착. 아이콘 Image(80×80) + 남은시간 텍스트 |
| Prefab_StatusEffectIcon/RemainingTimeText | Screen Space | 40 × 24 | 아이콘 우하단 정렬, 남은 지속시간(초)을 정수로 표시 |
| Panel_Settings | Screen Space | 900 × 700 | `MainScene`의 `Canvas` 자식, 화면 중앙(Anchor/Pivot `(0.5, 0.5)`, Anchored Position `(0, 0)`). `SettingsPanelUI` 부착, 기본 비활성(`Button_Option` 클릭 시 열림) |
| Panel_Settings/Text_Title | Screen Space | 700 × 100 | 패널 상단 중앙, `(0, 270)`, "Settings" |
| Panel_Settings/BgmRow (Label+Slider) | Screen Space | 라벨 200×60 + Slider 500×40 | 좌우 배치, 세로 위치 `(0, 100)`. 라벨 "BGM Volume" |
| Panel_Settings/SfxRow (Label+Slider) | Screen Space | 라벨 200×60 + Slider 500×40 | 좌우 배치, 세로 위치 `(0, 0)`. 라벨 "SFX Volume" |
| Panel_Settings/ResolutionRow (Label+Dropdown) | Screen Space | 라벨 200×60 + Dropdown 400×60 | 좌우 배치, 세로 위치 `(0, -100)`. 라벨 "Resolution", `TMP_Dropdown` |
| Panel_Settings/Button_Close | Screen Space | 200 × 70 | 패널 하단 중앙, `(0, -280)`. "Close" |

## StatusEffectBar 인벤토리 연동 수정
- [ ] `StatusEffectBar`를 `Canvas_ScreenSpace` 직계 자식에서 `UI_Inventory`(Panel_Inventory) 자식으로 재배치(하이어라키에서 드래그) — `CompartmentUI._panelRectTransform`이 움직이는 대상 자체의 자식이 돼야 슬라이드에 같이 딸려 올라감
- [ ] `StatusEffectBar`의 RectTransform Anchor를 `(0.5, 1)`/Pivot `(0.5, 0)`으로 변경(패널 상단 중앙 기준), Anchored Position `(0, 20)`으로 설정 — 패널이 닫혀있든 열려있든 항상 패널의 "위" 바로 위에 위치
- [ ] `UI_Inventory`(또는 그 상위)에 `RectMask2D`/`Mask`가 붙어있는지 확인 — 있다면 패널 rect 바깥(위쪽)에 위치한 `StatusEffectBar`가 가려질 수 있으므로 마스크 대상에서 제외하거나 마스크 없는 별도 부모로 조정

## MainScene → GameScene 전환 (SceneTransitionManager)
- `Assets/Scripts/Manager/SceneTransitionManager.cs`(`Singleton<SceneTransitionManager>`)가 `LoadGameScene()`으로 `SceneManager.LoadScene(_gameSceneName)`(기본값 "GameScene") 호출. `MainScene.unity`에 `SceneTransitionManager` 오브젝트를 배치하고 `Button_Start.OnClick`을 여기 연결하는 작업까지 코드가 아니라 `.unity`/`EditorBuildSettings.asset` 파일을 직접 수정해 반영함(커브 팝업 미렌더링 문제로 `.unity`를 직접 고쳤던 `Effect_Pickup` 사례와 동일한 방식) — 에디터에서 열었을 때 아래 항목이 실제로 정상 반영됐는지 확인 필요.
- [ ] `MainScene` 하이어라키 루트에 `SceneTransitionManager` 오브젝트가 보이고 `SceneTransitionManager` 컴포넌트(Inspector에 `Game Scene Name` = "GameScene")가 정상 부착되어 있는지 확인
- [ ] `Button_Start`의 Inspector → `Button` 컴포넌트 → `On Click ()`에 `SceneTransitionManager.LoadGameScene`이 연결되어 있는지 확인(비어 보이면 하이어라키에서 `SceneTransitionManager` 오브젝트를 드래그해 다시 연결)
- [ ] `File > Build Settings`에 `MainScene`(index 0)/`GameScene`(index 1)이 등록되어 있는지 확인 — 기존에 등록돼 있던 `SampleScene.unity`는 실제 파일이 존재하지 않는 오래된 참조라 제거하고 이 두 씬으로 교체함
- [ ] Play 모드로 `MainScene`에서 `Start` 버튼을 눌러 `GameScene`으로 정상 전환되는지 확인

## AudioManager (BGM/SFX 볼륨)
- `Assets/Scripts/Manager/AudioManager.cs`(`Singleton<AudioManager>`)가 `BgmVolume`/`SfxVolume`(0~1, `PlayerPrefs`에 저장)을 관리. `MainScene`에 `AudioManager` 오브젝트(자식 `BgmSource`/`SfxSource`, 각각 `AudioSource` 컴포넌트 하나씩)를 배치하고 `AudioManager` 컴포넌트의 `_bgmSource`/`_sfxSource` 필드에 연결하는 작업까지 `.unity` 파일을 직접 수정해 반영함 — 에디터에서 정상 반영됐는지 확인 필요.
- [ ] `MainScene` 하이어라키 루트에 `AudioManager` 오브젝트와 그 자식 `BgmSource`/`SfxSource`가 보이는지 확인
- [ ] `AudioManager` 컴포넌트 Inspector에서 `Bgm Source` = `BgmSource`, `Sfx Source` = `SfxSource`로 연결되어 있는지 확인
- [ ] `BgmSource`의 `AudioSource` 컴포넌트: `Play On Awake` 꺼짐, `Loop` 켜짐 확인 (`SfxSource`는 둘 다 꺼짐 상태가 기본)
- [ ] 실제 BGM/SFX 오디오 클립(`.wav`/`.mp3` 등)이 아직 없음 — 확보되면 `AudioManager.PlayBgm(AudioClip)`/`PlaySfx(AudioClip)`을 호출하는 곳(메인 메뉴 BGM 시작, 버튼 클릭음 등)을 연결해야 실제로 소리가 남

## Panel_Settings (설정 창: BGM/SFX 볼륨 + 해상도)
- `Assets/Scripts/UI/SettingsPanelUI.cs`가 슬라이더 2개(BGM/SFX)와 해상도 `TMP_Dropdown` 하나를 제어. 위 UI 규격 치트시트의 `Panel_Settings` 관련 행 참고. UI 하이어라키(Slider/Dropdown 내부 구조)는 Unity 기본 UI 생성 메뉴(`GameObject > UI > Slider`, `GameObject > UI > Dropdown - TextMeshPro`)로 만드는 게 안전해 이 파일은 직접 만들지 않음 — 아래 순서대로 수동 제작 필요.
- [ ] `MainScene`의 `Canvas` 하위에 `Panel_Settings`(900×700, 배경 반투명 `Image`) 생성, 기본 비활성(`Is Active` 꺼짐)
- [ ] `Panel_Settings`에 `SettingsPanelUI` 컴포넌트 부착
- [ ] `Text_Title`(TMP, "Settings") 추가
- [ ] `GameObject > UI > Slider`로 BGM용 Slider 생성(`Panel_Settings` 하위, 이름 `Slider_Bgm`), `Min Value` 0 / `Max Value` 1 / `Whole Numbers` 꺼짐. 옆에 라벨 텍스트("BGM Volume") 배치
- [ ] 같은 방식으로 SFX용 `Slider_Sfx` 생성, 옆에 라벨 텍스트("SFX Volume")
- [ ] `GameObject > UI > Dropdown - TextMeshPro`로 `Dropdown_Resolution` 생성(`Panel_Settings` 하위), 옆에 라벨 텍스트("Resolution") — 목록 항목은 `SettingsPanelUI.Awake()`가 런타임에 `Screen.resolutions` 기준으로 자동 채우므로 에디터에서 미리 Options를 넣을 필요 없음
- [ ] `Button_Close`(200×70, "Close") 추가
- [ ] `Panel_Settings`(`SettingsPanelUI`) Inspector에서 `_bgmSlider`=`Slider_Bgm`, `_sfxSlider`=`Slider_Sfx`, `_resolutionDropdown`=`Dropdown_Resolution` 연결
- [ ] `Slider_Bgm`의 `On Value Changed (Single)`에 `Panel_Settings`(`SettingsPanelUI`) → `OnBgmSliderChanged` 연결
- [ ] `Slider_Sfx`의 `On Value Changed (Single)`에 `Panel_Settings`(`SettingsPanelUI`) → `OnSfxSliderChanged` 연결
- [ ] `Dropdown_Resolution`의 `On Value Changed (Int32)`에 `Panel_Settings`(`SettingsPanelUI`) → `OnResolutionChanged` 연결
- [ ] `Button_Close`의 `On Click ()`에 `Panel_Settings` → `GameObject.SetActive` (Bool 인자 `false`) 연결
- [ ] `MainScene`의 기존 `Button_Option`(현재 OnClick 비어있음)의 `On Click ()`에 `Panel_Settings` → `GameObject.SetActive` (Bool 인자 `true`) 연결
- [ ] Play 모드에서 `Button_Option` → 패널 열림 → BGM/SFX 슬라이더 조작 시 값 유지(재실행 후에도 `PlayerPrefs`로 복원되는지), 해상도 드롭다운 선택 시 실제 창 크기가 바뀌는지 확인