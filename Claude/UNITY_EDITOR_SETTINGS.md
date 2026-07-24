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
| Prefab_Door | World Space | 4 × 1 (world unit) | 남북(North/South) 연결 기준 로컬 스케일, 동서 연결이면 90도 회전되어 축이 뒤바뀜. 간격 4칸 통로를 정확히 막도록 길이 맞춤 |
| LoadingScreen | Screen Space | 1920 × 1080 (풀스크린) | `Canvas_ScreenSpace` 하위, 검정 단색 `Image`. 씬 시작 시 기본 활성 상태 |
| Prefab_Enemy_WaterBottle | World Space | `Prefab_Enemy_Dummy`와 동일 스케일(1×1 unit) | `EnemyDummy`와 달리 물리 이동을 위해 `Rigidbody2D` 필요(Body Type: Dynamic, Gravity Scale: 0). `MeleeEnemy` 상속 |
| Prefab_Enemy_ProteinScoop | World Space | `Prefab_Enemy_Dummy`와 동일 스케일(1×1 unit) | 첫 원거리 몬스터 자리표시자. `RangedEnemy` 상속, `Rigidbody2D` 필요(Body Type: Dynamic, Gravity Scale: 0) |
| Prefab_Enemy_Projectile | World Space | 0.5×0.5 unit (자리표시자, 아트 확정 시 조정) | `RangedEnemy`가 발사하는 투사체. `Collider2D`는 Is Trigger 체크, `Rigidbody2D`는 `EnemyProjectile.Awake()`가 런타임에 Kinematic으로 강제 전환 |
| Prefab_Enemy_Dumbbell/Book/Scissors | World Space | `Prefab_Enemy_Dummy`와 동일 스케일(1×1 unit) | 각각 `MeleeEnemy` 상속, `Rigidbody2D` 필요(Body Type: Dynamic, Gravity Scale: 0). 자리표시자 스프라이트에 색만 다르게 적용(회색/갈색/은색) |
| Prefab_Enemy_Laptop | World Space | `Prefab_Enemy_Dummy`와 동일 스케일(1×1 unit) | `RangedEnemy` 상속, 기존 `Prefab_Enemy_Projectile` 재사용. `Rigidbody2D` 필요(Body Type: Dynamic, Gravity Scale: 0) |
| Prefab_AttackTelegraph | World Space | 기본 1×1 unit 스프라이트, 런타임에 `MeleeEnemy._attackAreaScale`로 스케일 조정됨(기본값 (1,1) = 프리팹 원본 크기 그대로) | `MeleeEnemy`가 공격 전 정지 상태에서 자식으로 Instantiate. 빨간 반투명 원(placeholder), `AttackAreaTelegraph`(`SpriteRenderer`+`PolygonCollider2D` 필수) 부착, SortingOrder 1(적 스프라이트 SortingOrder 4보다 아래) — 아래 "몬스터 공격 범위 모양(AttackAreaTelegraph)" 항목 참고 |
| StatusEffectBar | Screen Space | 300 × 100 | `UI_Inventory`(Panel_Inventory) 자식으로 배치, Anchor `(0.5, 1)`/Pivot `(0.5, 0)`(패널 상단 중앙 기준), Anchored Position `(0, 20)` — 패널 자체의 RectTransform에 붙어있어 `CompartmentUI`가 슬라이드시킬 때 같이 움직임(닫힘 상태에선 peek된 패널 바로 위, 열림 상태에선 열린 패널 바로 위로 따라 올라감). `StatusEffectBarUI` 부착, Horizontal Layout Group으로 아이콘 자동 정렬 |
| Prefab_StatusEffectIcon | Screen Space | 80 × 80 | `StatusEffectIconUI` 부착. 아이콘 Image(80×80) + 남은시간 텍스트 |
| Prefab_StatusEffectIcon/RemainingTimeText | Screen Space | 40 × 24 | 아이콘 우하단 정렬, 남은 지속시간(초)을 정수로 표시 |
| Panel_Settings | Screen Space | 900 × 700 | `MainScene`의 `Canvas` 자식, 화면 중앙(Anchor/Pivot `(0.5, 0.5)`, Anchored Position `(0, 0)`). `SettingsPanelUI` 부착, 기본 비활성(`Button_Option` 클릭 시 열림) |
| Panel_Settings/Text_Title | Screen Space | 700 × 100 | 패널 상단 중앙, `(0, 270)`, "Settings" |
| Panel_Settings/BgmRow (Label+Slider) | Screen Space | 라벨 200×60 + Slider 500×40 | 좌우 배치, 세로 위치 `(0, 100)`. 라벨 "BGM Volume" |
| Panel_Settings/SfxRow (Label+Slider) | Screen Space | 라벨 200×60 + Slider 500×40 | 좌우 배치, 세로 위치 `(0, 0)`. 라벨 "SFX Volume" |
| Panel_Settings/ResolutionRow (Label+Dropdown) | Screen Space | 라벨 200×60 + Dropdown 400×60 | 좌우 배치, 세로 위치 `(0, -100)`. 라벨 "Resolution", `TMP_Dropdown` |
| Panel_Settings/Button_Close | Screen Space | 200 × 70 | 패널 하단 중앙, `(0, -280)`. "Close" |

## 몬스터 공격 범위 모양 (AttackAreaTelegraph)
- `MeleeEnemy`의 공격 판정이 원형 반지름(`_attackAreaRadius`, 삭제됨) 방식에서 `AttackAreaTelegraph`(`Assets/Scripts/Enemy/AttackAreaTelegraph.cs`, `PolygonCollider2D.OverlapPoint`로 판정) 방식으로 바뀜 — 장판 스프라이트 모양이 곧 실제 데미지 판정 범위가 되므로, 몬스터마다 원형/사각형/부채꼴 등 서로 다른 모양의 스프라이트만 갈아끼우면 판정 로직 수정 없이 그대로 반영됨. `_telegraphPrefab` 필드 타입이 `SpriteRenderer`에서 `AttackAreaTelegraph`로 바뀌어서 기존 6개 근접 몬스터 프리팹(`Prefab_Enemy_WaterBottle_Red/Yellow/Blue`, `Prefab_Enemy_Scissors`, `Prefab_Enemy_Dumbbell`, `Prefab_Enemy_Book`)의 `_telegraphPrefab` 연결이 타입 불일치로 전부 끊어짐 — 아래 순서대로 재연결 필요.
- [ ] `Prefab_AttackTelegraph`(현재 빨간 반투명 원, Collider 없는 placeholder)를 열어 `PolygonCollider2D` 컴포넌트 추가(Is Trigger는 `AttackAreaTelegraph.Awake()`가 코드로 강제하므로 체크 안 해도 됨) 후 `AttackAreaTelegraph` 컴포넌트 추가
- [ ] `Prefab_AttackTelegraph`의 스프라이트 Import Settings → `Physics Shape` 탭에서 원 모양대로 외곽선을 잡고(자동 생성 버튼 사용 가능), `PolygonCollider2D`의 `Edit Collider`로 확인/보정 — 이 모양이 곧 공격 판정 범위가 됨
- [ ] 6개 근접 몬스터 프리팹 각각에서 `MeleeEnemy`(또는 하위 클래스) Inspector → `_telegraphPrefab`에 `Prefab_AttackTelegraph`를 다시 연결(타입이 바뀌어 기존 연결이 비어있음)
- [ ] 같은 6개 프리팹에서 `_attackAreaScale`을 `(9, 9)`로 설정 — 기존 `_attackAreaRadius`가 전부 4.5였고(반지름 4.5 = 지름 9), `Prefab_AttackTelegraph`가 1×1 unit 원본이라 이전과 동일한 판정 크기를 유지하려면 이 값이 필요함(이후 몬스터별로 다른 크기/모양을 쓰고 싶으면 프리팹을 늘리거나 이 배율을 조정)
- [ ] Play 모드에서 근접 몬스터가 공격 예고 후 판정 범위 안에 있을 때만 명중(Debug.Log로 "Player를 공격함"/"빗나감" 확인)하는지 테스트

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
- `Assets/Scripts/UI/SettingsPanelUI.cs`가 슬라이더 2개(BGM/SFX)와 해상도 이전/다음 버튼(`TMP_Dropdown` 대신 채택 — Dropdown의 Template/Viewport/Content/Item 중첩 구조는 손으로 직접 만들기엔 오류 위험이 커서 이전/다음 버튼 + 값 표시 텍스트로 단순화)을 제어. `Panel_Settings`와 그 안의 `Text_Title`/`Label_Bgm`/`Slider_Bgm`(Background+Fill Area+Fill+Handle Slide Area+Handle 풀 구조)/`Label_Sfx`/`Slider_Sfx`/`Label_Resolution`/`Button_ResolutionPrev`/`Text_ResolutionValue`/`Button_ResolutionNext`/`Button_Close`까지 전부 `MainScene.unity` 파일을 직접 수정해 반영 완료(코드로 `SettingsPanelUI` 필드 연결, `Button_Option.OnClick`도 `Open()`으로 연결됨). 위 UI 규격 치트시트의 `Panel_Settings` 관련 행 참고.
- [ ] 에디터에서 `MainScene`을 열어 `Canvas` 하위에 `Panel_Settings`(비활성 상태로 보임, 하이어라키에서 선택하면 Scene 뷰에 표시됨)와 그 안의 위 오브젝트들이 정상적으로 보이는지 확인
- [ ] `Panel_Settings`(`SettingsPanelUI`) Inspector에서 `_bgmSlider`/`_sfxSlider`/`_resolutionValueText` 필드가 비어있지 않은지 확인
- [ ] Play 모드에서 `Button_Option` 클릭 → 패널이 화면 중앙에 열리는지 확인
- [ ] BGM/SFX 슬라이더를 움직여 값이 바뀌는지, Play 모드를 껐다 켜도(`PlayerPrefs`로 저장되므로) 마지막 값이 유지되는지 확인
- [ ] `<`/`>` 버튼으로 해상도 값 텍스트가 순환하는지, 실제 창 크기가 바뀌는지 확인
- [ ] `Button_Close`로 패널이 닫히는지 확인
- 슬라이더/버튼은 스프라이트 없이 단색 사각형(placeholder, `Prefab_AttackTelegraph`와 같은 관례)으로 제작됨 — 실제 아트가 정해지면 `Background`/`Fill`/`Handle`/버튼 `Image`의 `Sprite`만 에디터에서 교체하면 됨(기능 코드 변경 불필요)