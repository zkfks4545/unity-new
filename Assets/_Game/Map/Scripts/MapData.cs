using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>맵 1개의 글자 지도와 칸 크기. 규칙 검사는 MapValidator가 한다.</summary>
[CreateAssetMenu(fileName = "Map", menuName = "Defense/Map Data")]
public class MapData : ScriptableObject
{
    [Tooltip("S 시작, E 도착, # 길, . 타워 설치, X 설치불가. 첫 줄이 화면 위쪽")]
    [SerializeField] private string[] rows = Array.Empty<string>();

    [SerializeField, Min(0.1f)] private float cellSize = 1f;

    public IReadOnlyList<string> Rows => rows;
    public float CellSize => cellSize;
}
