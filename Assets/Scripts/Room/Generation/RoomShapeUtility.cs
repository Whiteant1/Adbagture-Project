using System.Collections.Generic;
using System.Linq;

namespace Adbagture.Room.Generation
{
    // RoomNode.Connections(절대 방향 집합)를 RoomShape 카테고리 + 그 카테고리의 기준(North 시작) 프리팹을
    // 몇 도 회전해야 실제 연결과 일치하는지로 변환하는 순수 C# 유틸.
    public static class RoomShapeUtility
    {
        private static readonly Direction[] DeadEndBase = { Direction.North };
        private static readonly Direction[] StraightBase = { Direction.North, Direction.South };
        private static readonly Direction[] CornerBase = { Direction.North, Direction.East };
        private static readonly Direction[] TJunctionBase = { Direction.North, Direction.East, Direction.South };
        private static readonly Direction[] CrossBase = { Direction.North, Direction.East, Direction.South, Direction.West };

        public static bool TryClassify(IReadOnlyCollection<Direction> connections, out RoomShape shape, out int rotationDegrees)
        {
            Direction[] baseDirections = GetBaseDirections(connections);

            if (baseDirections != null)
            {
                for (int step = 0; step < 4; step++)
                {
                    if (RotatedSetEquals(baseDirections, step, connections))
                    {
                        shape = GetShapeForBase(baseDirections);
                        rotationDegrees = step * 90;
                        return true;
                    }
                }
            }

            shape = default;
            rotationDegrees = 0;
            return false;
        }

        private static Direction[] GetBaseDirections(IReadOnlyCollection<Direction> connections)
        {
            switch (connections.Count)
            {
                case 1: return DeadEndBase;
                case 2: return IsOppositePair(connections) ? StraightBase : CornerBase;
                case 3: return TJunctionBase;
                case 4: return CrossBase;
                default: return null;
            }
        }

        private static bool IsOppositePair(IReadOnlyCollection<Direction> connections)
        {
            using (IEnumerator<Direction> enumerator = connections.GetEnumerator())
            {
                enumerator.MoveNext();
                Direction first = enumerator.Current;
                enumerator.MoveNext();
                Direction second = enumerator.Current;
                return first.Opposite() == second;
            }
        }

        private static bool RotatedSetEquals(Direction[] baseDirections, int steps, IReadOnlyCollection<Direction> connections)
        {
            foreach (Direction direction in baseDirections)
            {
                if (!connections.Contains(RotateClockwise(direction, steps)))
                {
                    return false;
                }
            }

            return true;
        }

        private static Direction RotateClockwise(Direction direction, int steps)
        {
            return (Direction)(((int)direction + steps) % 4);
        }

        private static RoomShape GetShapeForBase(Direction[] baseDirections)
        {
            if (baseDirections == StraightBase) return RoomShape.Straight;
            if (baseDirections == CornerBase) return RoomShape.Corner;
            if (baseDirections == TJunctionBase) return RoomShape.TJunction;
            if (baseDirections == CrossBase) return RoomShape.Cross;
            return RoomShape.DeadEnd;
        }
    }
}
