using System;
using Adbagture.Common;

namespace Adbagture.Room
{
    public class RoomManager : Singleton<RoomManager>
    {
        private RoomController _currentRoom;

        // 방 클리어 시점에 발생 — "다음 방 한정" 아이템 버프의 만료 트리거로 사용(PlayerCombatStats 참고)
        public event Action OnRoomCleared;

        // 플레이어가 새로운 방에 처음 진입해 TryStartRoom이 성공한 시점에 발생 — 찢어짐(Torn) 상태이상이
        // "방 이동마다 아이템 분실"을 판정하는 트리거로 사용(PlayerStatusEffects 참고). 이미 클리어/진행
        // 중인 방을 다시 밟는 경우(RoomController.OnTriggerEnter2D의 _isActive/_isCleared 가드)는
        // TryStartRoom 자체가 호출되지 않으므로 여기서도 재발행되지 않음 - "새 방 최초 진입"만 카운트됨.
        public event Action OnRoomEntered;

        // 현재 진행 중인 방이 없을 때만 시작을 허가 (전투방 동시 진행 방지)
        public bool TryStartRoom(RoomController room)
        {
            if (_currentRoom != null)
            {
                return false;
            }

            _currentRoom = room;
            OnRoomEntered?.Invoke();
            return true;
        }

        public void NotifyRoomCleared(RoomController room)
        {
            if (_currentRoom == room)
            {
                _currentRoom = null;
            }

            OnRoomCleared?.Invoke();
        }
    }
}
