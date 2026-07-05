using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Adbagture.UI
{
    public class InventoryUI : MonoBehaviour
    {
        [SerializeField] private InputActionReference _toggleAction;
        [SerializeField] private RectTransform _panelRectTransform;
        [SerializeField] private float _slideDuration = 0.25f;
        [SerializeField] private AnimationCurve _slideCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
        [SerializeField] private float _closedPeekHeight = 200f;

        private Vector2 _shownAnchoredPosition;
        private Vector2 _hiddenAnchoredPosition;
        private Coroutine _slideCoroutine;
        private bool _isOpen;

        private void Awake()
        {
            // 인스펙터에서 배치한 위치를 '열렸을 때' 위치로 간주하고, 패널 높이에서 _closedPeekHeight만큼 남긴 위치를 '닫힘' 위치로 계산
            // (완전히 숨기지 않고 맨 윗줄 슬롯이 살짝 보이도록 하기 위함)
            _shownAnchoredPosition = _panelRectTransform.anchoredPosition;
            float peekHeight = Mathf.Clamp(_closedPeekHeight, 0f, _panelRectTransform.rect.height);
            _hiddenAnchoredPosition = _shownAnchoredPosition + Vector2.down * (_panelRectTransform.rect.height - peekHeight);
            _panelRectTransform.anchoredPosition = _hiddenAnchoredPosition;
        }

        private void OnEnable()
        {
            _toggleAction.action.Enable();
            _toggleAction.action.performed += OnTogglePerformed;
        }

        private void OnDisable()
        {
            _toggleAction.action.performed -= OnTogglePerformed;
            _toggleAction.action.Disable();
        }

        private void OnTogglePerformed(InputAction.CallbackContext context)
        {
            _isOpen = !_isOpen;

            if (_slideCoroutine != null)
            {
                StopCoroutine(_slideCoroutine);
            }

            Vector2 targetPosition = _isOpen ? _shownAnchoredPosition : _hiddenAnchoredPosition;
            _slideCoroutine = StartCoroutine(SlideTo(targetPosition));
        }

        // 인벤토리를 열어둔 채로 게임을 일시정지하는 연출을 대비해 Time.unscaledDeltaTime으로 애니메이션 진행
        private IEnumerator SlideTo(Vector2 targetPosition)
        {
            Vector2 startPosition = _panelRectTransform.anchoredPosition;
            float elapsed = 0f;

            while (elapsed < _slideDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = _slideCurve.Evaluate(Mathf.Clamp01(elapsed / _slideDuration));
                _panelRectTransform.anchoredPosition = Vector2.LerpUnclamped(startPosition, targetPosition, t);
                yield return null;
            }

            _panelRectTransform.anchoredPosition = targetPosition;
        }
    }
}
