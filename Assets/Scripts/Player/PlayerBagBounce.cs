using UnityEngine;
using Adbagture.Item;

namespace Adbagture.Player
{
    [RequireComponent(typeof(Animator))]
    public class PlayerBagBounce : MonoBehaviour
    {
        private static readonly int PickupBagBool = Animator.StringToHash("PickupBag");

        [SerializeField] private float _pickupHoldDuration = 0.5f;
        [SerializeField] private ParticleSystem _bagOpenEffectPrefab;

        private Animator _animator;

        private void Awake()
        {
            _animator = GetComponent<Animator>();
        }

        private void OnEnable()
        {
            InventoryManager.Instance.OnInventoryChanged += HandleInventoryChanged;
        }

        private void OnDisable()
        {
            if (InventoryManager.Instance != null)
            {
                InventoryManager.Instance.OnInventoryChanged -= HandleInventoryChanged;
            }
        }

        // 아이템 획득마다 PickupBag을 true로 세워 Animator의 Start->Sustain 상태로 진입시키고,
        // _pickupHoldDuration 후 자동으로 false로 되돌려 Idle/Move로 복귀시킴.
        // 연속으로 주우면 타이머가 매번 갱신되어 마지막 획득 시점 기준으로 유지 시간이 늘어남.
        private void HandleInventoryChanged()
        {
            _animator.SetBool(PickupBagBool, true);
            CancelInvoke(nameof(EndPickupBag));
            Invoke(nameof(EndPickupBag), _pickupHoldDuration);
        }

        private void EndPickupBag()
        {
            _animator.SetBool(PickupBagBool, false);
        }

        // PickupBag 애니메이션 클립에 등록하는 Animation Event가 이 이름으로 호출함(에디터 설정 필요)
        public void SpawnBagOpenEffect()
        {
            if (_bagOpenEffectPrefab != null)
            {
                Instantiate(_bagOpenEffectPrefab, transform.position, Quaternion.identity);
            }
        }
    }
}
