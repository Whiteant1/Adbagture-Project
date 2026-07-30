using System.Collections.Generic;
using UnityEngine;

namespace Adbagture.Enemy
{
    // 최종 보스(가방) - RangedEnemy의 Chase/Attack/Retreat 카이팅 FSM을 그대로 재사용해 "원거리로 도망다니는"
    // 느낌을 내되, 실제 공격은 투사체 대신 다른 보스 몬스터(_summonPrefabs)를 소환하는 것으로 완전히 대체함.
    // 소환된 몬스터는 SummonedEnemyDecay가 붙어 시간이 지날수록 스스로 체력이 깎이므로, 플레이어가 처치하지
    // 못해도 결국 소환수가 무한정 버티지 않음.
    public class EnemyBag : RangedEnemy
    {
        [SerializeField, Tooltip("공격 시 무작위로 소환하는 다른 보스 몬스터 프리팹 목록")]
        private Enemy[] _summonPrefabs;
        [SerializeField, Tooltip("자신 기준 소환 위치가 무작위로 흩어지는 반경")]
        private float _summonSpawnRadius = 3f;
        [SerializeField, Tooltip("동시에 살아있을 수 있는 소환수 최대 개수 - 이미 가득 찼으면 이번 공격은 소환 없이 지나감")]
        private int _maxActiveSummons = 3;
        [SerializeField, Range(0f, 1f), Tooltip("소환된 몬스터가 틱마다 잃는 체력 - 각자의 최대 체력에 대한 비율(기본 0.03 = 3%). 몬스터마다 최대 체력이 달라도 항상 같은 비율로 깎여 생존 시간이 비슷해짐(3%/초 기준 최대 약 30초)")]
        private float _summonDamagePercentPerTick = 0.03f;
        [SerializeField, Tooltip("소환된 몬스터의 체력 감소 틱 간격(초)")]
        private float _summonTickInterval = 1f;

        private readonly List<Enemy> _activeSummons = new List<Enemy>();

        protected override void LaunchAttack(Vector3 targetPosition)
        {
            _activeSummons.RemoveAll(summon => summon == null);

            if (_summonPrefabs == null || _summonPrefabs.Length == 0 || _activeSummons.Count >= _maxActiveSummons)
            {
                return;
            }

            Enemy prefab = _summonPrefabs[Random.Range(0, _summonPrefabs.Length)];
            Vector3 spawnPosition = transform.position + (Vector3)(Random.insideUnitCircle * _summonSpawnRadius);

            Enemy summon = Instantiate(prefab, spawnPosition, Quaternion.identity);
            // 소환수는 원본 프리팹이 보스로 쓰이는 몬스터(Enemy.IsBoss)여도 항상 일반 몬스터용 체력바로 표시.
            EnemyManager.Instance.CreateHealthBar(summon, useBossBar: false);
            summon.gameObject.AddComponent<SummonedEnemyDecay>().Init(summon.MaxHealth * _summonDamagePercentPerTick, _summonTickInterval);
            _activeSummons.Add(summon);

            Debug.Log($"{name}이(가) {summon.name}을(를) 소환함(시간이 지나면 스스로 체력이 감소함)");
        }
    }
}
