using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Adbagture.UI
{
    // 상태이상 아이콘 슬롯 하나. 아이콘 + 남은 시간(초) 텍스트만 표시하는 순수 뷰
    public class StatusEffectIconUI : MonoBehaviour
    {
        [SerializeField] private Image _iconImage;
        [SerializeField] private TextMeshProUGUI _remainingTimeText;

        public void SetIcon(Sprite icon)
        {
            _iconImage.sprite = icon;
        }

        public void SetRemainingTime(float seconds)
        {
            _remainingTimeText.text = Mathf.CeilToInt(seconds).ToString();
        }
    }
}
