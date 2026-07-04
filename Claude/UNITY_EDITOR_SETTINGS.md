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

## 타일맵 벽/장애물 충돌
- [ ] 벽 타일맵 레이어(GameObject)에 `TilemapCollider2D` 추가
- [ ] (선택) 여러 벽 타일이 있다면 `CompositeCollider2D`를 같은 GameObject에 추가하고, `TilemapCollider2D`의 `Used By Composite` 체크
  - [ ] `CompositeCollider2D` 사용 시 같은 GameObject에 `Rigidbody2D` 추가, Body Type: `Static`
