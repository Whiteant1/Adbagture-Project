using UnityEngine;

namespace Adbagture.Enemy
{
    // 소환된 몬스터(EnemyBag 등)에 런타임으로 부착해, 시간이 지날수록 스스로 체력이 깎이게 만드는 범용 컴포넌트.
    // 소환수가 무한정 버티지 못하도록 하기 위함 - 특정 몬스터 타입에 종속되지 않고 Enemy를 상속하는
    // 어떤 프리팹에도 소환 시점에 AddComponent + Init으로 붙여서 재사용 가능.
    [RequireComponent(typeof(Enemy))]
    public class SummonedEnemyDecay : MonoBehaviour
    {
        private Enemy _enemy;
        private float _damagePerTick;
        private float _tickInterval;
        private float _nextTickTime;

        public void Init(float damagePerTick, float tickInterval)
        {
            _enemy = GetComponent<Enemy>();
            _damagePerTick = damagePerTick;
            _tickInterval = tickInterval;
            _nextTickTime = Time.time + tickInterval;
        }

        private void Update()
        {
            if (Time.time < _nextTickTime)
            {
                return;
            }

            _nextTickTime = Time.time + _tickInterval;
            _enemy.TakeDamage(_damagePerTick);
        }
    }
}
