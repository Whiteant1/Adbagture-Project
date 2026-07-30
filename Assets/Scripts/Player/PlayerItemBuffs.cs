using UnityEngine;

namespace Adbagture.Player
{
    // 정해진 지속시간 동안만 적용되는 아이템 버프(사거리/이동속도 등)를 관리. PlayerStatusEffects(몬스터가
    // 거는 디버프)와 동일한 관례(Time.time 기준 종료 시각, Update()에서 매 프레임 배율 갱신) - 대상이
    // 아이템으로 얻는 버프라는 점만 다름. 쿨타임 자체는 각 ItemData가 스스로 관리하고, 이 컴포넌트는
    // "지금 배율이 얼마인가"만 담당.
    [RequireComponent(typeof(PlayerController))]
    public class PlayerItemBuffs : MonoBehaviour
    {
        private PlayerController _playerController;

        private float _attackRangeEndTime = float.NegativeInfinity;
        private float _attackRangeMultiplierValue = 1f;
        private float _moveSpeedEndTime = float.NegativeInfinity;
        private float _moveSpeedMultiplierValue = 1f;

        // 축구공(AttackRangeBuffItemData) 버프 적용 중인 동안의 사거리 배율 - PlayerAttack이 매 공격마다 읽어감
        public float AttackRangeMultiplier { get; private set; } = 1f;

        private void Awake()
        {
            _playerController = GetComponent<PlayerController>();
        }

        private void Update()
        {
            AttackRangeMultiplier = Time.time < _attackRangeEndTime ? _attackRangeMultiplierValue : 1f;
            _playerController.ItemMoveSpeedMultiplier = Time.time < _moveSpeedEndTime ? _moveSpeedMultiplierValue : 1f;
        }

        // 축구공(AttackRangeBuffItemData)이 호출
        public void ApplyAttackRangeBuff(float multiplier, float duration)
        {
            _attackRangeMultiplierValue = multiplier;
            _attackRangeEndTime = Time.time + duration;
        }

        // 시계(MoveSpeedBuffItemData)가 호출
        public void ApplyMoveSpeedBuff(float multiplier, float duration)
        {
            _moveSpeedMultiplierValue = multiplier;
            _moveSpeedEndTime = Time.time + duration;
        }

        // StatusEffectBarUI가 아이콘 카운트다운 표시에 사용 - PlayerStatusEffects.GetRemainingDuration과 동일한 관례
        public float GetRemainingDuration(BuffType type)
        {
            float endTime = type switch
            {
                BuffType.AttackRange => _attackRangeEndTime,
                BuffType.MoveSpeed => _moveSpeedEndTime,
                _ => float.NegativeInfinity
            };

            return Mathf.Max(0f, endTime - Time.time);
        }
    }
}
