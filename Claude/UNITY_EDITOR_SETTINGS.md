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

## Player 8방향 이동 애니메이션 (PlayerAnimation.controller)
`PlayerController.cs`가 `MoveX`/`MoveY` float 파라미터를 매 프레임 갱신하도록 코드 수정 완료(정지 시에는 마지막 방향값 유지). 아래는 `Assets/Animations/PlayerAnimation.controller`를 8방향 Blend Tree로 구성하는 절차.

- [ ] `PlayerAnimation.controller`를 더블클릭해 Animator 창 열기
- [ ] Parameters 탭에서 Float 파라미터 2개 추가: `MoveX`, `MoveY` (기존 `isMoved` Bool은 그대로 유지)
- [ ] 기존 `Move` 상태(State)를 우클릭 → **Convert State to Blend Tree** 선택 (기존에 연결된 `Idle ↔ Move` 전환 조건(`isMoved`)이 그대로 유지됨)
- [ ] 생성된 Blend Tree를 더블클릭해서 들어간 뒤, Inspector에서 `Blend Type`을 **2D Freeform Directional**로 변경, `Parameters`를 `MoveX` / `MoveY`로 지정
- [ ] `Motion` 리스트에 `Assets/Animations/` 폴더의 8개 클립을 추가하고, 각 클립의 Pos X / Pos Y를 아래 표대로 입력 (방향 단위 벡터)

| 클립 | Pos X | Pos Y |
|---|---|---|
| Move_East | 1 | 0 |
| Move_NorthEast | 0.71 | 0.71 |
| Move_North | 0 | 1 |
| Move_NorthWest | -0.71 | 0.71 |
| Move_West | -1 | 0 |
| Move_SouthWest | -0.71 | -0.71 |
| Move_South | 0 | -1 |
| Move_SouthEast | 0.71 | -0.71 |

- [ ] Blend Tree 미리보기 하단 슬라이더(또는 씬 좌측 하단 Preview)로 8방향 + 대각선 사이 보간이 자연스럽게 섞이는지 확인
- [ ] Play 모드에서 WASD 8방향 입력 시 대응하는 스프라이트가 재생되는지, 정지 시 마지막 방향의 첫 프레임(또는 Idle)에서 멈추는지 확인
- [ ] (정리) `Assets/Animations/rucksack_*_0.controller` 8개는 스프라이트 시트를 씬에 드래그할 때 자동 생성된 미사용 산출물이므로 삭제 권장 (`Move_*.anim` 클립 자체는 Blend Tree가 참조하므로 유지)