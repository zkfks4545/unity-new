using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

/// <summary>맵 데이터 창에서 MapData 에셋을 만들고 고친다. 고친 내용은 실행 취소할 수 있다.</summary>
public static class MapDataEditing
{
    public const int MinSize = 3;
    public const int MaxSize = 40;

    /// <summary>모든 칸이 타워 설치 타일인 새 맵 에셋을 만든다.</summary>
    public static MapData Create(string assetPath, int width, int height)
    {
        width = Mathf.Clamp(width, MinSize, MaxSize);
        height = Mathf.Clamp(height, MinSize, MaxSize);

        var rows = new char[height][];
        for (int y = 0; y < height; y++)
        {
            rows[y] = NewRow(width);
        }

        var map = ScriptableObject.CreateInstance<MapData>();
        var serializedMap = new SerializedObject(map);
        WriteRows(serializedMap, rows);
        serializedMap.ApplyModifiedPropertiesWithoutUndo();

        AssetDatabase.CreateAsset(map, assetPath);
        AssetDatabase.SaveAssetIfDirty(map);
        return map;
    }

    /// <summary>창에 보이는 내용 그대로 새 맵 에셋을 만든다. 원본은 바꾸지 않는다.</summary>
    public static MapData Duplicate(MapData source, string assetPath)
    {
        MapData copy = UnityEngine.Object.Instantiate(source);
        AssetDatabase.CreateAsset(copy, assetPath);
        AssetDatabase.SaveAssetIfDirty(copy);
        return copy;
    }

    /// <summary>왼쪽 위를 기준으로 크기를 바꾼다. 늘어난 칸은 타워 설치 타일이 된다.</summary>
    public static void Resize(MapData map, int width, int height)
    {
        width = Mathf.Clamp(width, MinSize, MaxSize);
        height = Mathf.Clamp(height, MinSize, MaxSize);

        char[][] oldRows = ReadRows(map.Rows);
        var rows = new char[height][];
        for (int y = 0; y < height; y++)
        {
            rows[y] = NewRow(width);
            if (y < oldRows.Length)
            {
                Array.Copy(oldRows[y], rows[y], Mathf.Min(width, oldRows[y].Length));
            }
        }

        var serializedMap = new SerializedObject(map);
        WriteRows(serializedMap, rows);
        serializedMap.ApplyModifiedProperties();
    }

    /// <summary>크기를 바꾸면 잘려 나갈 칸 중에서 설치 타일이 아닌 칸의 수.</summary>
    public static int CountLostCells(IReadOnlyList<string> rows, int width, int height)
    {
        int count = 0;
        for (int y = 0; y < rows.Count; y++)
        {
            for (int x = 0; x < (rows[y]?.Length ?? 0); x++)
            {
                bool isCut = x >= width || y >= height;
                if (isCut && rows[y][x] != MapTile.ToSymbol(MapTileType.Buildable))
                {
                    count++;
                }
            }
        }

        return count;
    }

    /// <summary>한 칸을 칠한다. 시작과 도착은 하나뿐이므로 이전 칸은 설치 타일로 바뀐다.</summary>
    public static void Paint(MapData map, Vector2Int cell, MapTileType type)
    {
        char[][] rows = ReadRows(map.Rows);
        if (cell.y < 0 || cell.y >= rows.Length || cell.x < 0 || cell.x >= rows[cell.y].Length)
        {
            return;
        }

        char symbol = MapTile.ToSymbol(type);
        if (type == MapTileType.Start || type == MapTileType.End)
        {
            foreach (char[] row in rows)
            {
                for (int x = 0; x < row.Length; x++)
                {
                    if (row[x] == symbol)
                    {
                        row[x] = MapTile.ToSymbol(MapTileType.Buildable);
                    }
                }
            }
        }

        rows[cell.y][cell.x] = symbol;

        var serializedMap = new SerializedObject(map);
        WriteRows(serializedMap, rows);
        serializedMap.ApplyModifiedProperties();
    }

    /// <summary>가장 긴 줄의 칸 수.</summary>
    public static int GetWidth(IReadOnlyList<string> rows)
    {
        int width = 0;
        foreach (string row in rows)
        {
            width = Mathf.Max(width, row?.Length ?? 0);
        }

        return width;
    }

    // 짧은 줄은 설치 타일로 채워 모든 줄의 길이를 맞춘다.
    private static char[][] ReadRows(IReadOnlyList<string> source)
    {
        int width = GetWidth(source);
        var rows = new char[source.Count][];
        for (int y = 0; y < rows.Length; y++)
        {
            rows[y] = NewRow(width);
            source[y]?.CopyTo(0, rows[y], 0, source[y].Length);
        }

        return rows;
    }

    private static char[] NewRow(int width)
    {
        return new string(MapTile.ToSymbol(MapTileType.Buildable), width).ToCharArray();
    }

    private static void WriteRows(SerializedObject serializedMap, char[][] rows)
    {
        SerializedProperty property = serializedMap.FindProperty("rows");
        property.arraySize = rows.Length;
        for (int y = 0; y < rows.Length; y++)
        {
            property.GetArrayElementAtIndex(y).stringValue = new string(rows[y]);
        }
    }
}
