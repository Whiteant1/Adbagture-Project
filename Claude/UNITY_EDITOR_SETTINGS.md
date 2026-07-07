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

## Room 시스템 (RoomController / Door / RoomManager / EnemySpawnPoint)
- [ ] Door 프리팹 생성: `Collider2D`(Is Trigger 체크 해제, 벽처럼 막는 용도) + (선택) `SpriteRenderer` + `Door.cs` 컴포넌트. `SpriteRenderer` 필드는 자기 자신의 `SpriteRenderer`를 연결(없으면 콜라이더만 토글되고 색상 변화는 생략됨)
- [ ] Door 프리팹의 `SpriteRenderer` 색상 알파는 "닫힘"(평소 벽) 상태 기준으로 완전 불투명(255/1.0)으로 두면 됨. `Open Alpha` 필드(기본 0.3)로 열렸을 때 얼마나 반투명해질지 조절. 초기 상태는 `Door.Awake()`가 자동으로 `Open()`을 호출해 처리하므로 Collider2D/SpriteRenderer 컴포넌트를 수동으로 꺼둘 필요 없음
- [ ] 각 방마다 빈 GameObject 생성, `Collider2D`(예: BoxCollider2D)를 방 전체 범위를 덮도록 크기 조절 + **Is Trigger 체크**, `RoomController.cs` 컴포넌트 추가
- [ ] 방 안의 각 스폰 지점(기존 스프라이트만 있던 빈 오브젝트)에 `EnemySpawnPoint.cs` 컴포넌트 추가, `Enemy Prefab`(스폰할 적 프리팹)과 `Spawn Delay`(방 활성화 후 이 지점이 스폰되기까지 대기 시간, 초)를 인스펙터에서 지정
- [ ] RoomController의 `Doors` 배열에 해당 방을 막고 있는 Door 프리팹 인스턴스들을 모두 연결
- [ ] RoomController의 `Enemy Spawn Points` 배열에 위에서 만든 `EnemySpawnPoint` 오브젝트들을 연결 (더 이상 일반 Transform이 아니라 `EnemySpawnPoint` 컴포넌트가 붙은 오브젝트여야 함)
- [ ] 씬에 `EnemyManager`가 배치되어 있고 `Health Bar Prefab`/`World Space Canvas` 등이 할당되어 있는지 확인 (Enemy Prefab 필드는 컨텍스트 메뉴 테스트 스폰용으로만 쓰이고, 실제 방 스폰은 각 `EnemySpawnPoint`의 `Enemy Prefab`을 사용함)
- [ ] Player GameObject의 `CapsuleCollider2D`가 Is Trigger 체크 해제 상태인지 확인 (트리거 감지에는 Rigidbody2D + 둘 중 하나 이상의 트리거 콜라이더만 있으면 되므로 Player 쪽은 그대로 두면 됨)
- [ ] 방 트리거 GameObject의 **Transform Scale은 (1, 1, 1) 유지**, 범위는 `BoxCollider2D`의 Size/Offset 값을 직접 조정해서 맞출 것 (Scale을 키우면 콜라이더 크기도 같이 곱해져서 의도보다 훨씬 커짐 — 실제로 Player 시작 위치까지 트리거에 포함돼 씬 시작과 동시에 문이 닫히는 버그 발생한 적 있음)
- [ ] 씬에 빈 GameObject를 만들어 `RoomManager.cs` 컴포넌트 추가 (싱글턴, 필드 없음 — 씬에 하나만 존재하면 됨)
- [ ] 인접한 두 전투방이 문 하나를 공유하는 경우, Door 프리팹 인스턴스 1개만 배치하고 양쪽 `RoomController`의 `Doors` 배열에 같은 Door를 함께 등록 (RoomManager가 "동시에 한 방만 진행"을 강제하므로 조기 개방 문제 없음)
