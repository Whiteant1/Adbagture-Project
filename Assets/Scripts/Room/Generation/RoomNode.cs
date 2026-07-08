using System.Collections.Generic;
using UnityEngine;

namespace Adbagture.Room.Generation
{
    // 그리드 상의 방 하나를 나타내는 순수 데이터 클래스 (Unity 씬 오브젝트와 무관, 생성 알고리즘 전용)
    public class RoomNode
    {
        private readonly HashSet<Direction> _connections = new HashSet<Direction>();

        public RoomNode(Vector2Int gridPosition, RoomType type)
        {
            GridPosition = gridPosition;
            Type = type;
        }

        public Vector2Int GridPosition { get; }
        public RoomType Type { get; }
        public IReadOnlyCollection<Direction> Connections => _connections;

        public void Connect(Direction direction)
        {
            _connections.Add(direction);
        }
    }
}
