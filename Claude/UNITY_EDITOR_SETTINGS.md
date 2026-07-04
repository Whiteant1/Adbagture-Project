# Unity Editor Manual Setup Checklist

## 적 더미 (EnemyDummy)
- [ ] `Assets/Scenes/GameScene.unity`에 적 스프라이트용 GameObject 생성 (이름: `EnemyDummy`)
- [ ] Collider2D 추가 (스프라이트 크기에 맞게, 예: `CapsuleCollider2D` 또는 `CircleCollider2D`)
- [ ] `EnemyDummy` 컴포넌트 추가 (베이스 `Enemy` 클래스의 필드가 Inspector에 노출됨)
  - [ ] `_maxHealth` 값 설정 (기본 10)
  - [ ] `_moveSpeed` 값 설정 (기본 2 — 현재 EnemyDummy는 미사용, 추후 이동 AI 추가 시 사용)
  - [ ] `_attackPower` 값 설정 (기본 1 — 현재 EnemyDummy는 미사용, 추후 공격 로직 추가 시 사용)
  - [ ] `_dropItemPrefab` 필드에 사망 시 드롭할 아이템 프리팹 연결 (선택 사항, 비워두면 드롭 없음)
- [ ] Hierarchy의 `EnemyDummy`를 `Assets/Prefabs`(없으면 새로 생성)로 드래그하여 프리팹으로 저장 (EnemyManager가 스폰할 때 필요)

## HUD — 체력바 (HealthBarUI)
- [ ] Hierarchy 우클릭 → `UI → Canvas`로 체력바 전용 Canvas 생성 (이름: `WorldSpaceCanvas`)
  - [ ] Canvas 컴포넌트 → `Render Mode`: `World Space`
  - [ ] Rect Transform → `Scale`을 작게 조정 (예: `0.01, 0.01, 0.01`)해서 픽셀 단위 UI가 월드 단위에 맞게 보이도록 함
  - [ ] 기본 생성 시 함께 붙는 `Graphic Raycaster`는 상호작용이 필요 없으므로 제거해도 무방
- [ ] 체력바 프리팹 생성 (이름: `HealthBar`)
  - [ ] `WorldSpaceCanvas` 하위에 배경용 `Image` 오브젝트 생성 (예: 크기 60×8)
  - [ ] 그 자식으로 채우기용 `Image` 오브젝트 생성 → `Image Type`: `Filled`, `Fill Method`: `Horizontal`
  - [ ] 배경 `Image` 오브젝트에 `HealthBarUI` 컴포넌트 추가, `_fillImage` 필드에 채우기용 Image 연결
  - [ ] 완성된 오브젝트를 `Assets/Prefabs`로 드래그하여 프리팹으로 저장 후, Hierarchy에서는 삭제 (프리팹만 필요)
- [ ] `EnemyManager`용 빈 GameObject 생성 (이름: `EnemyManager`), `EnemyManager` 컴포넌트 추가
  - [ ] `_enemyPrefab` 필드에 위에서 만든 `EnemyDummy` 프리팹 연결
  - [ ] `_healthBarPrefab` 필드에 `HealthBar` 프리팹 연결
  - [ ] `_worldSpaceCanvas` 필드에 `WorldSpaceCanvas`의 Transform 연결
  - [ ] `_healthBarOffset` 값 설정 (기본 0, 1, 0 — 캐릭터 머리 위)
- [ ] `Player` 오브젝트에 `PlayerHealth` 컴포넌트 추가
  - [ ] `_maxHealth` 값 설정 (기본 10)
  - [ ] `_healthBarPrefab`, `_worldSpaceCanvas`, `_healthBarOffset` 필드를 `EnemyManager`와 동일하게 연결
- [ ] 테스트: 씬 실행 후 아무 스크립트에서 `EnemyManager.Instance.SpawnEnemy(position)`을 임시 호출해 체력바가 함께 생성되고 따라다니는지 확인
