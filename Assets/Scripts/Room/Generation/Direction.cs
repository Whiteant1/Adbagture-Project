using UnityEngine;

namespace Adbagture.Room.Generation
{
    public enum Direction
    {
        North,
        East,
        South,
        West
    }

    public static class DirectionUtility
    {
        // 문/통로 연결 판정 시 반대편 셀에서 자신을 가리키는 방향을 구하기 위해 사용
        public static Direction Opposite(this Direction direction)
        {
            switch (direction)
            {
                case Direction.North: return Direction.South;
                case Direction.East: return Direction.West;
                case Direction.South: return Direction.North;
                case Direction.West: return Direction.East;
                default: return direction;
            }
        }

        public static Vector2Int ToVector2Int(this Direction direction)
        {
            switch (direction)
            {
                case Direction.North: return new Vector2Int(0, 1);
                case Direction.East: return new Vector2Int(1, 0);
                case Direction.South: return new Vector2Int(0, -1);
                case Direction.West: return new Vector2Int(-1, 0);
                default: return Vector2Int.zero;
            }
        }
    }
}
