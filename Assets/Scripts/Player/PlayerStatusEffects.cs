using UnityEngine;
using Adbagture.Item;

namespace Adbagture.Player
{
    // 플레이어의 상태이상(Wet/ZipperTangle/Torn)을 관리. 각 상태이상은 지속시간만 갱신되고
    // 스택은 쌓이지 않음(같은 상태이상을 다시 걸어도 지속시간이 늘어나는 게 아니라 새로 시작됨).
    [RequireComponent(typeof(PlayerController), typeof(PlayerCombatStats))]
    public class PlayerStatusEffects : MonoBehaviour
    {
        [Header("Wet - 이동속도 감소")]
        [SerializeField] private float _wetDuration = 3f;
        [SerializeField, Range(0f, 1f)] private float _wetMoveSpeedMultiplier = 0.7f;

        [Header("Zipper Tangle - 공격속도 감소")]
        [SerializeField] private float _zipperTangleDuration = 3f;
        [SerializeField, Range(0f, 1f)] private float _zipperTangleAttackSpeedMultiplier = 0.7f;

        [Header("Torn - 일정 주기로 확률 판정, 성공 시 앞주머니 아이템 1개 삭제")]
        [SerializeField] private float _tornDuration = 5f;
        [SerializeField] private float _tornTickInterval = 1f;
        [SerializeField, Range(0f, 1f)] private float _tornChancePerTick = 0.2f;

        private PlayerController _playerController;
        private PlayerCombatStats _combatStats;

        private float _wetEndTime = float.NegativeInfinity;
        private float _zipperTangleEndTime = float.NegativeInfinity;
        private float _tornEndTime = float.NegativeInfinity;
        private float _nextTornTickTime;

        private void Awake()
        {
            _playerController = GetComponent<PlayerController>();
            _combatStats = GetComponent<PlayerCombatStats>();
        }

        private void Update()
        {
            _playerController.MoveSpeedMultiplier = Time.time < _wetEndTime ? _wetMoveSpeedMultiplier : 1f;
            _combatStats.AttackSpeedMultiplier = Time.time < _zipperTangleEndTime ? _zipperTangleAttackSpeedMultiplier : 1f;

            TickTorn();
        }

        private void TickTorn()
        {
            if (Time.time >= _tornEndTime || Time.time < _nextTornTickTime)
            {
                return;
            }

            _nextTornTickTime = Time.time + _tornTickInterval;

            if (Random.value < _tornChancePerTick && FrontPocketManager.Instance.RemoveRandomItem())
            {
                Debug.Log("찢어짐 효과로 앞주머니 아이템이 사라짐");
            }
        }

        // 몬스터 공격 등 외부에서 상태이상을 걸 때 호출하는 진입점
        public void ApplyStatusEffect(StatusEffectType type)
        {
            switch (type)
            {
                case StatusEffectType.Wet:
                    _wetEndTime = Time.time + _wetDuration;
                    break;

                case StatusEffectType.ZipperTangle:
                    _zipperTangleEndTime = Time.time + _zipperTangleDuration;
                    break;

                case StatusEffectType.Torn:
                    // 이미 걸려있는 도중 다시 걸리면 지속시간만 늘리고 틱 스케줄은 그대로 유지
                    if (Time.time >= _tornEndTime)
                    {
                        _nextTornTickTime = Time.time + _tornTickInterval;
                    }
                    _tornEndTime = Time.time + _tornDuration;
                    break;
            }

            Debug.Log($"{type} 상태이상 적용됨");
        }

        // StatusEffectBarUI 등이 매 프레임 폴링해 UI를 갱신할 때 사용(0 이하면 비활성 상태)
        public float GetRemainingDuration(StatusEffectType type)
        {
            float endTime = type switch
            {
                StatusEffectType.Wet => _wetEndTime,
                StatusEffectType.ZipperTangle => _zipperTangleEndTime,
                StatusEffectType.Torn => _tornEndTime,
                _ => float.NegativeInfinity
            };

            return Mathf.Max(0f, endTime - Time.time);
        }
    }
}
