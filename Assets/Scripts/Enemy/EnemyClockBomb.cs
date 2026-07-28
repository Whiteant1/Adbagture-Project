using System.Collections;
using UnityEngine;
using Adbagture.Player;

namespace Adbagture.Enemy
{
    // 리그 오브 레전드 질리언 Q(시한폭탄)처럼, 목표 지점까지 날아가 떨어진 뒤 일정 시간(퓨즈) 후 터지는 투척 폭탄.
    // 목표 지점은 던져지는 순간 고정되므로(투척 후 플레이어를 계속 쫓아가지 않음) 스킬샷처럼 회피 가능함.
    // 폭발 판정 범위는 같은 오브젝트의 AttackAreaTelegraph(PolygonCollider2D) 모양을 그대로 사용함.
    [RequireComponent(typeof(AttackAreaTelegraph))]
    public class EnemyClockBomb : MonoBehaviour
    {
        [SerializeField, Tooltip("던져진 뒤 목표 지점에 도착하기까지 걸리는 시간(초)")]
        private float _travelDuration = 0.5f;
        [SerializeField, Tooltip("목표 지점에 도착한 뒤 터지기까지 대기하는 시간(초) - 질리언 Q의 폭탄 타이머에 해당")]
        private float _fuseDuration = 2f;

        private AttackAreaTelegraph _area;
        private Vector3 _startPosition;
        private Vector3 _targetPosition;
        private float _damage;

        public void Init(Vector3 targetPosition, float damage)
        {
            _area = GetComponent<AttackAreaTelegraph>();
            _startPosition = transform.position;
            _targetPosition = targetPosition;
            _damage = damage;

            StartCoroutine(ThrowRoutine());
        }

        private IEnumerator ThrowRoutine()
        {
            float elapsed = 0f;

            while (elapsed < _travelDuration)
            {
                elapsed += Time.deltaTime;
                transform.position = Vector3.Lerp(_startPosition, _targetPosition, elapsed / _travelDuration);
                yield return null;
            }

            transform.position = _targetPosition;

            // 착지 후 터지기까지 남은 퓨즈 시간 동안 _growthSprites가 있으면 시계가 째깍거리는 것처럼
            // 순서대로 보여줌(비어있으면 아무 변화 없이 그대로 대기 - 하위 호환).
            _area.PlayGrowthAnimation(_fuseDuration);

            yield return new WaitForSeconds(_fuseDuration);

            Explode();
        }

        private void Explode()
        {
            PlayerController player = FindFirstObjectByType<PlayerController>();

            if (player != null && _area.Contains(player.transform.position))
            {
                PlayerHealth playerHealth = player.GetComponent<PlayerHealth>();
                if (playerHealth != null)
                {
                    playerHealth.TakeDamage(_damage);
                    Debug.Log($"{name}이(가) 폭발하며 Player에게 {_damage} 피해를 입힘");
                }
            }
            else
            {
                Debug.Log($"{name}이(가) 폭발했지만 Player가 범위를 벗어나 빗나감");
            }

            Destroy(gameObject);
        }
    }
}
