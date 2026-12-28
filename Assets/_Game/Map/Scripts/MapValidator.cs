using System.Collections.Generic;
using UnityEngine;

/// <summary>글자 지도의 오류를 찾고 길 순서를 계산한다. 맵툴과 게임이 함께 쓴다.</summary>
public static class MapValidator
{
    private static readonly Vector2Int[] Directions =
    {
        Vector2Int.up, Vector2Int.right, Vector2Int.down, Vector2Int.left
    };

    public static MapValidationResult Validate(IReadOnlyList<string> rows)
    {
        var errors = new List<MapError>();
        var pathCells = new List<Vector2Int>();
        var waypointCells = new List<Vector2Int>();

        MapTileType[,] tiles = ReadTiles(rows, errors);
        if (tiles != null)
        {
            CheckTiles(tiles, errors, out Vector2Int start, out Vector2Int end, out bool hasEndpoints);
            if (hasEndpoints)
            {
                CheckPath(tiles, start, end, errors);
            }

            if (errors.Count == 0)
            {
                TracePath(tiles, start, pathCells);
                CollectWaypoints(pathCells, waypointCells);
            }
        }

        return new MapValidationResult(errors, pathCells, waypointCells);
    }

    // 모양이나 글자가 잘못되면 이후 검사를 할 수 없으므로 null을 돌려준다.
    private static MapTileType[,] ReadTiles(IReadOnlyList<string> rows, List<MapError> errors)
    {
        if (rows == null || rows.Count == 0 || string.IsNullOrEmpty(rows[0]))
        {
            errors.Add(new MapError("맵이 비어 있습니다."));
            return null;
        }

        int width = rows[0].Length;
        var tiles = new MapTileType[width, rows.Count];

        for (int y = 0; y < rows.Count; y++)
        {
            string row = rows[y] ?? string.Empty;
            if (row.Length != width)
            {
                errors.Add(new MapError($"{y + 1}번째 줄은 {row.Length}칸입니다. 첫 줄과 같은 {width}칸이어야 합니다."));
            }

            for (int x = 0; x < row.Length; x++)
            {
                if (!MapTile.TryParse(row[x], out MapTileType type))
                {
                    errors.Add(new MapError($"알 수 없는 글자 '{row[x]}'입니다.", new Vector2Int(x, y)));
                }
                else if (x < width)
                {
                    tiles[x, y] = type;
                }
            }
        }

        return errors.Count == 0 ? tiles : null;
    }

    private static void CheckTiles(
        MapTileType[,] tiles,
        List<MapError> errors,
        out Vector2Int start,
        out Vector2Int end,
        out bool hasEndpoints)
    {
        List<Vector2Int> starts = FindCells(tiles, MapTileType.Start);
        List<Vector2Int> ends = FindCells(tiles, MapTileType.End);

        CheckSingle(starts, "시작지점(S)", errors);
        CheckSingle(ends, "도착지점(E)", errors);

        if (FindCells(tiles, MapTileType.Path).Count == 0)
        {
            errors.Add(new MapError("길(#)이 하나도 없습니다."));
        }

        if (FindCells(tiles, MapTileType.Buildable).Count == 0)
        {
            errors.Add(new MapError("타워 설치 타일(.)이 하나도 없습니다."));
        }

        hasEndpoints = starts.Count == 1 && ends.Count == 1;
        start = hasEndpoints ? starts[0] : default;
        end = hasEndpoints ? ends[0] : default;
    }

    private static void CheckSingle(List<Vector2Int> cells, string label, List<MapError> errors)
    {
        if (cells.Count == 0)
        {
            errors.Add(new MapError($"{label}이 없습니다."));
        }
        else if (cells.Count > 1)
        {
            foreach (Vector2Int cell in cells)
            {
                errors.Add(new MapError($"{label}은 하나만 있어야 합니다.", cell));
            }
        }
    }

    private static void CheckPath(MapTileType[,] tiles, Vector2Int start, Vector2Int end, List<MapError> errors)
    {
        HashSet<Vector2Int> fromStart = FindConnected(tiles, start);
        HashSet<Vector2Int> fromEnd = FindConnected(tiles, end);

        if (!fromStart.Contains(end))
        {
            errors.Add(new MapError("시작지점에서 도착지점까지 길이 이어지지 않습니다."));
        }

        for (int y = 0; y < tiles.GetLength(1); y++)
        {
            for (int x = 0; x < tiles.GetLength(0); x++)
            {
                if (!MapTile.IsWalkable(tiles[x, y]))
                {
                    continue;
                }

                var cell = new Vector2Int(x, y);
                if (!fromStart.Contains(cell) && !fromEnd.Contains(cell))
                {
                    errors.Add(new MapError("시작지점과 도착지점 어디에도 이어지지 않은 길입니다.", cell));
                    continue;
                }

                // 길은 앞뒤 두 칸, 시작과 도착은 한 칸하고만 붙어야 한 줄이 된다.
                int allowed = tiles[x, y] == MapTileType.Path ? 2 : 1;
                if (GetWalkableNeighbors(tiles, cell).Count > allowed)
                {
                    errors.Add(new MapError("길이 갈라집니다. 옆 길과 한 칸 이상 띄우세요.", cell));
                }
            }
        }
    }

    // 검사를 통과한 길은 한 줄이므로, 지나온 칸이 아닌 이웃만 따라가면 도착지점에 닿는다.
    private static void TracePath(MapTileType[,] tiles, Vector2Int start, List<Vector2Int> pathCells)
    {
        Vector2Int previous = start;
        Vector2Int current = start;
        pathCells.Add(current);

        while (tiles[current.x, current.y] != MapTileType.End)
        {
            foreach (Vector2Int next in GetWalkableNeighbors(tiles, current))
            {
                if (next != previous)
                {
                    previous = current;
                    current = next;
                    break;
                }
            }

            pathCells.Add(current);
        }
    }

    private static void CollectWaypoints(List<Vector2Int> pathCells, List<Vector2Int> waypointCells)
    {
        for (int i = 0; i < pathCells.Count; i++)
        {
            bool isEndpoint = i == 0 || i == pathCells.Count - 1;
            if (isEndpoint || pathCells[i] - pathCells[i - 1] != pathCells[i + 1] - pathCells[i])
            {
                waypointCells.Add(pathCells[i]);
            }
        }
    }

    private static List<Vector2Int> FindCells(MapTileType[,] tiles, MapTileType type)
    {
        var cells = new List<Vector2Int>();
        for (int y = 0; y < tiles.GetLength(1); y++)
        {
            for (int x = 0; x < tiles.GetLength(0); x++)
            {
                if (tiles[x, y] == type)
                {
                    cells.Add(new Vector2Int(x, y));
                }
            }
        }

        return cells;
    }

    private static HashSet<Vector2Int> FindConnected(MapTileType[,] tiles, Vector2Int origin)
    {
        var found = new HashSet<Vector2Int> { origin };
        var waiting = new Queue<Vector2Int>();
        waiting.Enqueue(origin);

        while (waiting.Count > 0)
        {
            foreach (Vector2Int neighbor in GetWalkableNeighbors(tiles, waiting.Dequeue()))
            {
                if (found.Add(neighbor))
                {
                    waiting.Enqueue(neighbor);
                }
            }
        }

        return found;
    }

    private static List<Vector2Int> GetWalkableNeighbors(MapTileType[,] tiles, Vector2Int cell)
    {
        var neighbors = new List<Vector2Int>();
        foreach (Vector2Int direction in Directions)
        {
            Vector2Int next = cell + direction;
            bool isInside = next.x >= 0 && next.y >= 0
                && next.x < tiles.GetLength(0) && next.y < tiles.GetLength(1);

            if (isInside && MapTile.IsWalkable(tiles[next.x, next.y]))
            {
                neighbors.Add(next);
            }
        }

        return neighbors;
    }
}
