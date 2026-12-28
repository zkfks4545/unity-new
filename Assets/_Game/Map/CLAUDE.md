# Map · 맵과 길

## 1. 담당과 범위

- 담당: 팀원 2, 브랜치 `map`
- Claude가 고쳐도 되는 곳은 `Assets/_Game/Map`뿐이다.

## 2. 만드는 것

- `MapData`: 맵 1개의 글자 지도와 칸 크기
- `MapValidator`: 맵 오류 찾기, 길 순서와 꺾이는 칸 계산. 칸 좌표의 y는 위쪽부터 센다.
- `MapDataWindow`: 맵 데이터 창. 메뉴 `Tools → Defense → Map Data`
- `MapBuilder`: 글자 지도를 읽어 바닥 타일과 웨이포인트를 만든다.
- `Prefabs/Map.prefab`(씬에 놓을 결과물)과 바닥 타일 프리팹
- `MapSceneTools`: 맵을 씬에 연결하고 미리보기를 만든다. 미리보기는 `MapBuilder.CreateTiles`로 게임과 똑같이 만든다.
- `MapClickTester`: `Test_Map` 전용. 클릭한 칸에 타워를 놓을 수 있으면 초록 상자, 없으면 빨간 판을 보여준다.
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
- `MapBuilder`의 위치가 맵의 가운데이고 바닥 윗면 높이다. 맵은 `Awake` 때의 위치에 만들어지므로 Play 중에 옮기지 않는다.
- 타일 프리팹은 1×1칸 크기로 만들고, 기준점을 윗면 가운데에 둔다.
- `Scripts/Editor`에는 맵툴 코드만 둔다. 게임 빌드에 들어가지 않으므로 게임 코드에서 쓰지 않는다.

## 6. 지금 상태

- 완료: 1단계 맵 데이터와 검사, 2단계 `MapBuilder`·타일 프리팹 5개·`Test_Map` 씬, 3단계 맵 데이터 창 (새로 만들기, 그리기, 실행 취소, 저장, 웨이포인트 번호), 4단계 맵툴 편의 기능 (크기 변경, 복제, 오류 칸 표시, 씬에 연결, 미리보기), `Map.prefab`, `MapClickTester`
- 남은 일: 5단계 맵 3개와 카메라 → 6단계 빈 씬과 빌드 확인, PR
- 알려진 버그: 없음
