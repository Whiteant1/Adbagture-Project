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
