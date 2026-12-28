# Rules · 게임 규칙

## 1. 담당과 범위

- 담당: 팀원 1, 브랜치 `rules`
- Claude가 고쳐도 되는 곳은 `Assets/_Game/Rules`다. 팀원 1은 `Main`, `Shared`, `ThirdParty`도 관리하지만, 사용자가 부탁했을 때만 고친다.

## 2. 만드는 것

- `GameManager`: 골드·생명, 준비 → 진행 → 승리/패배 → 재시작
- `GameRules`: 시작 골드와 생명을 담는 ScriptableObject
- `Prefabs/GameManager.prefab`: Main 씬에 놓을 결과물
- 숫자표: 적, 타워, 웨이브의 값 정하기

## 3. 약속 (바꾸지 말 것)

원본은 루트 `CLAUDE.md`의 '팀원 사이의 약속'이다.

- **받는 것**: 적의 `WaveSpawner.AllWavesCleared` → 승리
- **주는 것** (적, 타워, 화면): `Gold`, `Lives`, `AddGold(int)`, `TrySpendGold(int)`, `LoseLife(int)`, `GoldChanged`, `LivesChanged`
- **주는 것** (적, 화면): `State`, `StateChanged`
- **주는 것** (화면): `StartGame()`, `Restart()`

## 4. 시험 방법

- 씬: `Scenes/Test_Rules.unity`
- 임시 대역: 키를 누르면 `AddGold`, `TrySpendGold`, `LoseLife`를 부르는 시험용 스크립트
- 정상인 모습: 골드가 부족하면 쓰지 못하고, 생명이 0이 되면 패배가 한 번만 일어나며, R을 누르면 골드 100, 생명 10으로 돌아간다.

## 5. 이 폴더만의 규칙

- `Data/GameRules.asset`을 `GameManager`의 Rules 칸에 연결한다. 비어 있으면 오류를 내고 멈춘다.
- 타워와 적의 숫자 에셋은 각 담당 폴더의 `Data`에 있다. 난이도 조절을 위해 값만 바꾼다.
- `GameManager`는 화면과 소리를 직접 다루지 않고 신호만 보낸다.

## 6. 지금 상태

- 완료: 골드·생명·패배 처리, `GameRules` 에셋 (Play 모드 시험 전)
- 남은 일: R 키 연결, Main 씬을 빌드 씬 목록에 넣기, 승리와 재시작 확인, 프리팹, 테스트 씬, 숫자표의 미정 값
- 알려진 버그: 없음
