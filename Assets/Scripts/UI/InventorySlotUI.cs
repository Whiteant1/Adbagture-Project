using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Adbagture.UI
{
    public class InventorySlotUI : MonoBehaviour
    {
        [SerializeField] private Image _iconImage;
        [SerializeField] private TextMeshProUGUI _countText;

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
    }
}
