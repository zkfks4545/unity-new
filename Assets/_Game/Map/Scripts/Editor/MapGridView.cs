using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

/// <summary>맵을 칸으로 보여주고, 마우스가 지나간 칸을 알려준다.</summary>
public class MapGridView : VisualElement
{
    private const string UnknownClass = "map-cell--unknown";

    private readonly List<Label> cells = new List<Label>();
    private int width;
    private int height;
    private bool isDrawing;
    private Vector2Int lastCell;

    public MapGridView()
    {
        AddToClassList("map-grid");
        RegisterCallback<PointerDownEvent>(OnPointerDown);
        RegisterCallback<PointerMoveEvent>(OnPointerMove);
        RegisterCallback<PointerUpEvent>(OnPointerUp);
        RegisterCallback<PointerCaptureOutEvent>(_ => EndStroke());
    }

    public event Action<Vector2Int> StrokeStarted;
    public event Action<Vector2Int> StrokeMoved;
    public event Action StrokeEnded;

    public static string GetTileClass(MapTileType type)
    {
        return "map-tile--" + type.ToString().ToLowerInvariant();
    }

    /// <summary>맵을 그리고, 웨이포인트 칸에 1부터 순서대로 번호를 표시한다.</summary>
    public void Show(IReadOnlyList<string> rows, IReadOnlyList<Vector2Int> waypointCells)
    {
        int newWidth = MapDataEditing.GetWidth(rows);
        if (newWidth != width || rows.Count != height)
        {
            BuildCells(newWidth, rows.Count);
        }

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                bool exists = rows[y] != null && x < rows[y].Length;
                UpdateCell(cells[y * width + x], exists ? rows[y][x] : '?');
            }
        }

        for (int i = 0; i < waypointCells.Count; i++)
        {
            Vector2Int waypoint = waypointCells[i];
            cells[waypoint.y * width + waypoint.x].text = (i + 1).ToString();
        }
    }

    private void BuildCells(int newWidth, int newHeight)
    {
        width = newWidth;
        height = newHeight;
        cells.Clear();
        Clear();

        for (int y = 0; y < height; y++)
        {
            var row = new VisualElement { pickingMode = PickingMode.Ignore };
            row.AddToClassList("map-row");
            Add(row);

            for (int x = 0; x < width; x++)
            {
                var cell = new Label { pickingMode = PickingMode.Ignore };
                cell.AddToClassList("map-cell");
                row.Add(cell);
                cells.Add(cell);
            }
        }
    }

    private static void UpdateCell(Label cell, char symbol)
    {
        bool isKnown = MapTile.TryParse(symbol, out MapTileType type);
        foreach (MapTileType other in Enum.GetValues(typeof(MapTileType)))
        {
            cell.EnableInClassList(GetTileClass(other), isKnown && other == type);
        }

        cell.EnableInClassList(UnknownClass, !isKnown);

        bool showsSymbol = !isKnown || type == MapTileType.Start || type == MapTileType.End;
        cell.text = showsSymbol ? symbol.ToString() : string.Empty;
    }

    private void OnPointerDown(PointerDownEvent evt)
    {
        if (evt.button != 0 || !TryGetCell(evt.localPosition, out Vector2Int cell))
        {
            return;
        }

        isDrawing = true;
        lastCell = cell;
        this.CapturePointer(evt.pointerId);
        StrokeStarted?.Invoke(cell);
        evt.StopPropagation();
    }

    private void OnPointerMove(PointerMoveEvent evt)
    {
        if (!isDrawing || !TryGetCell(evt.localPosition, out Vector2Int cell))
        {
            return;
        }

        // 마우스를 빠르게 움직여도 상하좌우로 이어진 칸을 모두 지나간다.
        while (lastCell != cell)
        {
            Vector2Int difference = cell - lastCell;
            if (Mathf.Abs(difference.x) >= Mathf.Abs(difference.y))
            {
                lastCell.x += Math.Sign(difference.x);
            }
            else
            {
                lastCell.y += Math.Sign(difference.y);
            }

            StrokeMoved?.Invoke(lastCell);
        }
    }

    private void OnPointerUp(PointerUpEvent evt)
    {
        if (isDrawing && evt.button == 0)
        {
            this.ReleasePointer(evt.pointerId);
            EndStroke();
        }
    }

    private void EndStroke()
    {
        if (isDrawing)
        {
            isDrawing = false;
            StrokeEnded?.Invoke();
        }
    }

    private bool TryGetCell(Vector2 position, out Vector2Int cell)
    {
        cell = default;
        if (width == 0 || height == 0 || !contentRect.Contains(position))
        {
            return false;
        }

        cell.x = Mathf.Min(width - 1, Mathf.FloorToInt(position.x / contentRect.width * width));
        cell.y = Mathf.Min(height - 1, Mathf.FloorToInt(position.y / contentRect.height * height));
        return true;
    }
}
