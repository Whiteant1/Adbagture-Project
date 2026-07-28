using System.Collections;
using UnityEngine;
using Adbagture.Player;

namespace Adbagture.Enemy
{
    // 공격 판정이 끝난 자리에 남아 틱마다 피해를 주는 장판(예: 물웅덩이). 정해진 시간이 지나면 스스로
    // 사라지지 않고, 소유한 몬스터가 다음 공격 시점에 명시적으로 Destroy할 때까지(또는 던전이 정리될 때까지) 유지됨.
    // AttackAreaTelegraph의 PolygonCollider2D 모양을 그대로 재사용해 판정 범위를 공격 범위와 동일하게 유지함.
    [RequireComponent(typeof(AttackAreaTelegraph))]
    public class DamageZone : MonoBehaviour
    {
        private AttackAreaTelegraph _area;
        private PlayerController _player;
        private float _damagePerTick;
        private float _tickInterval;

        public void Init(float damagePerTick, float tickInterval)
        {
            _area = GetComponent<AttackAreaTelegraph>();
            _damagePerTick = damagePerTick;
            _tickInterval = tickInterval;

            StartCoroutine(TickDamage());
        }

        private IEnumerator TickDamage()
        {
            WaitForSeconds wait = new WaitForSeconds(_tickInterval);

            while (true)
            {
                yield return wait;

                if (_player == null)
                {
                    _player = FindFirstObjectByType<PlayerController>();
                }

                if (_player == null || !_area.Contains(_player.transform.position))
                {
                    continue;
                }

                PlayerHealth playerHealth = _player.GetComponent<PlayerHealth>();
                if (playerHealth != null)
                {
                    playerHealth.TakeDamage(_damagePerTick);
                }
            }
        }
    }
}
