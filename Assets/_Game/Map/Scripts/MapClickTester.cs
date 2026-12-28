using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>Test_Map 전용. 칸을 클릭해 타워를 놓을 수 있는지 눈으로 확인한다.</summary>
/// <remarks>놓을 수 있으면 초록 상자를 세우고 사용 중으로 표시한다. 놓을 수 없으면 빨간 판을 보여준다.</remarks>
public class MapClickTester : MonoBehaviour
{
    private static readonly Color PlacedColor = new Color(0.1f, 1f, 0.2f);
    private static readonly Color RefusedColor = new Color(1f, 0.15f, 0.1f);

    private MapBuilder map;
    private Camera viewCamera;
    private GameObject refusedMarker;

    private void Start()
    {
        map = FindAnyObjectByType<MapBuilder>();
        viewCamera = Camera.main;
        if (map == null || viewCamera == null)
        {
            Debug.LogError("MapClickTester를 쓰려면 씬에 MapBuilder와 MainCamera가 있어야 합니다.", this);
            enabled = false;
            return;
        }

        refusedMarker = CreateMarker("놓을 수 없음", new Vector3(0.9f, 0.05f, 0.9f), RefusedColor);
        refusedMarker.SetActive(false);
    }

    private void Update()
    {
        Mouse mouse = Mouse.current;
        if (mouse != null && mouse.leftButton.wasPressedThisFrame)
        {
            TryCell(mouse.position.ReadValue());
        }
    }

    private void TryCell(Vector2 screenPosition)
    {
        refusedMarker.SetActive(false);
        if (!Physics.Raycast(viewCamera.ScreenPointToRay(screenPosition), out RaycastHit hit))
        {
            Debug.Log("맵 밖을 클릭했습니다.");
            return;
        }

        if (map.TryGetBuildCell(hit.point, out Vector3 cellCenter))
        {
            map.MarkOccupied(cellCenter);
            GameObject tower = CreateMarker("임시 타워", new Vector3(0.5f, 0.8f, 0.5f), PlacedColor);
            tower.transform.position = cellCenter + Vector3.up * 0.4f;
            Debug.Log($"설치 가능: {cellCenter}");
            return;
        }

        refusedMarker.transform.position = GetTilePosition(hit.collider.transform) + Vector3.up * 0.35f;
        refusedMarker.SetActive(true);
        Debug.Log($"설치 불가: {refusedMarker.transform.position}");
    }

    // 타일 프리팹의 최상위 오브젝트가 칸의 가운데에 있다.
    private Vector3 GetTilePosition(Transform part)
    {
        while (part.parent != null && part.parent != map.transform)
        {
            part = part.parent;
        }

        return part.position;
    }

    private static GameObject CreateMarker(string markerName, Vector3 size, Color color)
    {
        GameObject marker = GameObject.CreatePrimitive(PrimitiveType.Cube);
        marker.name = markerName;
        marker.transform.localScale = size;
        marker.GetComponent<Renderer>().material.color = color;

        // 표시가 다음 클릭을 가리지 않게 한다.
        Destroy(marker.GetComponent<Collider>());
        return marker;
    }
}
