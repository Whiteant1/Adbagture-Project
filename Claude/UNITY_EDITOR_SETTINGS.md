# Unity Editor Manual Setup Checklist

## 적 더미 (EnemyDummy)
- [ ] `Assets/Scenes/GameScene.unity`에 적 스프라이트용 GameObject 생성 (이름: `EnemyDummy`)
- [ ] Collider2D 추가 (스프라이트 크기에 맞게, 예: `CapsuleCollider2D` 또는 `CircleCollider2D`)
- [ ] `EnemyDummy` 컴포넌트 추가 (베이스 `Enemy` 클래스의 필드가 Inspector에 노출됨)
  - [ ] `_maxHealth` 값 설정 (기본 10)
  - [ ] `_moveSpeed` 값 설정 (기본 2 — 현재 EnemyDummy는 미사용, 추후 이동 AI 추가 시 사용)
  - [ ] `_attackPower` 값 설정 (기본 1 — 현재 EnemyDummy는 미사용, 추후 공격 로직 추가 시 사용)
  - [ ] `_dropItemPrefab` 필드에 사망 시 드롭할 아이템 프리팹 연결 (선택 사항, 비워두면 드롭 없음)
