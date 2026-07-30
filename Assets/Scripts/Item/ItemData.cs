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

        // 사용에 성공했을 때 슬롯에서 1개를 소비할지 여부. 기본은 소모형 아이템(물통/분필/책/가위)에 맞춰
        // true - 쿨타임으로 재사용을 제한하는 아이템(축구공/시계/지우개)은 소모되지 않고 계속 들고 있어야
        // 하므로 false로 오버라이드.
        public virtual bool IsConsumedOnUse => true;

        // 앞주머니 단축키로 사용했을 때의 동작. 반환값은 실제로 효과가 적용됐는지 여부 - 쿨타임 중이라
        // 발동에 실패한 경우 등은 false를 반환해야 FrontPocketManager.UseSlot이 아이템을 소비하지 않음.
        // 기본은 로그만 남기고 항상 성공(true) 처리, 아이템별로 오버라이드해서 실제 효과 구현.
        public virtual bool Use(PlayerController player)
        {
            Debug.Log($"{name} 아이템을 사용함");
            return true;
        }
    }
}
