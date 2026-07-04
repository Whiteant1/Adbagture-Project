using UnityEngine;

namespace Adbagture.Item
{
    public abstract class ItemData : ScriptableObject
    {
        [SerializeField] private Sprite _itemIcon;

        public Sprite ItemIcon => _itemIcon;
    }
}
