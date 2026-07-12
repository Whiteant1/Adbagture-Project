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
        private static readonly Direction[] TJunctionBase = { Direction.North, Direction.West, Direction.East };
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
                if (!connections.Contains(RotateForPositiveZRotation(direction, steps)))
                {
                    return false;
                }
            }

            return true;
        }

        // Direction은 North->East->South->West 순(화면 기준 시계 방향)으로 정의돼 있지만,
        // DungeonGenerator가 실제로 적용하는 Quaternion.Euler(0,0,steps*90)는 Unity에서 양수 Z 회전이라
        // 화면 기준 반시계 방향으로 돈다. 그래서 물리적으로 steps*90도만큼 회전했을 때 어떤 방향이 되는지 구하려면
        // enum 인덱스를 더하는 게 아니라 빼야 한다(반대로 하면 셰이프 판정 자체는 통과하지만 실제 배치 각도가 어긋남).
        private static Direction RotateForPositiveZRotation(Direction direction, int steps)
        {
            return (Direction)(((int)direction - steps % 4 + 4) % 4);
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
