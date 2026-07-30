using UnityEngine;

namespace Adbagture.Enemy
{
    // 지우개 몬스터 - 제자리에서 장판을 펼치는 기본 MeleeEnemy 공격 대신, 공격 시작 시점의 플레이어 위치에
    // 장판을 그리고 그 장판이 노출되는 동안 자신이 직접 그 위로 뛰어들어 착지와 동시에 판정하는 "점프 슬램".
    // Idle/Chase 추적과 판정(PerformAttack)은 MeleeEnemy를 그대로 재사용하고 장판 위치/이동 방식만 교체.
    public class EnemyEraser : MeleeEnemy
    {
        private Vector3 _jumpStartPosition;
        private Vector3 _jumpTargetPosition;
        private float _jumpStartTime;

        // 공격 시작 시점의 플레이어 위치를 목표로 고정(스킬샷처럼 이후엔 추적하지 않음, EnemyClockBomb과 동일한 관례).
        protected override Vector3 GetTelegraphSpawnPosition()
        {
            _jumpStartPosition = transform.position;
            _jumpTargetPosition = TryGetPlayer(out Transform playerTransform) ? playerTransform.position : transform.position;
            _jumpStartTime = Time.time;

            return _jumpTargetPosition;
        }

        // 몬스터와 무관하게 플레이어 위치에 고정되는 장판이라 자신의 자식으로 만들지 않음.
        protected override Transform GetTelegraphParent()
        {
            return null;
        }

        // 기본(제자리 정지) 대신, 장판 노출 시간(_telegraphDuration) 동안 잡아둔 목표 위치로 뛰어들어
        // 장판 노출이 끝나는 순간(착지)과 정확히 맞물리도록 이동.
        protected override void OnTelegraphTick()
        {
            float t = _telegraphDuration > 0f ? Mathf.Clamp01((Time.time - _jumpStartTime) / _telegraphDuration) : 1f;
            _rigidbody.MovePosition(Vector2.Lerp(_jumpStartPosition, _jumpTargetPosition, t));
        }
    }
}
