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

        BuildTiles();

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

    private void BuildTiles()
    {
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                // 검사를 통과한 맵이므로 모르는 글자는 없다.
                MapTile.TryParse(map.Rows[y][x], out MapTileType type);
                var cell = new Vector2Int(x, y);

                if (type == MapTileType.Buildable)
                {
                    freeCells.Add(cell);
                }

                CreateTile(type, cell);
            }
        }
    }

    private void CreateTile(MapTileType type, Vector2Int cell)
    {
        GameObject prefab = GetTilePrefab(type);
        if (prefab == null)
        {
            Debug.LogError($"MapBuilder에 {type} 타일 프리팹을 연결하세요.", this);
            return;
        }

        GameObject tile = Instantiate(prefab, transform);
        tile.name = $"{type} ({cell.x}, {cell.y})";
        tile.transform.localPosition = CellToLocal(cell);
        tile.transform.localScale *= cellSize;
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
    private Vector3 CellToLocal(Vector2Int cell)
    {
        float x = (cell.x - (width - 1) * 0.5f) * cellSize;
        float z = ((height - 1) * 0.5f - cell.y) * cellSize;
        return new Vector3(x, 0f, z);
    }

    private Vector3 CellToWorld(Vector2Int cell)
    {
        return transform.TransformPoint(CellToLocal(cell));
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
