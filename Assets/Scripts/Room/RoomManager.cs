using Adbagture.Common;

namespace Adbagture.Room
{
    public class RoomManager : Singleton<RoomManager>
    {
        private RoomController _currentRoom;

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
        }
    }
}
