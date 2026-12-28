# Enemy · 적과 웨이브

## 1. 담당과 범위

- 담당: 팀원 3, 브랜치 `enemy`
- Claude가 고쳐도 되는 곳은 `Assets/_Game/Enemy`뿐이다.

## 2. 만드는 것

- `Enemy`: 길을 따라 이동, 체력, 데미지 받기
- `WaveSpawner`: 웨이브 표대로 적 내보내기
- 프리팹: `Enemy`(기본), `FastEnemy`(빠름), `WaveSpawner`

## 3. 약속 (바꾸지 말 것)

원본은 루트 `CLAUDE.md`의 '팀원 사이의 약속'이다.

- **받는 것** (맵): `MapBuilder.Waypoints`. `Start`부터 읽는다.
- **받는 것** (규칙): `AddGold(int)`, `LoseLife(int)`, `StateChanged`
- **주는 것** (타워): `IDamageable.TakeDamage(int amount)`. 체력 0이면 사라진다.
- **주는 것** (화면): `static Enemy.Died`(위치), `WaveSpawner.WaveChanged`(현재, 전체)
- **주는 것** (규칙): `WaveSpawner.AllWavesCleared`

## 4. 시험 방법

- 씬: `Scenes/Test_Enemy.unity`
- 임시 대역: 빈 오브젝트 3~4개로 만든 가짜 웨이포인트
- 정상인 모습: 적이 길을 순서대로 걷는다. 기지에 닿으면 생명이 1 줄고, 데미지로 죽으면 골드가 오른다. 마지막 적까지 사라지면 `AllWavesCleared`가 한 번 온다.

## 5. 이 폴더만의 규칙

- 체력·속도·보상과 웨이브 표(`WaveData`)는 `Data`의 ScriptableObject에 둔다.
- 같은 순간에 총알을 여러 개 맞아도 보상과 `Died`는 한 번만 나온다.
- 기지에 닿아 사라진 적은 골드를 주지 않고 `Died`도 보내지 않는다. 남은 적 수에서는 뺀다.
- 타워가 찾고 맞힐 수 있도록 적 프리팹에 Collider를 둔다.
- 웨이브는 `GameState.Playing`이 된 뒤에 시작하고, 승패가 정해지면 멈춘다.

## 6. 지금 상태

- 완료: `Enemy`, `WaveSpawner` 뼈대 (`TakeDamage`는 비어 있음)
- 남은 일: 이동, 체력, 보상, 웨이브, 데이터 에셋, 프리팹, 테스트 씬
- 알려진 버그: 없음
