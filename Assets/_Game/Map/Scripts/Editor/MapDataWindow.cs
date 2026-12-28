using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Unity.Scripting.LifecycleManagement;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.SceneManagement;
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
    [SerializeField] private GameObject preview;

    private readonly List<Button> brushButtons = new List<Button>();
    private ObjectField mapField;
    private MapGridView grid;
    private TextField newNameField;
    private IntegerField widthField;
    private IntegerField heightField;
    private Label message;
    private Label status;
    private Label summary;
    private ScrollView errorList;
    private Button saveButton;
    private VisualElement mapActions;
    private VisualElement changeTracker;
    private Vector2Int shownSize;
    private int strokeUndoGroup;
    private bool isStroking;

    [MenuItem("Tools/Defense/Map Data")]
    public static void Open()
    {
        var window = GetWindow<MapDataWindow>();
        window.titleContent = new GUIContent("맵 데이터");
        window.minSize = new Vector2(540, 580);
        if (Selection.activeObject is MapData selected)
        {
            window.SetMap(selected);
        }
    }

    private void OnEnable()
    {
        Undo.undoRedoPerformed += Refresh;
        EditorApplication.projectChanged += Refresh;
        EditorApplication.playModeStateChanged += OnPlayModeChanged;
        EditorSceneManager.sceneClosing += OnSceneClosing;
    }

    private void OnDisable()
    {
        Undo.undoRedoPerformed -= Refresh;
        EditorApplication.projectChanged -= Refresh;
        EditorApplication.playModeStateChanged -= OnPlayModeChanged;
        EditorSceneManager.sceneClosing -= OnSceneClosing;
    }

    // OnDisable은 스크립트를 다시 컴파일할 때도 불리므로, 창을 닫을 때만 지운다.
    private void OnDestroy()
    {
        ClearPreview();
    }

    public void CreateGUI()
    {
        rootVisualElement.AddToClassList("map-window");
        rootVisualElement.styleSheets.Add(AssetDatabase.LoadAssetAtPath<StyleSheet>(StylePath));
        rootVisualElement.Add(CreateFileBar());
        rootVisualElement.Add(CreateSizeBar());
        rootVisualElement.Add(CreateNewMapBar());
        rootVisualElement.Add(CreateSceneBar());
        message = new Label { name = "message" };
        message.AddToClassList("map-message");
        rootVisualElement.Add(message);
        rootVisualElement.Add(CreateBrushBar());

        var scroll = new ScrollView(ScrollViewMode.VerticalAndHorizontal);
        scroll.AddToClassList("map-scroll");
        grid = new MapGridView { name = "mapGrid" };
        grid.StrokeStarted += BeginStroke;
        grid.StrokeMoved += ContinueStroke;
        grid.StrokeEnded += EndStroke;
        scroll.Add(grid);
        rootVisualElement.Add(scroll);

        summary = new Label { name = "summary" };
        summary.AddToClassList("map-summary");
        rootVisualElement.Add(summary);
        errorList = new ScrollView { name = "errorList" };
        errorList.AddToClassList("map-errors");
        rootVisualElement.Add(errorList);

        changeTracker = new VisualElement();
        rootVisualElement.Add(changeTracker);
        SetMap(map);
    }

    public void SetMap(MapData newMap)
    {
        map = newMap;
        shownSize = Vector2Int.zero;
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

    private VisualElement CreateSizeBar()
    {
        VisualElement bar = CreateBar();
        widthField = CreateSizeField("가로", newWidth, value => newWidth = value);
        heightField = CreateSizeField("세로", newHeight, value => newHeight = value);
        bar.Add(widthField);
        bar.Add(heightField);
        bar.Add(new Button(ResizeMap) { name = "resizeButton", text = "크기 변경" });
        return bar;
    }

    private VisualElement CreateNewMapBar()
    {
        VisualElement bar = CreateBar();
        newNameField = new TextField("새 이름") { name = "newName", value = GetNextMapName() };
        newNameField.AddToClassList("name-field");
        bar.Add(newNameField);
        bar.Add(new Button(CreateMap) { name = "newButton", text = "이 크기로 새 맵" });
        bar.Add(new Button(DuplicateMap) { name = "duplicateButton", text = "복제" });
        return bar;
    }

    private VisualElement CreateSceneBar()
    {
        mapActions = CreateBar();
        mapActions.Add(new Button(ConnectToScene) { name = "connectButton", text = "씬의 Map에 연결" });
        mapActions.Add(new Button(ShowPreview) { name = "previewButton", text = "씬에서 미리보기" });
        mapActions.Add(new Button(ClearPreview) { name = "clearPreviewButton", text = "미리보기 지우기" });
        return mapActions;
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
        if (TryGetNewPath(out string path))
        {
            SetMap(MapDataEditing.Create(path, newWidth, newHeight));
            newNameField.value = GetNextMapName();
        }
    }

    private void DuplicateMap()
    {
        if (map != null && TryGetNewPath(out string path))
        {
            SetMap(MapDataEditing.Duplicate(map, path));
            newNameField.value = GetNextMapName();
            message.text = $"{map.name}(으)로 복제했습니다. 지금부터 복제한 맵을 고칩니다.";
        }
    }

    private void ResizeMap()
    {
        message.text = string.Empty;
        if (map == null)
        {
            return;
        }

        int lostCells = MapDataEditing.CountLostCells(map.Rows, newWidth, newHeight);
        if (lostCells > 0 && !EditorUtility.DisplayDialog(
                "크기 변경",
                $"그려 둔 칸 {lostCells}개가 잘려 나갑니다. 그래도 {newWidth}×{newHeight}칸으로 바꿀까요?",
                "바꾸기",
                "취소"))
        {
            return;
        }

        Undo.IncrementCurrentGroup();
        MapDataEditing.Resize(map, newWidth, newHeight);
        Undo.SetCurrentGroupName("맵 크기 변경");
        Refresh();
    }

    private bool TryGetNewPath(out string path)
    {
        string mapName = newNameField.value.Trim();
        path = GetMapPath(mapName);

        if (!Regex.IsMatch(mapName, "^[A-Za-z0-9_]+$"))
        {
            message.text = "이름은 영어, 숫자, _로 적으세요.";
            return false;
        }

        if (IsUsed(path))
        {
            message.text = $"{mapName}은(는) 이미 있습니다. 다른 이름을 쓰세요.";
            return false;
        }

        message.text = string.Empty;
        return true;
    }

    private void ConnectToScene()
    {
        message.text = map == null
            ? "먼저 맵을 고르세요."
            : MapSceneTools.Connect(map);
    }

    private void ShowPreview()
    {
        ClearPreview();
        message.text = MapSceneTools.TryCreatePreview(map, out preview);
        if (preview != null)
        {
            MapSceneTools.Frame(preview);
        }
    }

    private void ClearPreview()
    {
        if (preview != null)
        {
            DestroyImmediate(preview);
        }

        preview = null;
    }

    private void UpdatePreview()
    {
        // 드래그하는 동안에는 느려지지 않도록 한 획이 끝난 뒤에 다시 만든다.
        if (preview != null && !isStroking)
        {
            ClearPreview();
            string problem = MapSceneTools.TryCreatePreview(map, out preview);
            if (problem.Length > 0)
            {
                message.text = problem;
            }
        }
    }

    // 미리보기가 게임이 만드는 맵과 겹치거나 다른 씬에 남지 않게 한다.
    private void OnPlayModeChanged(PlayModeStateChange change)
    {
        if (change == PlayModeStateChange.ExitingEditMode)
        {
            ClearPreview();
        }
    }

    private void OnSceneClosing(Scene scene, bool removingScene)
    {
        ClearPreview();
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
        isStroking = true;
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
        isStroking = false;
        UpdatePreview();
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
        ShowSize(hasMap ? map.Rows : Array.Empty<string>());
        saveButton.SetEnabled(isDirty);
        mapActions.SetEnabled(hasMap);
        rootVisualElement.Q("resizeButton").SetEnabled(hasMap);
        rootVisualElement.Q("duplicateButton").SetEnabled(hasMap);
        status.text = !hasMap ? "맵을 고르거나 새로 만드세요." : isDirty ? "저장 안 됨" : "저장됨";
        UpdatePreview();
    }

    // 직접 입력한 크기를 지우지 않도록, 맵의 크기가 달라졌을 때만 칸을 채운다.
    private void ShowSize(IReadOnlyList<string> rows)
    {
        var size = new Vector2Int(MapDataEditing.GetWidth(rows), rows.Count);
        if (size == shownSize || size.x == 0)
        {
            return;
        }

        shownSize = size;
        newWidth = size.x;
        newHeight = size.y;
        widthField.SetValueWithoutNotify(newWidth);
        heightField.SetValueWithoutNotify(newHeight);
    }

    private void ShowGrid(IReadOnlyList<string> rows)
    {
        // 게임과 같은 계산을 쓰므로 번호 순서가 적이 지나가는 순서와 같다.
        MapValidationResult result = MapValidator.Validate(rows);
        grid.Show(rows, result);

        summary.visible = map != null;
        summary.text = result.IsValid
            ? $"정상 · 웨이포인트 {result.WaypointCells.Count}개 · 타워 설치 타일 {CountBuildable(rows)}개"
            : $"고칠 곳 {result.Errors.Count}개";
        summary.EnableInClassList("map-summary--error", !result.IsValid);

        errorList.Clear();
        errorList.EnableInClassList("map-errors--hidden", map == null || result.IsValid);
        foreach (MapError error in result.Errors)
        {
            string place = error.Cell.HasValue
                ? $"{error.Cell.Value.y + 1}번째 줄, {error.Cell.Value.x + 1}번째 칸: "
                : string.Empty;
            errorList.Add(new Label("• " + place + error.Message));
        }
    }

    private static int CountBuildable(IReadOnlyList<string> rows)
    {
        char symbol = MapTile.ToSymbol(MapTileType.Buildable);
        return rows.Sum(row => row.Count(tile => tile == symbol));
    }
}
