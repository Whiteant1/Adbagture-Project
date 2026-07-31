using System.Collections;
using UnityEngine;
using Adbagture.Player;

namespace Adbagture.Enemy
{
    // 리그 오브 레전드 질리언 Q(시한폭탄)처럼, 목표 지점까지 날아가 떨어진 뒤 일정 시간(퓨즈) 후 터지는 투척 폭탄.
    // 목표 지점은 던져지는 순간 고정되므로(투척 후 플레이어를 계속 쫓아가지 않음) 스킬샷처럼 회피 가능함.
    // 퓨즈가 다 되면 곧바로 터지지 않고, 폭발 범위를 보여주는 별도 장판(_explosionTelegraphPrefab)을
    // 잠깐 소환해 눈에 보이게 한 뒤 그 장판 모양을 기준으로 판정("범위가 안 보인다"는 피드백 반영,
    // MeleeEnemy가 공격 전 장판으로 예고하는 것과 동일한 관례).
    [RequireComponent(typeof(AttackAreaTelegraph))]
    public class EnemyClockBomb : MonoBehaviour
    {
        [SerializeField, Tooltip("던져진 뒤 목표 지점에 도착하기까지 걸리는 시간(초)")]
        private float _travelDuration = 0.5f;
        [SerializeField, Tooltip("목표 지점에 도착한 뒤 터지기까지 대기하는 시간(초) - 질리언 Q의 폭탄 타이머에 해당")]
        private float _fuseDuration = 2f;
        [SerializeField, Tooltip("폭발 범위를 눈에 보이게 표시할 장판 프리팹(Prefab_AttackTelegraph 등, MeleeEnemy._telegraphPrefab과 동일한 것 재사용 가능) - 비워두면 기존처럼 폭탄 자신의 판정 모양으로만 조용히 터짐")]
        private AttackAreaTelegraph _explosionTelegraphPrefab;
        [SerializeField, Tooltip("_explosionTelegraphPrefab의 스프라이트/Collider2D 원본 크기에 곱해지는 배율 - 실제 폭발 범위가 이 크기가 됨")]
        private Vector2 _explosionAreaScale = Vector2.one;
        [SerializeField, Tooltip("폭발 범위 장판을 보여준 뒤 실제로 판정/폭발하기까지 대기하는 시간(초) - 이 순간 동안 플레이어가 범위를 보고 피할 수 있음")]
        private float _explosionTelegraphDuration = 0.4f;

        // 착지 후 째깍거리는 스프라이트 연출 전용(자기 자신) - 실제 폭발 판정에는 더 이상 사용하지 않음
        private AttackAreaTelegraph _area;
        private Animator _animator;
        private Vector3 _startPosition;
        private Vector3 _targetPosition;
        private float _damage;

        public void Init(Vector3 targetPosition, float damage)
        {
            _area = GetComponent<AttackAreaTelegraph>();
            _animator = GetComponent<Animator>();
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
            SyncAnimationToFuse();

            yield return new WaitForSeconds(_fuseDuration);

            yield return TelegraphAndExplode();
        }

        // 착지 시점 애니메이터의 현재 상태(째깍거리는 클립) 재생 속도를 조절해, 클립 한 바퀴 재생 시간이
        // 실제로 터지는 순간과 정확히 일치하도록 맞춤. 실제 폭발(Explode 호출)은 _fuseDuration이 끝난
        // 뒤에도 곧바로 일어나지 않고 TelegraphAndExplode()가 _explosionTelegraphDuration만큼 더 기다렸다가
        // 발생하므로, 애니메이션 총 재생 시간은 _fuseDuration만이 아니라 그 합(_fuseDuration +
        // _explosionTelegraphDuration)에 맞춰야 함 - _fuseDuration만 기준으로 삼으면 시계가 다 째깍거린
        // 뒤에도 폭발 범위 장판이 노출되는 동안(_explosionTelegraphDuration) 아무 일도 안 일어나는 것처럼
        // 보여 애니메이션과 실제 폭발 타이밍이 어긋나 보이던 문제가 있었음.
        private void SyncAnimationToFuse()
        {
            if (_animator == null)
            {
                return;
            }

            // _explosionTelegraphPrefab이 비어있으면 TelegraphAndExplode()가 대기 없이 곧바로 터뜨리므로,
            // 그 경우엔 _explosionTelegraphDuration을 더하지 않아야 실제 타이밍과 어긋나지 않는다.
            float totalDuration = _fuseDuration + (_explosionTelegraphPrefab != null ? _explosionTelegraphDuration : 0f);

            if (totalDuration <= 0f)
            {
                return;
            }

            AnimatorStateInfo stateInfo = _animator.GetCurrentAnimatorStateInfo(0);
            float clipLength = stateInfo.length;

            if (clipLength <= 0f)
            {
                return;
            }

            // 착지 전(투척되는 동안)부터 이미 루프 재생 중이던 애니메이션이라 이 시점의 재생 위치(위상)가
            // 임의의 값임 - speed만 조절하면 폭발 시점에 항상 "착지 시점과 같았던 위상"으로 되돌아올 뿐
            // 마지막 프레임과는 무관해짐(정확히 1바퀴가 지나면 시작 위상으로 복귀하기 때문). 착지 시점을
            // 위상 0으로 강제 리셋한 뒤 속도를 맞춰야 정확히 1바퀴 재생 후 폭발 시점에 마지막 프레임이 됨.
            _animator.Play(stateInfo.fullPathHash, 0, 0f);
            _animator.speed = clipLength / totalDuration;
        }

        // 터지기 직전에 폭발 범위를 보여주는 장판을 소환해 잠깐 노출한 뒤(플레이어가 보고 피할 시간을 줌)
        // 그 장판의 모양을 기준으로 실제 판정을 수행. _explosionTelegraphPrefab이 비어있으면
        // 이 단계 없이 곧바로 폭탄 자신의 판정 모양으로 터짐(하위 호환).
        private IEnumerator TelegraphAndExplode()
        {
            AttackAreaTelegraph explosionTelegraph = null;

            if (_explosionTelegraphPrefab != null)
            {
                explosionTelegraph = Instantiate(_explosionTelegraphPrefab, transform.position, Quaternion.identity);
                explosionTelegraph.transform.localScale = new Vector3(_explosionAreaScale.x, _explosionAreaScale.y, 1f);
                explosionTelegraph.PlayGrowthAnimation(_explosionTelegraphDuration);

                yield return new WaitForSeconds(_explosionTelegraphDuration);
            }

            Explode(explosionTelegraph != null ? explosionTelegraph : _area);
        }

        private void Explode(AttackAreaTelegraph judgeArea)
        {
            PlayerController player = FindFirstObjectByType<PlayerController>();

            if (player != null && judgeArea.Contains(player.transform.position))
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

            if (judgeArea != _area)
            {
                Destroy(judgeArea.gameObject);
            }

            Destroy(gameObject);
        }
    }
}
