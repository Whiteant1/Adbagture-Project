using UnityEngine;
using Adbagture.Item;

namespace Adbagture.Player
{
    [RequireComponent(typeof(Animator))]
    public class PlayerBagBounce : MonoBehaviour
    {
        private static readonly int PickupBagTrigger = Animator.StringToHash("PickupBag");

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

        // 아이템 획득마다 Animator의 PickupBag 트리거를 발동, 실제 가방 열림 연출은 PlayerAnimation.controller의
        // PickupBag 상태(클립)가 담당
        private void HandleInventoryChanged()
        {
            _animator.SetTrigger(PickupBagTrigger);
        }

        // PickupBag 애니메이션 클립에 등록하는 Animation Event가 이 이름으로 호출함(에디터 설정 필요)
        public void SpawnBagOpenEffect()
        {
            if (_bagOpenEffectPrefab == null)
            {
                return;
            }

            // 플레이어의 자식으로 붙여서 계속 따라다니게 하고, 재생 시간이 끝나면 자동으로 파괴
            ParticleSystem effect = Instantiate(_bagOpenEffectPrefab, transform.position, Quaternion.identity, transform);
            ParticleSystem.MainModule main = effect.main;
            Destroy(effect.gameObject, main.duration + main.startLifetime.constantMax);
        }
    }
}
