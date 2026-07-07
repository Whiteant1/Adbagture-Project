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
- [ ] Door 프리팹 생성: `Collider2D`(Is Trigger 체크 해제, 벽처럼 막는 용도) + (선택) `SpriteRenderer` + `Door.cs` 컴포넌트. `SpriteRenderer` 필드는 자기 자신의 `SpriteRenderer`를 연결(없으면 콜라이더만 토글되고 색상 변화는 생략됨)
- [ ] Door 프리팹의 `SpriteRenderer` 색상 알파는 "닫힘"(평소 벽) 상태 기준으로 완전 불투명(255/1.0)으로 두면 됨. `Open Alpha` 필드(기본 0.3)로 열렸을 때 얼마나 반투명해질지 조절. 초기 상태는 `Door.Awake()`가 자동으로 `Open()`을 호출해 처리하므로 Collider2D/SpriteRenderer 컴포넌트를 수동으로 꺼둘 필요 없음
- [ ] 각 방마다 빈 GameObject 생성, `Collider2D`(예: BoxCollider2D)를 방 전체 범위를 덮도록 크기 조절 + **Is Trigger 체크**, `RoomController.cs` 컴포넌트 추가
- [ ] RoomController의 `Doors` 배열에 해당 방을 막고 있는 Door 프리팹 인스턴스들을 모두 연결
- [ ] RoomController의 Enemy Spawn Points 배열에 몬스터가 생성될 위치의 빈 Transform들을 자식으로 만들어 연결
- [ ] 씬에 `EnemyManager`가 배치되어 있고 `Enemy Prefab`이 할당되어 있는지 확인 (RoomController는 `EnemyManager.Instance.SpawnEnemy(...)`를 사용)
- [ ] Player GameObject의 `CapsuleCollider2D`가 Is Trigger 체크 해제 상태인지 확인 (트리거 감지에는 Rigidbody2D + 둘 중 하나 이상의 트리거 콜라이더만 있으면 되므로 Player 쪽은 그대로 두면 됨)
- [ ] 방 트리거 GameObject의 **Transform Scale은 (1, 1, 1) 유지**, 범위는 `BoxCollider2D`의 Size/Offset 값을 직접 조정해서 맞출 것 (Scale을 키우면 콜라이더 크기도 같이 곱해져서 의도보다 훨씬 커짐 — 실제로 Player 시작 위치까지 트리거에 포함돼 씬 시작과 동시에 문이 닫히는 버그 발생한 적 있음)
- [ ] 씬에 빈 GameObject를 만들어 `RoomManager.cs` 컴포넌트 추가 (싱글턴, 필드 없음 — 씬에 하나만 존재하면 됨)
- [ ] 인접한 두 전투방이 문 하나를 공유하는 경우, Door 프리팹 인스턴스 1개만 배치하고 양쪽 `RoomController`의 `Doors` 배열에 같은 Door를 함께 등록 (RoomManager가 "동시에 한 방만 진행"을 강제하므로 조기 개방 문제 없음)
