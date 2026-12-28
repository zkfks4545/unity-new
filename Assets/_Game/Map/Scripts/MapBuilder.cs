using System.Collections.Generic;
using UnityEngine;

/// <summary>약속 ①: 글자 지도로 맵을 만들고, 길 좌표와 놓을 자리를 알려준다.</summary>
public class MapBuilder : MonoBehaviour
{
    private readonly List<Vector3> waypoints = new List<Vector3>();

    /// <summary>출발 → 꺾이는 곳 → 기지 순서. 받는 쪽은 Start 이후에 읽는다.</summary>
    public IReadOnlyList<Vector3> Waypoints => waypoints;

    private void Awake()
    {
        // TODO(팀원 2): 글자 지도를 읽어 바닥 타일을 만들고 waypoints를 채운다.
    }

    /// <summary>타워를 놓을 수 있는 풀밭 칸이면 true와 칸의 가운데 좌표를 돌려준다.</summary>
    public bool TryGetBuildCell(Vector3 worldPosition, out Vector3 cellCenter)
    {
        // TODO(팀원 2): 풀밭이고 아직 비어 있는 칸인지 확인한다.
        cellCenter = default;
        return false;
    }

    /// <summary>타워를 설치한 칸을 사용 중으로 표시한다.</summary>
    public void MarkOccupied(Vector3 cellCenter)
    {
        // TODO(팀원 2): 이 칸에 다시 설치하지 못하게 기록한다.
    }
}
