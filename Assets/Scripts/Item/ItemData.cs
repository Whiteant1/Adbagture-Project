using UnityEngine;
using Adbagture.Player;

namespace Adbagture.Item
{
    public abstract class ItemData : ScriptableObject
    {
        [SerializeField] private Sprite _itemIcon;
        [SerializeField] private bool _isStackable = true;
        [SerializeField, Tooltip("아이템 슬롯에 마우스를 올렸을 때 툴팁에 표시될 이름(영어). 비워두면 에셋 파일 이름으로 대체됨")]
        private string _displayName;
        [SerializeField, TextArea, Tooltip("툴팁에 표시될 아이템 설명(영어). 비워두면 설명 없이 이름만 표시됨")]
        private string _description;

        public Sprite ItemIcon => _itemIcon;
        public bool IsStackable => _isStackable;
        public string DisplayName => string.IsNullOrEmpty(_displayName) ? name : _displayName;
        public string Description => _description;

        // 앞주머니 단축키로 사용했을 때의 동작. 기본은 로그만 남기고 실제 효과는 없음, 아이템별로 오버라이드해서 구현
        public virtual void Use(PlayerController player)
        {
            Debug.Log($"{name} 아이템을 사용함");
        }
    }
}
