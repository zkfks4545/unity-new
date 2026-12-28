using System.Collections.Generic;
using UnityEngine;

/// <summary>맵 오류 하나. 특정 칸의 문제가 아니면 Cell은 null이다.</summary>
public readonly struct MapError
{
    public MapError(string message, Vector2Int? cell = null)
    {
        Message = message;
        Cell = cell;
    }

    public string Message { get; }
    public Vector2Int? Cell { get; }
}

/// <summary>맵 검사 결과. 칸 좌표의 x는 왼쪽부터, y는 위쪽부터 0으로 센다.</summary>
public class MapValidationResult
{
    public MapValidationResult(
        IReadOnlyList<MapError> errors,
        IReadOnlyList<Vector2Int> pathCells,
        IReadOnlyList<Vector2Int> waypointCells)
    {
        Errors = errors;
        PathCells = pathCells;
        WaypointCells = waypointCells;
    }

    public bool IsValid => Errors.Count == 0;
    public IReadOnlyList<MapError> Errors { get; }

    /// <summary>시작지점부터 도착지점까지의 모든 칸. 오류가 있으면 비어 있다.</summary>
    public IReadOnlyList<Vector2Int> PathCells { get; }

    /// <summary>시작지점, 꺾이는 곳, 도착지점. 오류가 있으면 비어 있다.</summary>
    public IReadOnlyList<Vector2Int> WaypointCells { get; }
}
