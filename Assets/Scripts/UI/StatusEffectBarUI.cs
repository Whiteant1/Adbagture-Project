using System;
using System.Collections.Generic;
using UnityEngine;
using Adbagture.Player;

namespace Adbagture.UI
{
    // 인벤토리 패널 위쪽에 고정 배치되어 Player의 활성 상태이상(디버프)과 "다음 방 한정" 아이템 버프를
    // 같은 아이콘 영역(_iconParent)에 함께 표시. HealthBarUI와 동일하게 매 프레임 폴링 방식으로 갱신
    // (이벤트 구독 없음) - 종류가 소수로 고정돼 있어 폴링으로도 비용 부담이 없음.
    public class StatusEffectBarUI : MonoBehaviour
    {
        [Serializable]
        private struct IconEntry
        {
            public StatusEffectType Type;
            public Sprite Icon;
            public string DisplayName;
            [TextArea] public string Description;
        }

        [Serializable]
        private struct BuffIconEntry
        {
            public BuffType Type;
            public Sprite Icon;
            public string DisplayName;
            [TextArea] public string Description;
        }

        [Serializable]
        private struct ShieldIconEntry
        {
            public Sprite Icon;
            public string DisplayName;
            [TextArea] public string Description;
        }

        [SerializeField] private PlayerStatusEffects _statusEffects;
        [SerializeField] private PlayerCombatStats _combatStats;
        [SerializeField] private PlayerItemBuffs _itemBuffs;
        [SerializeField] private PlayerHealth _playerHealth;
        [SerializeField] private StatusEffectIconUI _iconPrefab;
        [SerializeField] private Transform _iconParent;
        [SerializeField] private IconEntry[] _iconEntries;
        [SerializeField, Tooltip("영구 스택형 버프(분필/가위/책)도 디버프와 같은 영역에 아이콘으로 표시 - 여러 번 먹을수록 누적 횟수(x2, x3...)가 함께 표시됨")]
        private BuffIconEntry[] _buffIconEntries;
        [SerializeField, Tooltip("지속시간이 있는 아이템 버프(축구공/시계)도 디버프와 같은 영역에 카운트다운과 함께 아이콘으로 표시")]
        private BuffIconEntry[] _timedBuffIconEntries;
        [SerializeField, Tooltip("지우개(무효화 보호막)가 활성화되어 있는 동안 표시할 아이콘 - 피격 1회로 소모되므로 카운트다운 없음")]
        private ShieldIconEntry _shieldIconEntry;

        private readonly Dictionary<StatusEffectType, StatusEffectIconUI> _activeIcons = new Dictionary<StatusEffectType, StatusEffectIconUI>();
        private readonly Dictionary<BuffType, StatusEffectIconUI> _activeBuffIcons = new Dictionary<BuffType, StatusEffectIconUI>();
        private readonly Dictionary<BuffType, StatusEffectIconUI> _activeTimedBuffIcons = new Dictionary<BuffType, StatusEffectIconUI>();
        private StatusEffectIconUI _activeShieldIcon;

        private void Update()
        {
            foreach (IconEntry entry in _iconEntries)
            {
                float remaining = _statusEffects.GetRemainingDuration(entry.Type);

                if (remaining > 0f)
                {
                    if (!_activeIcons.TryGetValue(entry.Type, out StatusEffectIconUI icon))
                    {
                        // 캐싱을 가장 먼저 해야 함 - 이후 Set* 호출 중 하나가 예외를 던지면(예: 인스펙터에
                        // 아직 연결 안 된 필드) 캐싱 전에 멈춰서 다음 프레임에 또 Instantiate가 반복 실행되며
                        // 아이콘이 무한정 복제되는 문제가 있었음.
                        icon = Instantiate(_iconPrefab, _iconParent);
                        _activeIcons[entry.Type] = icon;
                        icon.SetIcon(entry.Icon);
                        icon.SetTooltip(entry.DisplayName, entry.Description);
                        icon.HideStackCount();
                    }

                    icon.SetRemainingTime(remaining);
                }
                else if (_activeIcons.TryGetValue(entry.Type, out StatusEffectIconUI icon))
                {
                    Destroy(icon.gameObject);
                    _activeIcons.Remove(entry.Type);
                }
            }

            foreach (BuffIconEntry entry in _buffIconEntries)
            {
                // 분필/가위/책은 초 단위 카운트다운이 없는 영구 버프지만, 여러 번 먹을수록 계속 누적되는
                // 스택형이라 켜짐/꺼짐(bool) 대신 누적 횟수(스택 카운트)로 아이콘 표시 여부를 판단.
                int stackCount = GetPermanentBuffStackCount(entry.Type);

                if (stackCount > 0)
                {
                    if (!_activeBuffIcons.TryGetValue(entry.Type, out StatusEffectIconUI icon))
                    {
                        icon = Instantiate(_iconPrefab, _iconParent);
                        _activeBuffIcons[entry.Type] = icon;
                        icon.SetIcon(entry.Icon);
                        icon.SetTooltip(entry.DisplayName, entry.Description);
                        icon.HideRemainingTime();
                    }

                    icon.SetStackCount(stackCount);
                }
                else if (_activeBuffIcons.TryGetValue(entry.Type, out StatusEffectIconUI icon))
                {
                    Destroy(icon.gameObject);
                    _activeBuffIcons.Remove(entry.Type);
                }
            }

            foreach (BuffIconEntry entry in _timedBuffIconEntries)
            {
                // 축구공/시계는 실제 초 단위로 풀리는 지속시간 버프이므로 디버프와 동일하게 카운트다운 표시.
                float remaining = _itemBuffs.GetRemainingDuration(entry.Type);

                if (remaining > 0f)
                {
                    if (!_activeTimedBuffIcons.TryGetValue(entry.Type, out StatusEffectIconUI icon))
                    {
                        icon = Instantiate(_iconPrefab, _iconParent);
                        _activeTimedBuffIcons[entry.Type] = icon;
                        icon.SetIcon(entry.Icon);
                        icon.SetTooltip(entry.DisplayName, entry.Description);
                        icon.HideStackCount();
                    }

                    icon.SetRemainingTime(remaining);
                }
                else if (_activeTimedBuffIcons.TryGetValue(entry.Type, out StatusEffectIconUI icon))
                {
                    Destroy(icon.gameObject);
                    _activeTimedBuffIcons.Remove(entry.Type);
                }
            }

            // 보호막은 지속시간이 아니라 "피격 1회로 소모"되는 방식이라 버프 아이콘과 동일하게 bool로만 판단.
            if (_playerHealth.HasShield)
            {
                if (_activeShieldIcon == null)
                {
                    _activeShieldIcon = Instantiate(_iconPrefab, _iconParent);
                    _activeShieldIcon.SetIcon(_shieldIconEntry.Icon);
                    _activeShieldIcon.SetTooltip(_shieldIconEntry.DisplayName, _shieldIconEntry.Description);
                    _activeShieldIcon.HideRemainingTime();
                    _activeShieldIcon.HideStackCount();
                }
            }
            else if (_activeShieldIcon != null)
            {
                Destroy(_activeShieldIcon.gameObject);
                _activeShieldIcon = null;
            }
        }

        // 영구 스택형 버프의 누적 횟수 조회. MaxHealth는 PlayerCombatStats가 아니라 PlayerHealth가
        // 관리하는 값이라 여기서 소스를 분기함.
        private int GetPermanentBuffStackCount(BuffType type)
        {
            if (type == BuffType.MaxHealth)
            {
                return _playerHealth.MaxHealthBuffStackCount;
            }

            return _combatStats.GetBuffStackCount(type);
        }
    }
}
