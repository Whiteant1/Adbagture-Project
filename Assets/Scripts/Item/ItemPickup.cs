using System.Collections;
using UnityEngine;
using Adbagture.Player;

namespace Adbagture.Item
{
    [RequireComponent(typeof(Collider2D))]
    [RequireComponent(typeof(SpriteRenderer))]
    public class ItemPickup : MonoBehaviour
    {
        [SerializeField] private ItemData _itemData;
        [SerializeField] private float _suckInDuration = 0.5f;

        private Collider2D _collider;
        private bool _isPickedUp;

        private void Awake()
        {
            _collider = GetComponent<Collider2D>();
            _collider.isTrigger = true;
            ApplyIcon();
        }

        public void Init(ItemData itemData)
        {
            _itemData = itemData;
            ApplyIcon();
        }

        private void ApplyIcon()
        {
            if (_itemData != null)
            {
                GetComponent<SpriteRenderer>().sprite = _itemData.ItemIcon;
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.TryGetComponent(out PlayerController player))
            {
                TryPickup(player);
            }
        }

        // ItemPickupRadius(더 넓은 획득 반경을 담당하는 자식 오브젝트)에서도 동일한 획득 로직을 타도록 공개
        public void TryPickup(PlayerController player)
        {
            if (_isPickedUp)
            {
                return;
            }

            if (!AddToStorage(_itemData))
            {
                return;
            }

            // 반영은 즉시 처리하고, 이 픽업은 재중복 트리거만 막은 채 연출이 끝나면 사라짐
            _isPickedUp = true;
            _collider.enabled = false;
            StartCoroutine(SuckIntoBag(player.transform));
        }

        // 기본은 Compartment(메인 인벤토리)로 이동하지만, 스택 가능한 아이템이 앞주머니에 이미 있으면(자리 있는 스택)
        // 앞주머니로 먼저 채움. Compartment가 가득 차 있으면 앞주머니 빈 칸에 대신 채우고, 둘 다 꽉 찼으면 습득 실패(false).
        private bool AddToStorage(ItemData item)
        {
            if (item.IsStackable && FrontPocketManager.Instance.HasAvailableStack(item))
            {
                return FrontPocketManager.Instance.AddItem(item);
            }

            if (CompartmentManager.Instance.AddItem(item))
            {
                return true;
            }

            return FrontPocketManager.Instance.AddItem(item);
        }

        // 아이템이 플레이어(가방) 쪽으로 빨려들어가듯 가속하며 축소되는 연출(ease-in)
        private IEnumerator SuckIntoBag(Transform target)
        {
            Vector3 startPosition = transform.position;
            Vector3 startScale = transform.localScale;
            float elapsed = 0f;

            while (elapsed < _suckInDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / _suckInDuration);
                float easedT = t * t;

                transform.position = Vector3.Lerp(startPosition, target.position, easedT);
                transform.localScale = Vector3.Lerp(startScale, Vector3.zero, easedT);
                yield return null;
            }

            Destroy(gameObject);
        }
    }
}
