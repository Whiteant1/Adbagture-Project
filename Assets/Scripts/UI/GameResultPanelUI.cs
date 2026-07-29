using System.Collections;
using TMPro;
using UnityEngine;

namespace Adbagture.UI
{
    // 게임 클리어/게임 오버 공용 결과 패널 - 두 상황 모두 같은 패널을 재사용하고 제목 텍스트만 바꿔서 표시함.
    // 인스펙터에 배치한 위치를 최종 정지 위치로 간주하고, Show() 호출 시 그 위쪽(_dropDistance만큼)에서
    // 아래로 미끄러져 내려오는 연출만 재생(CompartmentUI와 달리 입력 토글 없이 코드에서 직접 호출).
    public class GameResultPanelUI : MonoBehaviour
    {
        [SerializeField] private RectTransform _panelRectTransform;
        [SerializeField] private TextMeshProUGUI _titleText;
        [SerializeField] private float _dropDistance = 1080f;
        [SerializeField] private float _slideDuration = 0.35f;
        [SerializeField] private AnimationCurve _slideCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

        private Coroutine _slideCoroutine;

        public void Show(string title)
        {
            _titleText.text = title;
            gameObject.SetActive(true);

            // PauseController/DungeonGenerator의 게임 클리어 처리와 동일한 관례로 모든 게임플레이 정지
            Time.timeScale = 0f;

            Vector2 restPosition = _panelRectTransform.anchoredPosition;
            Vector2 startPosition = restPosition + Vector2.up * _dropDistance;

            if (_slideCoroutine != null)
            {
                StopCoroutine(_slideCoroutine);
            }

            _panelRectTransform.anchoredPosition = startPosition;
            _slideCoroutine = StartCoroutine(SlideTo(restPosition));
        }

        // Time.timeScale이 0으로 내려간 상태에서도 연출이 재생되도록 unscaledDeltaTime 사용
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
