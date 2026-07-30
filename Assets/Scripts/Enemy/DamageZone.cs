using System.Collections;
using UnityEngine;
using Adbagture.Player;

namespace Adbagture.Enemy
{
    // 공격 판정이 끝난 자리에 남아 일정 시간 동안 틱마다 피해를 주는 장판(예: 물웅덩이).
    // AttackAreaTelegraph의 Collider2D(Polygon/Circle/Capsule 등) 모양을 그대로 재사용해 판정 범위를 공격 범위와 동일하게 유지함.
    [RequireComponent(typeof(AttackAreaTelegraph))]
    public class DamageZone : MonoBehaviour
    {
        private AttackAreaTelegraph _area;
        private PlayerController _player;
        private float _damagePerTick;
        private float _tickInterval;

        public void Init(float damagePerTick, float tickInterval, float duration)
        {
            _area = GetComponent<AttackAreaTelegraph>();
            _damagePerTick = damagePerTick;
            _tickInterval = tickInterval;

            StartCoroutine(TickDamage());
            Destroy(gameObject, duration);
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
