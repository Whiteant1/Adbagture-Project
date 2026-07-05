using UnityEngine;
using UnityEngine.UI;

namespace Adbagture.UI
{
    public class InventorySlotUI : MonoBehaviour
    {
        [SerializeField] private Image _iconImage;

        public void SetIcon(Sprite icon)
        {
            _iconImage.sprite = icon;
            _iconImage.enabled = icon != null;
        }

        public void Clear()
        {
            SetIcon(null);
        }
    }
}
