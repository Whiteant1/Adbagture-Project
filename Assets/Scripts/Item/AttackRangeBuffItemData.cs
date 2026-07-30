using UnityEngine;
using Adbagture.Player;

namespace Adbagture.Item
{
    // 정해진 지속시간 동안만 공격 사거리를 늘리는 아이템 (예: 축구공). 다음 방 한정이 아니라 실제 초 단위
    // 쿨타임을 스스로 관리 - 재고가 남아있어도 쿨타임 중이면 사용에 실패하고(Use가 false 반환) 소비되지 않음.
    [CreateAssetMenu(fileName = "AttackRangeBuffItemData", menuName = "Adbagture/Item/Attack Range Buff Item Data")]
    public class AttackRangeBuffItemData : ItemData
    {
        [SerializeField, Tooltip("공격 사거리 증가 비율(0.2 = +20%)")]
        private float _attackRangeBonusPercent = 0.2f;
        [SerializeField, Tooltip("버프 지속시간(초)")]
        private float _duration = 60f;
        [SerializeField, Tooltip("재사용 대기시간(초) - 사용 시점부터 카운트되며 지속시간을 포함함")]
        private float _cooldown = 120f;

        // ScriptableObject 자체에 저장되는 런타임 전용 상태(직렬화되지 않음) - 싱글플레이라 아이템 종류당
        // 쿨타임 하나만 있으면 되고, 같은 종류를 여러 개 들고 있어도 쿨타임을 공유함.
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
            player.GetComponent<PlayerItemBuffs>().ApplyAttackRangeBuff(1f + _attackRangeBonusPercent, _duration);
            _nextUsableTime = Time.time + _cooldown;
            return true;
        }
    }
}
