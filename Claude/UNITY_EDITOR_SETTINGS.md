# Unity Editor Manual Setup Checklist

- [ ] 테스트: 씬 실행(Play) 후 `EnemyManager` 컴포넌트의 `_testSpawnPosition` 값을 원하는 위치로 설정
- [ ] 컴포넌트 헤더(⋮ 또는 우클릭) → `Spawn Enemy` 클릭해 적과 체력바가 함께 생성되고 따라다니는지 확인

## Player Attack (검기 투사체) 설정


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
