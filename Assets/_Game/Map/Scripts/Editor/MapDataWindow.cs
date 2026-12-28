using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using Unity.Scripting.LifecycleManagement;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

/// <summary>맵 데이터 창. 칸을 칠해서 MapData 에셋을 만든다.</summary>
[NoAutoStaticsCleanup]
public class MapDataWindow : EditorWindow
{
    private const string StylePath = "Assets/_Game/Map/Scripts/Editor/MapDataWindow.uss";
    private const string DataFolder = "Assets/_Game/Map/Data";
    private const string SelectedBrushClass = "brush--selected";

    private static readonly (MapTileType Type, string Label)[] Brushes =
    {
        (MapTileType.Start, "시작지점"),
        (MapTileType.End, "도착지점"),
        (MapTileType.Path, "길"),
        (MapTileType.Buildable, "타워 설치"),
        (MapTileType.Blocked, "설치불가")
    };

    [SerializeField] private MapData map;
    [SerializeField] private MapTileType brush = MapTileType.Path;
    [SerializeField] private int newWidth = 16;
    [SerializeField] private int newHeight = 9;

    private readonly List<Button> brushButtons = new List<Button>();
    private ObjectField mapField;
    private MapGridView grid;
    private TextField newNameField;
    private Label newMapMessage;
    private Label status;
    private Label waypointStatus;
    private Button saveButton;
    private VisualElement changeTracker;
    private int strokeUndoGroup;

    [MenuItem("Tools/Defense/Map Data")]
    public static void Open()
    {
        var window = GetWindow<MapDataWindow>();
        window.titleContent = new GUIContent("맵 데이터");
        window.minSize = new Vector2(540, 460);
        if (Selection.activeObject is MapData selected)
        {
            window.SetMap(selected);
        }
    }

    private void OnEnable()
    {
        Undo.undoRedoPerformed += Refresh;
        EditorApplication.projectChanged += Refresh;
    }

    private void OnDisable()
    {
        Undo.undoRedoPerformed -= Refresh;
        EditorApplication.projectChanged -= Refresh;
    }

    public void CreateGUI()
    {
        rootVisualElement.AddToClassList("map-window");
        rootVisualElement.styleSheets.Add(AssetDatabase.LoadAssetAtPath<StyleSheet>(StylePath));
        rootVisualElement.Add(CreateFileBar());
        rootVisualElement.Add(CreateNewMapBar());
        rootVisualElement.Add(CreateBrushBar());

        var scroll = new ScrollView(ScrollViewMode.VerticalAndHorizontal);
        scroll.AddToClassList("map-scroll");
        grid = new MapGridView { name = "mapGrid" };
        grid.StrokeStarted += BeginStroke;
        grid.StrokeMoved += ContinueStroke;
        grid.StrokeEnded += EndStroke;
        scroll.Add(grid);
        rootVisualElement.Add(scroll);

        waypointStatus = new Label { name = "waypointStatus" };
        waypointStatus.AddToClassList("waypoint-status");
        rootVisualElement.Add(waypointStatus);

        changeTracker = new VisualElement();
        rootVisualElement.Add(changeTracker);
        SetMap(map);
    }

    public void SetMap(MapData newMap)
    {
        map = newMap;
        if (grid == null)
        {
            return;
        }

        mapField.SetValueWithoutNotify(map);
        changeTracker.Unbind();
        if (map != null)
        {
            changeTracker.TrackSerializedObjectValue(new SerializedObject(map), _ => Refresh());
        }

        Refresh();
    }

    private VisualElement CreateFileBar()
    {
        VisualElement bar = CreateBar();
        mapField = new ObjectField("맵") { objectType = typeof(MapData), allowSceneObjects = false };
        mapField.AddToClassList("map-field");
        mapField.RegisterValueChangedCallback(evt => SetMap(evt.newValue as MapData));
        bar.Add(mapField);

        saveButton = new Button(Save) { name = "saveButton", text = "저장" };
        bar.Add(saveButton);
        status = new Label { name = "status" };
        status.AddToClassList("map-status");
        bar.Add(status);
        return bar;
    }

    private VisualElement CreateNewMapBar()
    {
        VisualElement bar = CreateBar();
        newNameField = new TextField("새 맵") { name = "newName", value = GetNextMapName() };
        newNameField.AddToClassList("name-field");
        bar.Add(newNameField);
        bar.Add(CreateSizeField("가로", newWidth, value => newWidth = value));
        bar.Add(CreateSizeField("세로", newHeight, value => newHeight = value));
        bar.Add(new Button(CreateMap) { name = "newButton", text = "새로 만들기" });

        newMapMessage = new Label { name = "newMapMessage" };
        newMapMessage.AddToClassList("new-map-message");
        bar.Add(newMapMessage);
        return bar;
    }

    private VisualElement CreateBrushBar()
    {
        VisualElement bar = CreateBar();
        brushButtons.Clear();
        foreach ((MapTileType type, string label) in Brushes)
        {
            var button = new Button(() => SelectBrush(type)) { name = "brush" + type };
            button.AddToClassList("brush");

            var color = new VisualElement();
            color.AddToClassList("brush-color");
            color.AddToClassList(MapGridView.GetTileClass(type));
            button.Add(color);
            button.Add(new Label(label));

            brushButtons.Add(button);
            bar.Add(button);
        }

        SelectBrush(brush);
        return bar;
    }

    private static VisualElement CreateBar()
    {
        var bar = new VisualElement();
        bar.AddToClassList("map-bar");
        return bar;
    }

    private static IntegerField CreateSizeField(string label, int value, Action<int> setValue)
    {
        var field = new IntegerField(label) { value = value, isDelayed = true };
        field.AddToClassList("size-field");
        field.RegisterValueChangedCallback(evt =>
        {
            int size = Mathf.Clamp(evt.newValue, MapDataEditing.MinSize, MapDataEditing.MaxSize);
            field.SetValueWithoutNotify(size);
            setValue(size);
        });
        return field;
    }

    private void SelectBrush(MapTileType type)
    {
        brush = type;
        for (int i = 0; i < brushButtons.Count; i++)
        {
            brushButtons[i].EnableInClassList(SelectedBrushClass, Brushes[i].Type == type);
        }
    }

    // 파일 저장 창은 '바꾸기'를 고르면 기존 파일을 지울 수 있어서 이름을 직접 받는다.
    private void CreateMap()
    {
        string mapName = newNameField.value.Trim();
        string path = GetMapPath(mapName);

        if (!Regex.IsMatch(mapName, "^[A-Za-z0-9_]+$"))
        {
            newMapMessage.text = "이름은 영어, 숫자, _로 적으세요.";
            return;
        }

        if (IsUsed(path))
        {
            newMapMessage.text = $"{mapName}은(는) 이미 있습니다. 다른 이름을 쓰세요.";
            return;
        }

        SetMap(MapDataEditing.Create(path, newWidth, newHeight));
        newNameField.value = GetNextMapName();
        newMapMessage.text = string.Empty;
    }

    private static string GetMapPath(string mapName)
    {
        return $"{DataFolder}/{mapName}.asset";
    }

    private static bool IsUsed(string path)
    {
        return File.Exists(path) || AssetDatabase.LoadMainAssetAtPath(path) != null;
    }

    private static string GetNextMapName()
    {
        int number = 1;
        while (IsUsed(GetMapPath($"Map{number:00}")))
        {
            number++;
        }

        return $"Map{number:00}";
    }

    private void Save()
    {
        AssetDatabase.SaveAssetIfDirty(map);
        Refresh();
    }

    private void BeginStroke(Vector2Int cell)
    {
        Undo.IncrementCurrentGroup();
        strokeUndoGroup = Undo.GetCurrentGroup();
        PaintCell(cell);
    }

    private void ContinueStroke(Vector2Int cell)
    {
        // 시작과 도착은 하나뿐이라 드래그하면 지나간 칸이 지워지므로 클릭으로만 놓는다.
        if (brush != MapTileType.Start && brush != MapTileType.End)
        {
            PaintCell(cell);
        }
    }

    private void EndStroke()
    {
        Undo.SetCurrentGroupName("맵 그리기");
        Undo.CollapseUndoOperations(strokeUndoGroup);
    }

    private void PaintCell(Vector2Int cell)
    {
        if (map != null)
        {
            MapDataEditing.Paint(map, cell, brush);
            Refresh();
        }
    }

    private void Refresh()
    {
        if (grid == null)
        {
            return;
        }

        bool hasMap = map != null;
        bool isDirty = hasMap && EditorUtility.IsDirty(map);
        ShowGrid(hasMap ? map.Rows : Array.Empty<string>());
        waypointStatus.visible = hasMap;
        saveButton.SetEnabled(isDirty);
        status.text = !hasMap ? "맵을 고르거나 새로 만드세요." : isDirty ? "저장 안 됨" : "저장됨";
    }

    private void ShowGrid(IReadOnlyList<string> rows)
    {
        // 게임과 같은 계산을 쓰므로 번호 순서가 적이 지나가는 순서와 같다.
        IReadOnlyList<Vector2Int> waypointCells = MapValidator.Validate(rows).WaypointCells;
        grid.Show(rows, waypointCells);
        waypointStatus.text = waypointCells.Count > 0
            ? $"웨이포인트 {waypointCells.Count}개"
            : "시작지점부터 도착지점까지 길이 완성되면 웨이포인트 번호가 나옵니다.";
    }
}
