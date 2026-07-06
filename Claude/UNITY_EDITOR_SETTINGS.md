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

## Player RotationAxis 설정 (마우스 조준 시 FirePoint만 회전)
Player 본체(스프라이트/Animator)는 회전시키지 않고, 조준 방향(FirePoint)만 마우스를 바라보도록 분리하기 위한 설정. World Space 오브젝트이므로 world unit 기준.

- [ ] Player 하위에 빈 GameObject 생성, 이름을 `RotationAxis`로 지정, Position `(0, 0, 0)` (Player 기준 로컬 원점)
- [ ] 기존 `FirePoint`를 Player의 자식에서 `RotationAxis`의 자식으로 드래그하여 재배치 (Local Position은 기존 값 유지 — 총구가 Player 중심에서 얼마나 떨어져 있었는지 그대로 사용)
- [ ] `RotationAxis`에 `RotationAxis.cs` 컴포넌트 추가
- [ ] `RotationAxis` 컴포넌트의 `Camera` 필드는 비워두면 `Camera.main` 자동 할당됨 (멀티 카메라 구성이면 직접 지정)
- [ ] `PlayerAttack`의 `_firePoint` 참조는 재부모 지정 후에도 동일한 오브젝트를 그대로 가리키므로 재할당 불필요 (직접 오브젝트 참조라 경로에 의존하지 않음)
- [ ] `PlayerController`의 회전 관련 필드(`_spriteForwardOffsetDegrees`, `Camera`)는 코드에서 제거되어 인스펙터에서도 사라짐 — Player 본체는 이제 이동만 하고 회전하지 않음