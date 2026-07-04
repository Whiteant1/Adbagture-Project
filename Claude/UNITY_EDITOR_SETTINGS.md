# Unity Editor Manual Setup Checklist

- [ ] 테스트: 씬 실행(Play) 후 `EnemyManager` 컴포넌트의 `_testSpawnPosition` 값을 원하는 위치로 설정
- [ ] 컴포넌트 헤더(⋮ 또는 우클릭) → `Spawn Enemy` 클릭해 적과 체력바가 함께 생성되고 따라다니는지 확인

## Player Attack (검기 투사체) 설정

### SwordProjectile 프리팹 생성 (`Assets/Prefabs/`)
- [ ] 빈 GameObject 생성 후 이름을 `SwordProjectile`로 지정
- [ ] `Sprite Renderer` 추가: 검기 스프라이트 연결 (기본 방향이 **+X(오른쪽)** 을 향하도록 스프라이트 제작/회전 — 스크립트가 `transform.right`로 방향을 회전시킴)
- [ ] `Collider2D`(예: `BoxCollider2D` 또는 `CapsuleCollider2D`) 추가 후 `Is Trigger` 체크
- [ ] `Rigidbody2D` 추가 (Body Type은 스크립트의 `Awake()`에서 자동으로 Kinematic 설정됨, Inspector 값은 무관)
- [ ] `SwordProjectile.cs` 컴포넌트 추가
  - `_moveSpeed`: 12 (기본값, 필요시 조정)
  - `_lifetime`: 2 (초 단위, 화면 밖으로 나가면 자동 파괴)
  - `_damage`: 5 (기본값, `PlayerAttack`에서 전달하는 값으로 덮어써짐)
- [ ] 완성된 GameObject를 `Assets/Prefabs/SwordProjectile.prefab`으로 드래그하여 프리팹화 후 씬에서는 삭제

### Player GameObject에 PlayerAttack 컴포넌트 연결
- [ ] Player GameObject에 `PlayerAttack.cs` 컴포넌트 추가
- [ ] `_attackAction`: `InputSystem_Actions` 에셋의 `Player/Attack` 액션 참조 연결 (좌클릭/터치/게임패드 버튼에 이미 바인딩되어 있음)
- [ ] `_swordProjectilePrefab`: 위에서 만든 `SwordProjectile` 프리팹 연결
- [ ] `_firePoint` (선택): Player 하위에 빈 자식 오브젝트(`FirePoint`)를 만들어 발사 위치로 지정 (비워두면 Player 위치에서 발사)
- [ ] `_damage`: 플레이어 기본 공격력 값 지정 (기본 5)
- [ ] `_camera` (선택): 비워두면 `Camera.main` 자동 할당 (Main Camera 태그가 `MainCamera`인지 확인)

### 테스트
- [ ] Play 모드 진입 → 마우스 좌클릭 시 클릭 방향으로 검기가 발사되는지 확인
- [ ] 검기가 `Enemy`(또는 `EnemyDummy`) 콜라이더에 닿으면 `TakeDamage`가 호출되어 체력바가 감소하고, 검기 오브젝트가 파괴되는지 확인
- [ ] 터치스크린/게임패드 입력으로도 `Attack` 액션이 정상 동작하는지 확인 (Android 빌드 대상 고려)
