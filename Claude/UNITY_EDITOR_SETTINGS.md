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

## 카메라 — 플레이어 추적 (CameraFollow)
- [ ] `Main Camera`에 `CameraFollow` 컴포넌트 추가
  - [ ] `_target` 필드에 `Player` 오브젝트의 Transform 드래그하여 연결
  - [ ] `_offset` 값 설정 (기본 0,0 — 필요 시 화면 구도에 맞게 조정)
  - [ ] `_smoothTime` 값 설정 (기본 0.2 — 값이 작을수록 더 빠르게, 클수록 더 느리고 부드럽게 따라감)
