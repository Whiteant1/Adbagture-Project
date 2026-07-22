using System;
using System.Collections.Generic;
using UnityEngine;

namespace Adbagture.Room.Generation
{
    // 씬/프리팹과 무관한 순수 C# 던전 레이아웃 생성 알고리즘.
    // 아이작 스타일로 Boss -> Tent 특수 방을 먼저 배치(막다른 방으로 고정)한 뒤,
    // 남은 목표 개수만큼 일반 방으로 그래프를 확장해 채운다.
    public static class RoomGraphGenerator
    {
        private const int MaxAttempts = 50;
        private static readonly Direction[] AllDirections =
        {
            Direction.North, Direction.East, Direction.South, Direction.West
        };

        public static Dictionary<Vector2Int, RoomNode> Generate(RoomGenerationSettings settings)
        {
            int baseSeed = settings.Seed != 0 ? settings.Seed : Environment.TickCount;

            for (int attempt = 0; attempt < MaxAttempts; attempt++)
            {
                System.Random random = new System.Random(baseSeed + attempt);

                if (TryGenerate(settings, random, out Dictionary<Vector2Int, RoomNode> graph))
                {
                    return graph;
                }
            }

            throw new InvalidOperationException("방 그래프 생성에 실패했습니다. RoomGenerationSettings 값(그리드 크기 대비 목표 방 개수)을 확인하세요.");
        }

        private static bool TryGenerate(RoomGenerationSettings settings, System.Random random, out Dictionary<Vector2Int, RoomNode> graph)
        {
            graph = new Dictionary<Vector2Int, RoomNode>();

            Vector2Int startPosition = Vector2Int.zero;
            graph[startPosition] = new RoomNode(startPosition, RoomType.Start);

            if (!TryPlaceSpecialRoom(graph, settings, random, RoomType.Boss))
            {
                return false;
            }

            // TryPlaceSpecialRoom은 branchOrigins에서 이미 배치된 Boss/Tent 칸을 제외하므로,
            // 여러 번 호출해도 각 Tent가 서로 다른 막다른 경로로 배치됨.
            for (int i = 0; i < settings.TentRoomCount; i++)
            {
                if (!TryPlaceSpecialRoom(graph, settings, random, RoomType.Tent))
                {
                    return false;
                }
            }

            return TryFillNormalRooms(graph, settings, random);
        }

        // 이미 배치된 셀(단, 다른 특수 방은 분기점에서 제외) 중 하나에서 시작해 랜덤 워크로 경로를 만들고,
        // 경로의 마지막 칸만 특수 타입으로 확정한다. 중간 경유 칸은 일반 방으로 등록되어 이후에도 통로 역할을 한다.
        private static bool TryPlaceSpecialRoom(Dictionary<Vector2Int, RoomNode> graph, RoomGenerationSettings settings, System.Random random, RoomType specialType)
        {
            List<Vector2Int> branchOrigins = new List<Vector2Int>();

            foreach (KeyValuePair<Vector2Int, RoomNode> entry in graph)
            {
                if (entry.Value.Type != RoomType.Boss && entry.Value.Type != RoomType.Tent)
                {
                    branchOrigins.Add(entry.Key);
                }
            }

            Vector2Int branchOrigin = branchOrigins[random.Next(branchOrigins.Count)];
            Vector2Int current = branchOrigin;
            int maxSteps = Mathf.Max(settings.MinSpecialRoomDistance, settings.GridRadius * 2);

            List<(Vector2Int position, Direction fromDirection)> path = new List<(Vector2Int, Direction)>();

            while (path.Count < maxSteps)
            {
                List<Direction> candidates = new List<Direction>(AllDirections);
                Shuffle(candidates, random);

                bool moved = false;

                foreach (Direction direction in candidates)
                {
                    Vector2Int next = current + direction.ToVector2Int();

                    if (!InBounds(next, settings.GridRadius) || graph.ContainsKey(next) || PathContains(path, next))
                    {
                        continue;
                    }

                    path.Add((next, direction));
                    current = next;
                    moved = true;
                    break;
                }

                if (!moved)
                {
                    break;
                }
            }

            if (path.Count < settings.MinSpecialRoomDistance)
            {
                return false;
            }

            Vector2Int previous = branchOrigin;

            for (int i = 0; i < path.Count; i++)
            {
                Vector2Int position = path[i].position;
                Direction direction = path[i].fromDirection;
                RoomType type = i == path.Count - 1 ? specialType : RoomType.Normal;

                graph[position] = new RoomNode(position, type);
                ConnectCells(graph, previous, position, direction);
                previous = position;
            }

            return true;
        }

        // Boss/Tent가 아닌 이미 배치된 방 중 빈 인접 셀이 있는 곳을 무작위로 골라 일반 방을 하나씩 붙여나간다.
        private static bool TryFillNormalRooms(Dictionary<Vector2Int, RoomNode> graph, RoomGenerationSettings settings, System.Random random)
        {
            int guardIterations = settings.TargetRoomCount * 20;

            while (graph.Count < settings.TargetRoomCount && guardIterations-- > 0)
            {
                List<Vector2Int> expandableCells = new List<Vector2Int>();

                foreach (KeyValuePair<Vector2Int, RoomNode> entry in graph)
                {
                    if (entry.Value.Type == RoomType.Boss || entry.Value.Type == RoomType.Tent)
                    {
                        continue;
                    }

                    if (HasEmptyNeighbor(graph, entry.Key, settings.GridRadius))
                    {
                        expandableCells.Add(entry.Key);
                    }
                }

                if (expandableCells.Count == 0)
                {
                    return false;
                }

                Vector2Int source = expandableCells[random.Next(expandableCells.Count)];
                List<Direction> openDirections = new List<Direction>();

                foreach (Direction direction in AllDirections)
                {
                    Vector2Int next = source + direction.ToVector2Int();

                    if (InBounds(next, settings.GridRadius) && !graph.ContainsKey(next))
                    {
                        openDirections.Add(direction);
                    }
                }

                Direction chosenDirection = openDirections[random.Next(openDirections.Count)];
                Vector2Int newPosition = source + chosenDirection.ToVector2Int();

                graph[newPosition] = new RoomNode(newPosition, RoomType.Normal);
                ConnectCells(graph, source, newPosition, chosenDirection);
            }

            return graph.Count >= settings.TargetRoomCount;
        }

        private static bool HasEmptyNeighbor(Dictionary<Vector2Int, RoomNode> graph, Vector2Int position, int gridRadius)
        {
            foreach (Direction direction in AllDirections)
            {
                Vector2Int next = position + direction.ToVector2Int();

                if (InBounds(next, gridRadius) && !graph.ContainsKey(next))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool PathContains(List<(Vector2Int position, Direction fromDirection)> path, Vector2Int position)
        {
            foreach ((Vector2Int pathPosition, Direction _) in path)
            {
                if (pathPosition == position)
                {
                    return true;
                }
            }

            return false;
        }

        private static void ConnectCells(Dictionary<Vector2Int, RoomNode> graph, Vector2Int a, Vector2Int b, Direction directionAToB)
        {
            graph[a].Connect(directionAToB);
            graph[b].Connect(directionAToB.Opposite());
        }

        private static bool InBounds(Vector2Int position, int gridRadius)
        {
            return Mathf.Abs(position.x) <= gridRadius && Mathf.Abs(position.y) <= gridRadius;
        }

        private static void Shuffle<T>(List<T> list, System.Random random)
        {
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);
                (list[i], list[j]) = (list[j], list[i]);
            }
        }
    }
}
