using UnityEngine;
using UnityEngine.UI;
using Adbagture.Player;

namespace Adbagture.UI
{
    // 화면 좌상단에 고정 배치되는 Player 전용 체력바. HealthBarUI(World Space, 몬스터용)와 달리
    // 타겟 위치를 따라다니지 않고 Screen Space 캔버스에 배치된 자리에 고정. CompartmentGridUI 등과 동일하게
    // 매 프레임 폴링 대신 PlayerHealth.OnHealthChanged 이벤트를 구독해 체력이 변할 때만 갱신.
    public class PlayerHealthBarUI : MonoBehaviour
    {
        [SerializeField] private PlayerHealth _playerHealth;
        [SerializeField] private Image _fillImage;

        private void OnEnable()
        {
            _playerHealth.OnHealthChanged += Refresh;
            Refresh();
        }

        private void OnDisable()
        {
            if (_playerHealth != null)
            {
                _playerHealth.OnHealthChanged -= Refresh;
            }
        }

        private void Refresh()
        {
            _fillImage.fillAmount = _playerHealth.CurrentHealth / _playerHealth.MaxHealth;
        }
    }
}
