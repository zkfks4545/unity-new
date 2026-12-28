# 디펜스 게임

길을 따라 오는 적을 타워로 막는 3D 디펜스 게임. 5명이 각자 만들고, 아래 약속으로 연결한다.

- **승리**: 모든 웨이브를 막는다. **패배**: 생명이 0이 된다. **R**: 재시작
- **흐름**: 준비 → 진행 → 승리/패배 → 재시작
- **환경**: Unity 6000.7.1f1, URP, 새 Input System, Windows·Web 빌드

## 담당과 폴더

| 팀원 | 브랜치 | 폴더 (`Assets/_Game/`) | 테스트 씬 | 만드는 것 |
| --- | --- | --- | --- | --- |
| 1 기획·규칙 | `rules` | `Rules` | `Test_Rules` | GameManager, 숫자표 |
| 2 맵과 길 | `map` | `Map` | `Test_Map` | MapBuilder, 바닥 타일, 웨이포인트, 카메라 위치 |
| 3 적 | `enemy` | `Enemy` | `Test_Enemy` | Enemy, FastEnemy, WaveSpawner |
| 4 타워 | `tower` | `Tower` | `Test_Tower` | Tower, ArrowTower, CannonTower, Bullet, TowerPlacer |
| 5 화면·소리 | `ui-fx` | `UI_FX` | `Test_UI` | HUD, 시작·승패 화면, SoundManager, 파티클 |

팀원 1이 함께 관리하는 곳:

- `Assets/_Game/Main`: 모두를 합치는 `Main.unity`. 팀원 1만 수정
- `Assets/_Game/Shared`: 같이 쓰는 스크립트와 재질. Issue로 요청
- `Assets/ThirdParty`: 외부 에셋. 팀원 1 승인

## Claude 작업 규칙

1. 시작할 때 `git branch --show-current`로 브랜치를 보고, 위 표의 담당 폴더만 고친다. `main`이거나 표에 없는 브랜치면 어느 담당 작업인지 먼저 묻는다.
2. 다른 폴더를 고쳐야 하면 직접 고치지 않고, 담당자에게 보낼 Issue 글로 정리한다. 팀원 1의 승인을 받았다고 사용자가 말한 경우는 예외다.
3. 아래 '약속'의 이름과 모양을 바꾸지 않는다. 바꿔야 하면 팀원 1과 상의한 뒤 이 파일부터 고친다.
4. `main`에 직접 Push하거나 Merge하지 않는다. 합치기는 항상 PR로 한다.
5. 외부 에셋을 내려받지 않는다. 사람이 라이선스를 확인하고 넣는다.

## 폴더별 CLAUDE.md

담당 폴더마다 그 폴더만의 설명을 적은 `CLAUDE.md`가 있다. 작업 전에 읽는다.

- 작업을 마치면 그 폴더의 '6. 지금 상태'를 갱신한다. 이 파일의 '지금 상태'는 전체 단계만 적는다.
- 약속의 원본은 이 파일이다. 내용이 서로 다르면 이 파일을 따르고 사용자에게 알린다.
- 틀은 `Assets/_Game/Shared/FolderClaudeTemplate.md`(팀원 1 관리)이며, 50줄 정도로 짧게 유지한다.

## 팀원 사이의 약속

2026-12-28에 확정했다. 이름과 모양을 그대로 쓴다.

**① 길 좌표** (맵 → 적)

```csharp
// MapBuilder: Awake에서 준비를 끝낸다. 받는 쪽은 Start 이후에 읽는다.
IReadOnlyList<Vector3> Waypoints { get; }   // 출발 → 꺾이는 곳 → 기지 순서
```

**② 데미지 받기** (적 → 타워)

```csharp
// Shared/Scripts. Enemy와 시험용 가짜 적이 함께 구현한다.
public interface IDamageable { void TakeDamage(int amount); }   // 체력 0이면 사라짐
```

**③ 골드·생명** (GameManager → 적, 타워, 화면)

```csharp
int Gold { get; }
int Lives { get; }
void AddGold(int amount);
bool TrySpendGold(int amount);   // 부족하면 쓰지 않고 false
void LoseLife(int amount);
event Action<int> GoldChanged;
event Action<int> LivesChanged;
```

**놓을 자리** (맵 → 타워): 타워 설치 타일(`.`)에만 설치한다. 시작지점, 도착지점, 길, 설치불가 타일, 맵 밖, 이미 설치된 칸은 불가

```csharp
// MapBuilder
bool TryGetBuildCell(Vector3 worldPosition, out Vector3 cellCenter);
void MarkOccupied(Vector3 cellCenter);
```

**화면에서 부르는 기능** (규칙·타워 → 화면)

```csharp
GameState State { get; }       // GameManager
void StartGame();              // GameManager: 준비 → 진행
void Restart();                // GameManager: 현재 씬을 다시 불러온다
void SelectTower(int index);   // TowerPlacer: 0 ArrowTower, 1 CannonTower
```

**신호** (규칙·적·타워 → 화면·소리): 발사, 명중, 적 사망, 승리, 패배

```csharp
enum GameState { Ready, Playing, Won, Lost }
event Action<GameState> StateChanged;        // GameManager
static event Action<Vector3> Enemy.Died;     // 위치
static event Action<Vector3> Tower.Fired;
static event Action<Vector3> Bullet.Hit;
event Action<int, int> WaveChanged;          // WaveSpawner: 현재, 전체
event Action AllWavesCleared;                // WaveSpawner → GameManager
```

- 이벤트는 `OnEnable`에서 구독하고 `OnDisable`에서 해제한다. static 이벤트를 해제하지 않으면 재시작한 뒤에도 남는다.
- static 이벤트가 있는 클래스에는 `[AutoStaticsCleanup]`과 `partial`을 붙인다. 없으면 Unity 경고가 난다.
- 적이 죽으면 Enemy가 `AddGold`를, 기지에 닿으면 `LoseLife(1)`을 부른다. 한 적이 둘 다 부르거나 두 번 부르지 않는다.
- 화면·소리는 신호를 받아서 표시만 하고, 게임 규칙을 바꾸지 않는다.

## 숫자표

숫자는 코드에 직접 적지 않고 ScriptableObject(`TowerData`, `WaveData` 등)로 만들어 담당 폴더의 `Data`에 둔다. 팀원 1은 난이도 조절을 위해 이 값을 바꿀 수 있다.

| 항목 | 값 |
| --- | --- |
| 시작 골드 (`Rules/Data/GameRules`) | 100 |
| 생명 (`Rules/Data/GameRules`) | 10 |
| 기지에 닿은 적 1마리 | 생명 -1 |
| 적 체력·속도·처치 보상 | 미정 (팀원 1) |
| 타워 가격·공격력·사거리·공격 속도 | 미정 (팀원 1) |
| 웨이브 표 | 미정 (팀원 1) |

미정인 값은 임시값으로 시험하고, 임시값이라고 사용자에게 알린다.

## 코드 규칙

- 연결은 `[SerializeField] private`와 인스펙터로 한다. `Resources.Load`와 Addressables는 쓰지 않는다.
- 실행 중에 찾아야 하면 타입으로 찾는다: `FindAnyObjectByType<MapBuilder>()`. `GameObject.Find("이름")`은 쓰지 않는다. `FindFirstObjectByType`은 이 Unity 버전에서 사용 중단됐다.
- 입력은 `UnityEngine.InputSystem`을 쓴다. 예전 `Input.GetKeyDown`은 이 프로젝트 설정에서 오류가 난다.
- 프리팹은 `Main` 씬에 놓기만 하면 동작하도록, 필요한 대상을 스스로 찾게 만든다.
- 지도 글자: `S` 시작지점, `E` 도착지점, `#` 길, `.` 타워 설치 타일, `X` 타워 설치불가 타일

## 폴더와 에셋 규칙

- 담당 폴더 안은 종류별로 나눈다: `Scripts` `Prefabs` `Scenes` `Materials` `Models` `Textures` `Animations` `Sounds` `Fonts` `Data`
- `_Game` 바로 아래에는 새 폴더를 만들지 않는다. 빈 폴더는 커밋하지 않는다.
- 이름은 영어로, 단어 첫 글자는 대문자로, 띄어쓰기 없이 쓴다 (`EnemyEffects`).
- 에셋 앞말: `M_` 머티리얼, `T_` 텍스처, `SFX_` 효과음, `BGM_` 배경음, `VFX_` 이펙트, `UI_` 화면 그림. 프리팹과 스크립트는 앞말 없이 쓴다.
- 외부 에셋은 `ThirdParty/에셋이름`에 원본 그대로 두고, 이름·받은 곳·라이선스를 `ThirdParty/CREDITS.md`에 적는다. 바꾸려면 담당 폴더로 복사하거나 Prefab Variant를 만든다.
- 이미지는 2048px 이하, 효과음은 짧은 `.wav`·`.ogg`. 50MB가 넘는 파일은 팀원 1과 상의한다.

## Git과 합치기

- `main`은 늘 돌아가는 게임이어야 한다. 작업 전에 최신 `main`을 받아 온다.
- 작게 자주 커밋하고, 메시지는 한국어로 무엇을 했는지 적는다. `.meta` 파일을 반드시 함께 커밋한다.
- 결과물은 프리팹으로 넘긴다. 테스트 씬은 `Main` 씬에 합치지 않는다.
- PR은 팀원 1이 확인하고 합친다. `Main` 씬에는 맵 → 적 → 타워 → 규칙 → 화면 순서로 하나씩 붙이고, 붙일 때마다 Play로 확인한다.

## 시험 방법

각자 테스트 씬에서 혼자 돌아가게 만든 뒤 합친다. 남의 것이 없으면 임시 대역을 쓴다.

- **적**: 빈 오브젝트 3~4개로 만든 가짜 웨이포인트
- **타워**: `IDamageable`만 구현한 가짜 적 큐브

작업을 마치면 콘솔 오류가 없는지와 Play 결과를 확인하고, 확인하지 못한 것은 그대로 알린다.

## 지금 상태

- [x] Unity 프로젝트와 GitHub 저장소 만들기
- [ ] 1단계 · 함께 준비: 브랜치와 폴더 만들기, 이 파일 공유
- [ ] 2단계 · 기획 확정
  - [x] 약속 확정
  - [ ] 숫자표의 미정 값 정하기
  - [x] 약속의 뼈대 코드 작성 (빈 곳은 `TODO(팀원 N)`으로 표시)
  - [ ] 뼈대 코드를 `main`에 먼저 합치기
- [ ] 3단계 · 각자 개발
- [ ] 4단계 · `Main` 씬에 합치기
- [ ] 5단계 · 다듬기와 빌드
