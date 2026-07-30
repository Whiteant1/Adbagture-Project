using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

namespace Adbagture.UI
{
    // 상태이상/버프 아이콘 슬롯 하나. 아이콘 + 남은 시간(초) 텍스트를 표시하고,
    // 마우스를 올리면 ItemSlotUI와 동일한 방식으로 ItemTooltipUI에 이름/설명을 띄움.
    public class StatusEffectIconUI : MonoBehaviour, IPointerEnterHandler, IPointerMoveHandler, IPointerExitHandler
    {
        [SerializeField] private Image _iconImage;
        [SerializeField] private TextMeshProUGUI _remainingTimeText;
        [SerializeField] private TextMeshProUGUI _stackCountText;

        private string _displayName;
        private string _description;

        public void SetIcon(Sprite icon)
        {
            _iconImage.sprite = icon;
        }

        // StatusEffectBarUI가 아이콘을 생성한 직후 호출 - 호버 시 보여줄 이름/설명을 저장.
        public void SetTooltip(string displayName, string description)
        {
            _displayName = displayName;
            _description = description;
        }

        public void SetRemainingTime(float seconds)
        {
            _remainingTimeText.gameObject.SetActive(true);
            _remainingTimeText.text = Mathf.CeilToInt(seconds).ToString();
        }

        // "다음 방 한정" 버프처럼 초 단위 카운트다운이 없는 경우(방을 클리어해야 사라짐) 시간 텍스트를 숨김.
        public void HideRemainingTime()
        {
            _remainingTimeText.gameObject.SetActive(false);
        }

        // 분필/가위/책처럼 여러 번 먹을수록 계속 누적되는(스택형) 영구 버프의 누적 횟수 표시.
        // 1회 이하(아직 스택되지 않음)면 굳이 "x1"을 보여줄 필요가 없어 숨김.
        public void SetStackCount(int count)
        {
            bool show = count > 1;
            _stackCountText.gameObject.SetActive(show);

            if (show)
            {
                _stackCountText.text = $"x{count}";
            }
        }

        // 스택 카운트 개념이 없는 아이콘(디버프/시간제한 버프/보호막)에서 사용
        public void HideStackCount()
        {
            _stackCountText.gameObject.SetActive(false);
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
            if (ItemTooltipUI.Instance == null || string.IsNullOrEmpty(_displayName))
            {
                return;
            }

            ItemTooltipUI.Instance.Show(_displayName, _description, eventData.position);
        }
    }
}
