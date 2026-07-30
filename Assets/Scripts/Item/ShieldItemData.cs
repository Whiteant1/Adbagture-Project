using UnityEngine;
using Adbagture.Player;

namespace Adbagture.Item
{
    // 다음 피해 1회를 완전히 무효화하는 보호막을 생성하는 아이템 (예: 지우개). 지속시간 개념은 없고
    // (한 번 맞으면 즉시 소모) 재사용 쿨타임만 있음 - 쿨타임 중이면 사용에 실패하고(Use가 false 반환) 소비되지 않음.
    [CreateAssetMenu(fileName = "ShieldItemData", menuName = "Adbagture/Item/Shield Item Data")]
    public class ShieldItemData : ItemData
    {
        [SerializeField, Tooltip("재사용 대기시간(초)")]
        private float _cooldown = 30f;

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
            player.GetComponent<PlayerHealth>().ActivateShield();
            _nextUsableTime = Time.time + _cooldown;
            return true;
        }
    }
}
