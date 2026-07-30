using UnityEngine;
using Adbagture.Player;

namespace Adbagture.Item
{
    // 정해진 지속시간 동안만 이동속도를 늘리는 아이템 (예: 시계). AttackRangeBuffItemData와 동일한 관례로
    // 스스로 쿨타임을 관리 - 쿨타임 중이면 사용에 실패하고(Use가 false 반환) 소비되지 않음.
    [CreateAssetMenu(fileName = "MoveSpeedBuffItemData", menuName = "Adbagture/Item/Move Speed Buff Item Data")]
    public class MoveSpeedBuffItemData : ItemData
    {
        [SerializeField, Tooltip("이동속도 증가 비율(0.3 = +30%)")]
        private float _moveSpeedBonusPercent = 0.3f;
        [SerializeField, Tooltip("버프 지속시간(초)")]
        private float _duration = 60f;
        [SerializeField, Tooltip("재사용 대기시간(초) - 사용 시점부터 카운트되며 지속시간을 포함함")]
        private float _cooldown = 120f;

        private float _nextUsableTime;

        // 쿨타임으로 재사용을 제한하는 아이템이라 소모되지 않고 계속 슬롯에 남아있어야 함
        public override bool IsConsumedOnUse => false;

        public override float GetCooldownDuration()
        {
            return _cooldown;
        }

        public override float GetCooldownRemaining()
        {
            return Mathf.Max(0f, _nextUsableTime - Time.time);
        }

        public override bool Use(PlayerController player)
        {
            if (Time.time < _nextUsableTime)
            {
                Debug.Log($"{name}이(가) 쿨타임 중이라 사용할 수 없음(남은 시간: {_nextUsableTime - Time.time:F1}초)");
                return false;
            }

            base.Use(player);
            player.GetComponent<PlayerItemBuffs>().ApplyMoveSpeedBuff(1f + _moveSpeedBonusPercent, _duration);
            _nextUsableTime = Time.time + _cooldown;
            return true;
        }
    }
}
