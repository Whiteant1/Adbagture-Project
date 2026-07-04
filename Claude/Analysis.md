# Architecture Analysis

## Genre
Unity 2D 탑뷰(Top-down) 로그라이크. 맵은 Tilemap으로 구성. (기존 카페 시뮬레이션 콘셉트에서 장르 전환됨)

## Systems
- **Player** (`Assets/Scripts/Player/PlayerController.cs`)
  - New Input System의 `Player/Move` 액션(Vector2, WASD 포함)을 읽어 `Rigidbody2D.MovePosition`으로 이동.
  - 벽/장애물 충돌은 Player의 Collider2D와 타일맵의 `TilemapCollider2D` 간 물리 충돌로 처리. 에디터 설정은 `Claude/UNITY_EDITOR_SETTINGS.md` 참고.
  - `Rigidbody2D.interpolation = Interpolate` 설정으로 FixedUpdate/렌더링 주기 불일치로 인한 이동 시 떨림(jitter) 현상 방지.
- **Camera** (`Assets/Scripts/Camera/CameraFollow.cs`)
  - `Vector3.SmoothDamp`으로 `_target`(Player) 위치를 부드럽게 추적. `_smoothTime`으로 추적 속도 조절, 카메라 Z값은 고정.
- **Enemy** (`Assets/Scripts/Enemy/Enemy.cs`, `EnemyDummy.cs`)
  - `Enemy`: 모든 적 타입의 추상 베이스 클래스. 체력(`_maxHealth`), 이동속도(`_moveSpeed`), 공격력(`_attackPower`), 드롭 아이템(`_dropItemPrefab`)을 공통으로 가짐. `TakeDamage(float)`로 피해를 받고 0 이하가 되면 `Die()`에서 드롭 아이템 생성 후 `Destroy`.
  - `EnemyDummy`: `Enemy`를 상속만 하는 더미 구현체 (이동/AI 없음). 전투 시스템 테스트용이며, 실제 이동/추적 AI를 가진 적 타입은 `Enemy`를 상속해 추가 예정.

## Change History
| Commit | Description |
|---|---|
| 972b9d0 | PlayerController 추가 (WASD 이동 + Rigidbody2D/Tilemap 충돌) |
| a343679 | CameraFollow 추가 (SmoothDamp 기반 부드러운 추적) |
| d08a47c | Rigidbody2D 보간 적용으로 이동 시 떨림 현상 수정 |
| 0e240b1 | EnemyDummy 추가 (체력/피격/사망 처리) |
| 4865547 | Enemy 베이스 클래스로 리팩터링 (체력/이동속도/공격력/드롭아이템 공통화) |
