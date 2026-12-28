using System.Linq;
using UnityEditor;
using UnityEngine;

/// <summary>맵 데이터 창에서 고른 맵을 열린 씬에 연결하거나 미리 보여준다.</summary>
public static class MapSceneTools
{
    private const string MapPrefabPath = "Assets/_Game/Map/Prefabs/Map.prefab";

    // 씬을 저장하거나 빌드할 때 들어가지 않고, 실수로 고칠 수도 없다.
    private const HideFlags PreviewFlags = HideFlags.DontSave | HideFlags.NotEditable;

    /// <summary>열린 씬의 MapBuilder가 이 맵을 쓰게 하고, 결과를 설명하는 글을 돌려준다.</summary>
    public static string Connect(MapData map)
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            return "Play를 끈 뒤에 연결하세요.";
        }

        MapBuilder[] builders = Object.FindObjectsByType<MapBuilder>();
        if (builders.Length != 1)
        {
            return builders.Length == 0
                ? "열린 씬에 Map 프리팹이 없습니다. Test_Map 씬을 여세요."
                : "열린 씬에 Map이 여러 개 있습니다. 하나만 남기세요.";
        }

        var serializedBuilder = new SerializedObject(builders[0]);
        serializedBuilder.FindProperty("map").objectReferenceValue = map;
        serializedBuilder.ApplyModifiedProperties();
        return $"{builders[0].gameObject.scene.name} 씬에 {map.name}을(를) 연결했습니다. 계속 쓰려면 씬을 저장하세요.";
    }

    /// <summary>Play하지 않고 맵을 씬에 보여준다. 만들지 못하면 이유를 돌려준다.</summary>
    public static string TryCreatePreview(MapData map, out GameObject preview)
    {
        preview = null;
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            return "Play 중에는 미리보기를 쓸 수 없습니다.";
        }

        if (map == null)
        {
            return string.Empty;
        }

        if (!HasOnlyTiles(map))
        {
            return "줄 길이나 글자가 잘못되어 미리보기를 만들 수 없습니다.";
        }

        MapBuilder[] builders = Object.FindObjectsByType<MapBuilder>();
        MapBuilder builder = builders.Length > 0
            ? builders[0]
            : AssetDatabase.LoadAssetAtPath<MapBuilder>(MapPrefabPath);
        if (builder == null)
        {
            return "Map 프리팹을 찾을 수 없습니다.";
        }

        preview = EditorUtility.CreateGameObjectWithHideFlags("맵 미리보기 (저장 안 됨)", PreviewFlags);
        preview.transform.SetPositionAndRotation(builder.transform.position, builder.transform.rotation);
        preview.transform.localScale = builder.transform.lossyScale;
        builder.CreateTiles(map, preview.transform);

        foreach (Transform part in preview.GetComponentsInChildren<Transform>())
        {
            part.gameObject.hideFlags = PreviewFlags;
        }

        return string.Empty;
    }

    /// <summary>Scene 창에서 미리보기 전체가 보이게 한다.</summary>
    public static void Frame(GameObject preview)
    {
        SceneView view = SceneView.lastActiveSceneView;
        Renderer[] renderers = preview.GetComponentsInChildren<Renderer>();
        if (view == null || renderers.Length == 0)
        {
            return;
        }

        Bounds bounds = renderers[0].bounds;
        foreach (Renderer part in renderers)
        {
            bounds.Encapsulate(part.bounds);
        }

        view.Frame(bounds, false);
    }

    // 길이 아직 끊겨 있어도 모양은 볼 수 있게 글자와 줄 길이만 확인한다.
    private static bool HasOnlyTiles(MapData map)
    {
        return map.Rows.Count > 0
            && !string.IsNullOrEmpty(map.Rows[0])
            && map.Rows.All(row => row != null
                && row.Length == map.Rows[0].Length
                && row.All(symbol => MapTile.TryParse(symbol, out _)));
    }
}
