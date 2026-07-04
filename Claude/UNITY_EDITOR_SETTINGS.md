# Unity Editor Manual Setup Checklist

## Player 마우스 방향 회전 설정
- [ ] Player GameObject의 `PlayerController` 컴포넌트에서 `_spriteForwardOffsetDegrees` 값을 스프라이트 기본 방향에 맞게 조정
  - 스프라이트가 기본적으로 위(+Y)를 바라보면: `90` (기본값)
  - 스프라이트가 기본적으로 오른쪽(+X)을 바라보면: `0`
  - 스프라이트가 기본적으로 아래(-Y)를 바라보면: `-90` (또는 `270`)
- [ ] `_camera` (선택): 비워두면 `Camera.main` 자동 할당 (Main Camera 태그가 `MainCamera`인지 확인)
- [ ] Play 모드에서 마우스를 움직이며 캐릭터가 항상 마우스 커서 방향을 바라보는지 확인, 값이 어색하면 위 오프셋을 조정
