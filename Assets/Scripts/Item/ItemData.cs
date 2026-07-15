using UnityEngine;
using Adbagture.Player;

namespace Adbagture.Item
{
    public abstract class ItemData : ScriptableObject
    {
        [SerializeField] private Sprite _itemIcon;
        [SerializeField] private bool _isStackable = true;

        public Sprite ItemIcon => _itemIcon;
        public bool IsStackable => _isStackable;

        // 앞주머니 단축키로 사용했을 때의 동작. 기본은 로그만 남기고 실제 효과는 없음, 아이템별로 오버라이드해서 구현
        public virtual void Use(PlayerController player)
        {
            Debug.Log($"{name} 아이템을 사용함");
        }
    }
}
