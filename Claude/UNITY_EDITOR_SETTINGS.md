# Unity Editor Manual Setup Checklist

## 공통 UI 규격 치트시트
기준 해상도 1920 × 1080 (Landscape, Full HD). Screen Space 요소는 px 단위, World Space 요소는 world unit 단위.

| 요소 | 타입 | 크기 (W×H) | 비고 |
|---|---|---|---|
| Canvas_ScreenSpace | Screen Space | 1920 × 1080 | Reference Resolution, Match 0.5 |
| UI_Inventory | Screen Space | 1720 × 700 | 하단 고정(가로 중앙, 양옆 50px 여백), 화면 아래→위 슬라이드. `InventoryUI` 연결 완료 |
| SlotGrid | Screen Space | 820 × 540 | UI_Inventory 중앙, Grid Layout Group |
| InventorySlot | Screen Space | 120 × 120 | 8×4 = 32칸, Spacing 20×20 |
| InventorySlot/CountText | Screen Space | 60 × 30 | 슬롯 우하단 정렬, 아이템 개수 표시 |

## Room 시스템 (RoomController / Door)
- [ ] Door 프리팹 생성: `Collider2D`(Is Trigger 체크 해제, 벽처럼 막는 용도) + (선택) `SpriteRenderer` + `Door.cs` 컴포넌트. `SpriteRenderer` 필드는 자기 자신의 `SpriteRenderer`를 연결(없으면 콜라이더만 토글됨)
- [ ] Door 프리팹의 기본 상태를 "열림"으로 둠: 배치 직후 Collider2D 컴포넌트 체크박스와 SpriteRenderer 컴포넌트 체크박스를 모두 꺼서 평소엔 통과 가능하게 설정 (RoomController가 방 진입 시 Close(), 클리어 시 Open() 호출)
- [ ] 각 방마다 빈 GameObject 생성, `Collider2D`(예: BoxCollider2D)를 방 전체 범위를 덮도록 크기 조절 + **Is Trigger 체크**, `RoomController.cs` 컴포넌트 추가
- [ ] RoomController의 `Doors` 배열에 해당 방을 막고 있는 Door 프리팹 인스턴스들을 모두 연결
- [ ] RoomController의 Enemy Spawn Points 배열에 몬스터가 생성될 위치의 빈 Transform들을 자식으로 만들어 연결
- [ ] 씬에 `EnemyManager`가 배치되어 있고 `Enemy Prefab`이 할당되어 있는지 확인 (RoomController는 `EnemyManager.Instance.SpawnEnemy(...)`를 사용)
- [ ] Player GameObject의 `CapsuleCollider2D`가 Is Trigger 체크 해제 상태인지 확인 (트리거 감지에는 Rigidbody2D + 둘 중 하나 이상의 트리거 콜라이더만 있으면 되므로 Player 쪽은 그대로 두면 됨)
