# Unity Editor Manual Setup Checklist

## 카메라 — 플레이어 추적 (CameraFollow)
- [ ] `Main Camera`에 `CameraFollow` 컴포넌트 추가
  - [ ] `_target` 필드에 `Player` 오브젝트의 Transform 드래그하여 연결
  - [ ] `_offset` 값 설정 (기본 0,0 — 필요 시 화면 구도에 맞게 조정)
  - [ ] `_smoothTime` 값 설정 (기본 0.2 — 값이 작을수록 더 빠르게, 클수록 더 느리고 부드럽게 따라감)
