# Map · 맵과 길

## 1. 담당과 범위

- 담당: 팀원 2, 브랜치 `map`
- Claude가 고쳐도 되는 곳은 `Assets/_Game/Map`뿐이다.

## 2. 만드는 것

- `MapData`: 맵 1개의 글자 지도와 칸 크기
- `MapValidator`: 맵 오류 찾기, 길 순서와 꺾이는 칸 계산. 칸 좌표의 y는 위쪽부터 센다.
- `MapBuilder`: 글자 지도를 읽어 바닥 타일과 웨이포인트를 만든다.
- `Prefabs/Map.prefab`과 바닥 타일 프리팹
- 맵 전체가 보이는 카메라 위치

## 3. 약속 (바꾸지 말 것)

원본은 루트 `CLAUDE.md`의 '팀원 사이의 약속'이다.

- **받는 것**: 없음. 가장 먼저 완성해서 넘긴다.
- **주는 것** (적): `IReadOnlyList<Vector3> Waypoints`. 출발 → 꺾이는 곳 → 기지 순서
- **주는 것** (타워): `bool TryGetBuildCell(Vector3 worldPosition, out Vector3 cellCenter)`, `void MarkOccupied(Vector3 cellCenter)`

`Waypoints`는 `Awake`에서 다 채운다. 다른 팀원은 `Start`부터 읽는다.

## 4. 시험 방법

- 씬: `Scenes/Test_Map.unity`
- 임시 대역: 필요 없음. 웨이포인트를 Gizmos 선으로 그려 눈으로 확인한다.
- 정상인 모습: 글자 지도와 같은 모양의 바닥이 생기고, 선이 출발에서 기지까지 길을 따라 이어진다. 설치 타일(`.`)만 설치 가능하고, `MarkOccupied`를 부른 칸은 불가로 바뀐다.

## 5. 이 폴더만의 규칙

- 지도 글자: `S` 시작지점, `E` 도착지점, `#` 길, `.` 타워 설치, `X` 타워 설치불가. 자세한 정의와 작업 순서는 `MapToolPlan.md`에 있다.
- `S`와 `E`는 하나씩만 두고, 길은 갈라지지 않게 한다. 잘못된 지도는 조용히 넘기지 않고 오류로 알린다.
- 타워 담당이 마우스 클릭 위치를 찾을 수 있도록 바닥에 Collider를 둔다.

## 6. 지금 상태

- 완료: 1단계 `MapData`, `MapTileType`, `MapValidator` (맵 검사와 길 순서 계산 시험 통과), `MapBuilder` 뼈대 (`Waypoints`는 비어 있고 `TryGetBuildCell`은 항상 false)
- 남은 일: 2단계 `MapBuilder`와 타일 프리팹, 테스트 씬 → 맵툴 → 맵 3개와 카메라 → `Map.prefab`
- 알려진 버그: 없음
