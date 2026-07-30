using UnityEngine;
using TMPro;
using Adbagture.Common;

namespace Adbagture.UI
{
    // 아이템 슬롯에 마우스를 올리면 이름/설명을 보여주는 전역 툴팁. 씬에 하나만 존재(Singleton).
    // CanvasGroup으로 표시/숨김을 제어(SetActive를 쓰면 비활성 상태에서 Singleton.Instance가
    // FindFirstObjectByType으로 찾지 못하므로 GameObject 자체는 항상 활성 상태로 유지).
    [RequireComponent(typeof(CanvasGroup))]
    public class ItemTooltipUI : Singleton<ItemTooltipUI>
    {
        [SerializeField] private TextMeshProUGUI _nameText;
        [SerializeField] private TextMeshProUGUI _descriptionText;
        [SerializeField, Tooltip("커서 기준 툴팁이 뜨는 오프셋(스크린 픽셀)")]
        private Vector2 _cursorOffset = new Vector2(20f, -20f);

        private CanvasGroup _canvasGroup;
        private RectTransform _rectTransform;
        private RectTransform _canvasRect;
        private Canvas _canvas;

        protected override void Awake()
        {
            base.Awake();
            _canvasGroup = GetComponent<CanvasGroup>();
            _rectTransform = (RectTransform)transform;
            _canvas = GetComponentInParent<Canvas>();
            _canvasRect = _canvas != null ? (RectTransform)_canvas.transform : (RectTransform)transform.parent;

            // 툴팁은 정보 표시 전용이라 마우스 클릭/호버 판정을 가로채면 안 됨(바로 아래 슬롯 위에 겹쳐 뜨므로).
            _canvasGroup.interactable = false;
            _canvasGroup.blocksRaycasts = false;
            Hide();
        }

        public void Show(string title, string description, Vector2 screenPosition)
        {
            _nameText.text = title;

            bool hasDescription = !string.IsNullOrEmpty(description);
            _descriptionText.text = description;
            _descriptionText.gameObject.SetActive(hasDescription);

            _canvasGroup.alpha = 1f;
            UpdatePosition(screenPosition);
        }

        public void UpdatePosition(Vector2 screenPosition)
        {
            Camera eventCamera = _canvas != null ? _canvas.worldCamera : null;

            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(_canvasRect, screenPosition + _cursorOffset, eventCamera, out Vector2 localPoint))
            {
                _rectTransform.localPosition = localPoint;
            }
        }

        public void Hide()
        {
            _canvasGroup.alpha = 0f;
        }
    }
}
