using System;
using System.Collections.Generic;
using UnityEngine;
using Adbagture.Player;

namespace Adbagture.UI
{
    // 인벤토리 패널 위쪽에 고정 배치되어 Player의 활성 상태이상을 아이콘으로 표시.
    // HealthBarUI와 동일하게 매 프레임 폴링 방식으로 갱신(이벤트 구독 없음) - PlayerStatusEffects는
    // 상태이상 종류가 3개로 고정돼 있어 폴링으로도 비용 부담이 없음.
    public class StatusEffectBarUI : MonoBehaviour
    {
        [Serializable]
        private struct IconEntry
        {
            public StatusEffectType Type;
            public Sprite Icon;
        }

        [SerializeField] private PlayerStatusEffects _statusEffects;
        [SerializeField] private StatusEffectIconUI _iconPrefab;
        [SerializeField] private Transform _iconParent;
        [SerializeField] private IconEntry[] _iconEntries;

        private readonly Dictionary<StatusEffectType, StatusEffectIconUI> _activeIcons = new Dictionary<StatusEffectType, StatusEffectIconUI>();

        private void Update()
        {
            foreach (IconEntry entry in _iconEntries)
            {
                float remaining = _statusEffects.GetRemainingDuration(entry.Type);

                if (remaining > 0f)
                {
                    if (!_activeIcons.TryGetValue(entry.Type, out StatusEffectIconUI icon))
                    {
                        icon = Instantiate(_iconPrefab, _iconParent);
                        icon.SetIcon(entry.Icon);
                        _activeIcons[entry.Type] = icon;
                    }

                    icon.SetRemainingTime(remaining);
                }
                else if (_activeIcons.TryGetValue(entry.Type, out StatusEffectIconUI icon))
                {
                    Destroy(icon.gameObject);
                    _activeIcons.Remove(entry.Type);
                }
            }
        }
    }
}
