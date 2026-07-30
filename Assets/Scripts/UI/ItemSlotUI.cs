using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using Adbagture.Item;

namespace Adbagture.UI
{
    public class ItemSlotUI : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IDropHandler, IPointerEnterHandler, IPointerMoveHandler, IPointerExitHandler
    {
        [SerializeField] private Image _iconImage;
        [SerializeField] private TextMeshProUGUI _countText;
        [SerializeField, Tooltip("쿨타임형 아이템(축구공/시계/지우개) 사용 시 아이콘 위에 방사형으로 어둡게 덮이는 오버레이 - Image Type: Filled/Radial 360/Clockwise 설정 필요")]
        private Image _cooldownOverlayImage;
        [SerializeField, Tooltip("지퍼 엉킴(ZipperTangle) 상태이상으로 이 슬롯이 잠겼을 때 표시할 오버레이(Simple Image, 항상 완전히 덮음) - CooldownOverlay와 별개 필드")]
        private Image _lockedOverlayImage;

        private IItemContainer _container;
        private int _index;
        private Image _dragGhost;
        private ItemData _currentItem;
        private bool _droppedOnValidSlot;

        public void SetItem(ItemData item, int count)
        {
            bool hasItem = item != null && item.ItemIcon != null && count > 0;

            _currentItem = hasItem ? item : null;

            _iconImage.sprite = hasItem ? item.ItemIcon : null;
            _iconImage.enabled = hasItem;
            _countText.text = hasItem ? count.ToString() : string.Empty;
            _countText.enabled = hasItem;

            if (!hasItem && _cooldownOverlayImage != null)
            {
                _cooldownOverlayImage.enabled = false;
            }
        }

        public void Clear()
        {
            SetItem(null, 0);
        }

        // Grid UI(Refresh)가 컨테이너의 IsSlotLocked(index)를 폴링해 매번 호출 - 잠긴 슬롯은 오버레이로
        // 완전히 덮어 시각적으로 "사용 불가"임을 표시(내용물이 있어도 가려짐).
        public void SetLocked(bool locked)
        {
            if (_lockedOverlayImage != null)
            {
                _lockedOverlayImage.enabled = locked;
            }
        }

        // 쿨타임형 아이템은 슬롯이 바뀌지 않는 프레임에도 매 프레임 남은 쿨타임이 줄어들어야 하므로
        // OnFrontPocketChanged/OnCompartmentChanged 이벤트 폴링(Refresh)과 별개로 직접 매 프레임 갱신.
        private void Update()
        {
            if (_currentItem == null || _cooldownOverlayImage == null)
            {
                return;
            }

            float duration = _currentItem.GetCooldownDuration();
            float remaining = duration > 0f ? _currentItem.GetCooldownRemaining() : 0f;

            _cooldownOverlayImage.enabled = remaining > 0f;

            if (remaining > 0f)
            {
                _cooldownOverlayImage.fillAmount = remaining / duration;
            }
        }

        // Grid UI가 슬롯을 생성할 때 자신이 어느 컨테이너의 몇 번째 칸인지 주입
        public void Init(IItemContainer container, int index)
        {
            _container = container;
            _index = index;
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            if (_container == null || _container.Stacks[_index] == null || _container.IsSlotLocked(_index))
            {
                return;
            }

            ItemTooltipUI.Instance?.Hide();
            _droppedOnValidSlot = false;

            Canvas canvas = GetComponentInParent<Canvas>();
            GameObject ghostObject = new GameObject("DragGhost", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            ghostObject.transform.SetParent(canvas.transform, false);
            ghostObject.transform.SetAsLastSibling();

            _dragGhost = ghostObject.GetComponent<Image>();
            _dragGhost.sprite = _iconImage.sprite;
            _dragGhost.raycastTarget = false;
            _dragGhost.preserveAspect = true;
            _dragGhost.rectTransform.sizeDelta = _iconImage.rectTransform.sizeDelta;

            UpdateGhostPosition(eventData);
            _iconImage.color = new Color(1f, 1f, 1f, 0.4f);
        }

        public void OnDrag(PointerEventData eventData)
        {
            UpdateGhostPosition(eventData);
        }

        // 인벤토리 슬롯이 아닌 곳(다른 UI 위, 또는 캔버스 바깥의 게임 화면)에 드롭하면 OnDrop을 받는
        // IDropHandler가 아예 없어 _droppedOnValidSlot이 계속 false로 남음 - 이 경우 아이템을 버림(슬롯 비움).
        // Unity EventSystem은 포인터를 뗄 때 대상의 OnDrop을 드래그 주체의 OnEndDrag보다 항상 먼저 호출하므로
        // 이 시점엔 OnDrop 처리가 끝나 있음이 보장됨.
        public void OnEndDrag(PointerEventData eventData)
        {
            if (_dragGhost != null)
            {
                Destroy(_dragGhost.gameObject);
                _dragGhost = null;
            }

            _iconImage.color = Color.white;

            if (!_droppedOnValidSlot && _container != null && _container.Stacks[_index] != null)
            {
                _container.SetSlot(_index, null);
            }
        }

        public void OnDrop(PointerEventData eventData)
        {
            if (_container == null || eventData.pointerDrag == null)
            {
                return;
            }

            if (!eventData.pointerDrag.TryGetComponent(out ItemSlotUI source))
            {
                return;
            }

            if (source._container == null)
            {
                return;
            }

            ItemStack sourceStack = source._container.Stacks[source._index];
            if (sourceStack == null)
            {
                return;
            }

            // 슬롯 위로 드롭된 것 자체는 유효한 처리이므로(자기 자신에게 드롭한 경우, 대상이 잠긴 경우
            // 포함) 버리지 않음 - 잠긴 슬롯 위에 놓았다고 원래 슬롯의 아이템을 잃으면 안 되므로.
            source._droppedOnValidSlot = true;

            if (_container.IsSlotLocked(_index))
            {
                return;
            }

            if (source._container == _container && source._index == _index)
            {
                return;
            }

            ItemStack targetStack = _container.Stacks[_index];

            source._container.SetSlot(source._index, targetStack);
            _container.SetSlot(_index, sourceStack);
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            ShowTooltip(eventData);
        }

        public void OnPointerMove(PointerEventData eventData)
        {
            ShowTooltip(eventData);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            ItemTooltipUI.Instance?.Hide();
        }

        private void ShowTooltip(PointerEventData eventData)
        {
            if (ItemTooltipUI.Instance == null)
            {
                return;
            }

            ItemStack stack = _container?.Stacks[_index];
            if (stack == null)
            {
                ItemTooltipUI.Instance.Hide();
                return;
            }

            ItemTooltipUI.Instance.Show(stack.Item.DisplayName, stack.Item.Description, eventData.position);
        }

        private void UpdateGhostPosition(PointerEventData eventData)
        {
            if (_dragGhost == null)
            {
                return;
            }

            RectTransform parentRect = (RectTransform)_dragGhost.transform.parent;
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(parentRect, eventData.position, eventData.pressEventCamera, out Vector2 localPoint))
            {
                _dragGhost.rectTransform.localPosition = localPoint;
            }
        }
    }
}
