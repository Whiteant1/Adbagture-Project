using UnityEngine;
using UnityEngine.UI;
using Adbagture.Player;

namespace Adbagture.UI
{
    // 화면 좌상단에 고정 배치되는 Player 전용 체력바. HealthBarUI(World Space, 몬스터용)와 달리
    // 타겟 위치를 따라다니지 않고 Screen Space 캔버스에 배치된 자리에 고정, StatusEffectBarUI와
    // 동일하게 매 프레임 폴링 방식으로 fillAmount만 갱신.
    public class PlayerHealthBarUI : MonoBehaviour
    {
        [SerializeField] private PlayerHealth _playerHealth;
        [SerializeField] private Image _fillImage;

        private void Update()
        {
            _fillImage.fillAmount = _playerHealth.CurrentHealth / _playerHealth.MaxHealth;
        }
    }
}
