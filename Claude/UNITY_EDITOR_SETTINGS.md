# Unity Editor Manual Setup Checklist

## Player — 이동 및 충돌 (PlayerController)
- [ ] `Assets/Scenes/GameScene.unity`에 Player 스프라이트용 GameObject 생성 (이름: `Player`)
- [ ] `Rigidbody2D` 추가
  - [ ] Body Type: `Dynamic`
  - [ ] Gravity Scale: `0`
  - [ ] Constraints → Freeze Rotation: `Z` 체크
- [ ] Collider2D 추가 (스프라이트 크기에 맞게, 예: `CapsuleCollider2D` 또는 `CircleCollider2D`)
- [ ] `PlayerController` 컴포넌트 추가
  - [ ] `_moveAction` 필드에 `Assets/InputSystem_Actions.inputactions` 에셋의 `Player/Move` 액션을 드래그하여 연결
  - [ ] `_moveSpeed` 값 설정 (기본 4)

## 벽 오브젝트 생성 (Tilemap 기반)
- [ ] Hierarchy에서 우클릭 → `2D Object → Tilemap → Rectangular`
  - [ ] 씬에 `Grid`가 이미 있다면, `Grid` 우클릭 → `2D Object → Tilemap → Rectangular`로 같은 Grid 아래에 새 레이어 추가
- [ ] 새로 생긴 Tilemap 자식 오브젝트 이름을 `Walls`로 변경 (바닥 레이어와 분리해서 충돌을 벽에만 적용)
- [ ] `Walls`의 `Tilemap Renderer` → `Order in Layer`를 바닥 레이어보다 높게 설정 (예: Ground=0, Walls=1)
- [ ] `Window → 2D → Tile Palette` 열기
  - [ ] 팔레트가 없다면 `Create New Palette`로 새 팔레트 생성 (Grid: Rectangle), `Assets/Tiles` 등에 저장
  - [ ] 벽으로 쓸 스프라이트를 Tile Palette 창에 드래그 → Tile 에셋 자동 생성
- [ ] Hierarchy에서 `Walls` Tilemap을 선택한 상태로 Tile Palette의 브러시로 Scene 뷰에 벽 타일 페인팅
- [ ] `Walls` GameObject에 `TilemapCollider2D` 추가
- [ ] (선택) 여러 벽 타일이 있다면 `CompositeCollider2D`를 같은 GameObject에 추가하고, `TilemapCollider2D`의 `Used By Composite` 체크
  - [ ] `CompositeCollider2D` 사용 시 같은 GameObject에 `Rigidbody2D` 추가, Body Type: `Static`
