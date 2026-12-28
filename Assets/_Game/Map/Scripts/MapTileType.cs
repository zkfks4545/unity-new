/// <summary>맵 한 칸의 종류.</summary>
public enum MapTileType
{
    Start,
    End,
    Path,
    Buildable,
    Blocked
}

/// <summary>타일 종류와 지도 글자를 서로 바꾼다.</summary>
public static class MapTile
{
    public static bool TryParse(char symbol, out MapTileType type)
    {
        switch (symbol)
        {
            case 'S': type = MapTileType.Start; return true;
            case 'E': type = MapTileType.End; return true;
            case '#': type = MapTileType.Path; return true;
            case '.': type = MapTileType.Buildable; return true;
            case 'X': type = MapTileType.Blocked; return true;
            default: type = MapTileType.Blocked; return false;
        }
    }

    public static char ToSymbol(MapTileType type)
    {
        switch (type)
        {
            case MapTileType.Start: return 'S';
            case MapTileType.End: return 'E';
            case MapTileType.Path: return '#';
            case MapTileType.Buildable: return '.';
            default: return 'X';
        }
    }

    /// <summary>적이 지나가는 칸인지 알려준다.</summary>
    public static bool IsWalkable(MapTileType type)
    {
        return type == MapTileType.Start || type == MapTileType.End || type == MapTileType.Path;
    }
}
