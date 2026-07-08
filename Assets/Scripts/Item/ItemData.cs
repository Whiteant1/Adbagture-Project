using UnityEngine;

namespace Adbagture.Item
{
    public abstract class ItemData : ScriptableObject
    {
        [SerializeField] private Sprite _itemIcon;
        [SerializeField] private bool _isStackable = true;

        public Sprite ItemIcon => _itemIcon;
        public bool IsStackable => _isStackable;
    }
}
