using UnityEngine;
using Adbagture.Item;

namespace Adbagture.Player
{
    [RequireComponent(typeof(Animator))]
    public class PlayerBagBounce : MonoBehaviour
    {
        private static readonly int PickupBagTrigger = Animator.StringToHash("PickupBag");

        [SerializeField] private ParticleSystem _bagOpenEffectPrefab;
        [SerializeField] private Vector3 _bagOpenEffectOffset = new Vector3(0f, 0.5f, 0f);

        private Animator _animator;
        private ParticleSystem _activeEffect;

        private void Awake()
        {
            _animator = GetComponent<Animator>();
        }

        private void OnEnable()
        {
            CompartmentManager.Instance.OnCompartmentChanged += HandlePocketChanged;
            FrontPocketManager.Instance.OnFrontPocketChanged += HandlePocketChanged;
        }

        private void OnDisable()
        {
            if (CompartmentManager.Instance != null)
            {
                CompartmentManager.Instance.OnCompartmentChanged -= HandlePocketChanged;
            }

            if (FrontPocketManager.Instance != null)
            {
                FrontPocketManager.Instance.OnFrontPocketChanged -= HandlePocketChanged;
            }
        }

        // Compartment/FrontPocket 어느 쪽에 담기든(ItemPickup의 라우팅 결과와 무관하게) 동일하게 반응,
        // 실제 가방 열림 연출은 PlayerAnimation.controller의 PickupBag 상태(클립)가 담당
        private void HandlePocketChanged()
        {
            _animator.SetTrigger(PickupBagTrigger);
        }

        // PickupBag 애니메이션 클립 중간의 Animation Event가 이 이름으로 호출함(에디터 설정 필요)
        public void SpawnBagOpenEffect()
        {
            if (_bagOpenEffectPrefab == null)
            {
                return;
            }

            if (_activeEffect != null)
            {
                Destroy(_activeEffect.gameObject);
            }

            // 플레이어의 자식으로 붙여서 계속 따라다니게 함. 사라지는 시점은 DespawnBagOpenEffect가 담당
            _activeEffect = Instantiate(_bagOpenEffectPrefab, transform.position + _bagOpenEffectOffset, Quaternion.identity, transform);
        }

        // PickupBag 애니메이션 클립이 끝나는 지점의 Animation Event가 이 이름으로 호출함(에디터 설정 필요)
        // 새 파티클 방출만 멈추고, 이미 나온 파티클은 각자 수명을 다 채운 뒤 사라지면 오브젝트를 파괴함
        public void DespawnBagOpenEffect()
        {
            if (_activeEffect == null)
            {
                return;
            }

            _activeEffect.Stop(true, ParticleSystemStopBehavior.StopEmitting);
            Destroy(_activeEffect.gameObject, _activeEffect.main.startLifetime.constantMax);
            _activeEffect = null;
        }
    }
}
