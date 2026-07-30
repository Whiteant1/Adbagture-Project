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

        private IItemContainer _container;
        private int _index;
        private Image _dragGhost;

        public void SetItem(Sprite icon, int count)
        {
            bool hasItem = icon != null && count > 0;

            _iconImage.sprite = icon;
            _iconImage.enabled = hasItem;
            _countText.text = hasItem ? count.ToString() : string.Empty;
            _countText.enabled = hasItem;
        }

        public void Clear()
        {
            SetItem(null, 0);
        }

        // Grid UI가 슬롯을 생성할 때 자신이 어느 컨테이너의 몇 번째 칸인지 주입
        public void Init(IItemContainer container, int index)
        {
            _container = container;
            _index = index;
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            if (_container == null || _container.Stacks[_index] == null)
            {
                return;
            }

            ItemTooltipUI.Instance?.Hide();

            Canvas canvas = GetComponentInParent<Canvas>();
            GameObject ghostObject = new GameObject("DragGhost", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            ghostObject.transform.SetParent(canvas.transform, false);
            ghostObject.transform.SetAsLastSibling();

            _dragGhost = ghostObject.GetComponent<Image>();
            _dragGhost.sprite = _iconImage.sprite;
            _dragGhost.raycastTarget = false;
            _dragGhost.rectTransform.sizeDelta = _iconImage.rectTransform.sizeDelta;

            UpdateGhostPosition(eventData);
            _iconImage.color = new Color(1f, 1f, 1f, 0.4f);
        }

        public void OnDrag(PointerEventData eventData)
        {
            UpdateGhostPosition(eventData);
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            if (_dragGhost != null)
            {
                Destroy(_dragGhost.gameObject);
                _dragGhost = null;
            }

            _iconImage.color = Color.white;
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
