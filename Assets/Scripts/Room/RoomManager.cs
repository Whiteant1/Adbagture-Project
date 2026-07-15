using System;
using Adbagture.Common;

namespace Adbagture.Room
{
    public class RoomManager : Singleton<RoomManager>
    {
        private RoomController _currentRoom;

        // 방 클리어 시점에 발생 — "다음 방 한정" 아이템 버프의 만료 트리거로 사용(PlayerCombatStats 참고)
        public event Action OnRoomCleared;

        // 현재 진행 중인 방이 없을 때만 시작을 허가 (전투방 동시 진행 방지)
        public bool TryStartRoom(RoomController room)
        {
            if (_currentRoom != null)
            {
                return false;
            }

            _currentRoom = room;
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
