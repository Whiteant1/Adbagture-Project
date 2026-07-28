using UnityEngine;

namespace Adbagture.Enemy
{
    // 질리언 Q 스타일 원거리 몬스터 - 사거리 안에 들어오면 직선 투사체 대신 목표 지점에 시한폭탄(EnemyClockBomb)을
    // 투척함. RangedEnemy의 Idle/Chase/Attack/Retreat FSM과 사거리/쿨타임 판정은 그대로 재사용하고,
    // 실제 발사체만 EnemyClockBomb로 교체.
    public class EnemyClock : RangedEnemy
    {
        [SerializeField, Tooltip("공격 시 목표 지점에 투척하는 시한폭탄 프리팹")]
        private EnemyClockBomb _bombPrefab;

        protected override void LaunchAttack(Vector3 targetPosition)
        {
            if (_bombPrefab == null)
            {
                return;
            }

            EnemyClockBomb bomb = Instantiate(_bombPrefab, transform.position, Quaternion.identity);
            bomb.Init(targetPosition, _attackPower);

            Debug.Log($"{name}이(가) Player가 있던 자리에 시한폭탄을 투척함");
        }
    }
}
