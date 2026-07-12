using UnityEngine;
using Adbagture.Player;

namespace Adbagture.Room
{
    [RequireComponent(typeof(Collider2D))]
    public class Staircase : MonoBehaviour
    {
        private bool _isTriggered;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (_isTriggered)
            {
                return;
            }

            if (!other.TryGetComponent<PlayerController>(out _))
            {
                return;
            }

            // 다음 던전 생성이 시작되는 순간 이 오브젝트를 포함한 이전 던전 전체가 파괴되므로,
            // 같은 프레임 안에 중복 트리거되는 것만 막으면 충분함(재사용 대비 리셋 불필요).
            _isTriggered = true;
            DungeonGenerator.Instance.GenerateNextDungeon();
        }
    }
}
