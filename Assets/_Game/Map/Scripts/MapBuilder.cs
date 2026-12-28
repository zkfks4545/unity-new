using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>약속 ①: MapData로 바닥 타일을 만들고, 길 좌표와 놓을 자리를 알려준다.</summary>
/// <remarks>이 오브젝트의 위치가 맵의 가운데이고, 바닥 윗면의 높이다.</remarks>
public class MapBuilder : MonoBehaviour
{
    [SerializeField] private MapData map;

    [Header("타일 프리팹 (1×1칸 크기, 윗면이 기준점)")]
    [SerializeField] private GameObject startTile;
    [SerializeField] private GameObject endTile;
    [SerializeField] private GameObject pathTile;
    [SerializeField] private GameObject buildableTile;
    [SerializeField] private GameObject blockedTile;

    private readonly List<Vector3> waypoints = new List<Vector3>();
    private readonly HashSet<Vector2Int> freeCells = new HashSet<Vector2Int>();
    private int width;
    private int height;
    private float cellSize = 1f;

    /// <summary>출발 → 꺾이는 곳 → 기지 순서. 받는 쪽은 Start 이후에 읽는다.</summary>
    public IReadOnlyList<Vector3> Waypoints => waypoints;

    private void Awake()
    {
        if (map == null)
        {
            Debug.LogError("MapBuilder의 Map 칸에 MapData 에셋을 연결하세요.", this);
            return;
        }

        MapValidationResult result = MapValidator.Validate(map.Rows);
        if (!result.IsValid)
        {
            LogErrors(result.Errors);
            return;
        }

        width = map.Rows[0].Length;
        height = map.Rows.Count;
        cellSize = map.CellSize;

        CreateTiles(map, transform);
        CollectFreeCells();

        foreach (Vector2Int cell in result.WaypointCells)
        {
            waypoints.Add(CellToWorld(cell));
        }
    }

    /// <summary>타워를 놓을 수 있는 빈 설치 타일이면 true와 칸의 가운데 좌표를 돌려준다.</summary>
    public bool TryGetBuildCell(Vector3 worldPosition, out Vector3 cellCenter)
    {
        Vector2Int cell = WorldToCell(worldPosition);
        if (!freeCells.Contains(cell))
        {
            cellCenter = default;
            return false;
        }

        cellCenter = CellToWorld(cell);
        return true;
    }

    /// <summary>타워를 설치한 칸을 사용 중으로 표시한다. 맵 에셋은 바꾸지 않는다.</summary>
    public void MarkOccupied(Vector3 cellCenter)
    {
        freeCells.Remove(WorldToCell(cellCenter));
    }

    /// <summary>맵의 모든 타일을 parent 아래에 만든다. 맵 데이터 창의 미리보기도 함께 쓴다.</summary>
    public void CreateTiles(MapData source, Transform parent)
    {
        int columns = source.Rows[0].Length;
        int lines = source.Rows.Count;

        for (int y = 0; y < lines; y++)
        {
            for (int x = 0; x < columns; x++)
            {
                MapTile.TryParse(source.Rows[y][x], out MapTileType type);
                Vector3 position = CellToLocal(new Vector2Int(x, y), columns, lines, source.CellSize);
                CreateTile(type, $"{type} ({x}, {y})", position, source.CellSize, parent);
            }
        }
    }

    private void CollectFreeCells()
    {
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                if (MapTile.TryParse(map.Rows[y][x], out MapTileType type) && type == MapTileType.Buildable)
                {
                    freeCells.Add(new Vector2Int(x, y));
                }
            }
        }
    }

    private void CreateTile(MapTileType type, string tileName, Vector3 localPosition, float size, Transform parent)
    {
        GameObject prefab = GetTilePrefab(type);
        if (prefab == null)
        {
            Debug.LogError($"MapBuilder에 {type} 타일 프리팹을 연결하세요.", this);
            return;
        }

        GameObject tile = Instantiate(prefab, parent);
        tile.name = tileName;
        tile.transform.localPosition = localPosition;
        tile.transform.localScale *= size;
    }

    private GameObject GetTilePrefab(MapTileType type)
    {
        switch (type)
        {
            case MapTileType.Start: return startTile;
            case MapTileType.End: return endTile;
            case MapTileType.Path: return pathTile;
            case MapTileType.Buildable: return buildableTile;
            case MapTileType.Blocked: return blockedTile;
            default: throw new ArgumentOutOfRangeException(nameof(type), type, null);
        }
    }

    // 지도의 첫 줄(y = 0)이 화면 위쪽, 즉 z가 가장 큰 줄이 된다.
    private static Vector3 CellToLocal(Vector2Int cell, int columns, int lines, float size)
    {
        float x = (cell.x - (columns - 1) * 0.5f) * size;
        float z = ((lines - 1) * 0.5f - cell.y) * size;
        return new Vector3(x, 0f, z);
    }

    private Vector3 CellToWorld(Vector2Int cell)
    {
        return transform.TransformPoint(CellToLocal(cell, width, height, cellSize));
    }

    private Vector2Int WorldToCell(Vector3 worldPosition)
    {
        Vector3 local = transform.InverseTransformPoint(worldPosition);
        int x = Mathf.FloorToInt(local.x / cellSize + width * 0.5f);
        int y = Mathf.FloorToInt(height * 0.5f - local.z / cellSize);
        return new Vector2Int(x, y);
    }

    private void LogErrors(IReadOnlyList<MapError> errors)
    {
        foreach (MapError error in errors)
        {
            string place = error.Cell.HasValue
                ? $" ({error.Cell.Value.y + 1}번째 줄, {error.Cell.Value.x + 1}번째 칸)"
                : string.Empty;
            Debug.LogError($"맵 '{map.name}' 오류: {error.Message}{place}", map);
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Vector3 lift = Vector3.up * (0.1f * cellSize);

        for (int i = 0; i < waypoints.Count; i++)
        {
            Gizmos.DrawSphere(waypoints[i] + lift, 0.15f * cellSize);
            if (i > 0)
            {
                Gizmos.DrawLine(waypoints[i - 1] + lift, waypoints[i] + lift);
            }
        }
    }
}
