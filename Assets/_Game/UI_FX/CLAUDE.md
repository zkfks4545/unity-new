# UI_FX · 화면, 효과음, 이펙트

## 1. 담당과 범위

- 담당: 팀원 5, 브랜치 `ui-fx`
- Claude가 고쳐도 되는 곳은 `Assets/_Game/UI_FX`뿐이다.

## 2. 만드는 것

- `HUD`: 골드·생명·웨이브 표시 (Canvas + TextMeshPro)
- 시작 화면, 승리/패배 화면, 다시하기 버튼, 타워 선택 버튼
- `SoundManager`: 발사, 명중, 적 사망, 승리, 패배 효과음
- 파티클: 포탄 폭발, 적 사망, 피격 번쩍임

## 3. 약속 (바꾸지 말 것)

원본은 루트 `CLAUDE.md`의 '팀원 사이의 약속'이다.

- **받는 것** (규칙): `Gold`, `Lives`, `State`, `GoldChanged`, `LivesChanged`, `StateChanged`, `StartGame()`, `Restart()`
- **받는 것** (적): `static Enemy.Died`(위치), `WaveSpawner.WaveChanged`(현재, 전체)
- **받는 것** (타워): `static Tower.Fired`(위치), `static Bullet.Hit`(위치), `TowerPlacer.SelectTower(int index)`
- **주는 것**: 없음. 다른 팀원의 코드가 화면 코드를 부르지 않는다.

## 4. 시험 방법

- 씬: `Scenes/Test_UI.unity`
- 임시 대역: `GameManager`를 놓고 `AddGold`, `LoseLife`를 부르는 시험용 버튼. 소리와 파티클은 재생하는 함수를 직접 불러 확인한다.
- 정상인 모습: 값이 바뀌면 숫자가 바로 바뀌고, 승패 화면이 한 번만 나오며, 한글이 깨지지 않는다.

## 5. 이 폴더만의 규칙

- 값이 바뀔 때만 신호가 오므로, 처음 값은 `Start`에서 `Gold`와 `Lives`를 읽어 표시한다.
- 골드와 생명을 화면 코드에서 계산하거나 바꾸지 않는다. 시험용 버튼은 테스트 씬에만 둔다.
- `Bullet.Hit`은 위치만 알려준다. 화살과 포탄의 이펙트를 다르게 하거나 맞은 적을 번쩍이게 하려면 약속을 바꿔야 하므로 팀원 1과 먼저 상의한다.
- 효과음은 `Sounds`, 한글 폰트는 `Fonts`에 둔다. 외부에서 받은 원본은 `Assets/ThirdParty`에 둔다.

## 6. 지금 상태

- 완료: 없음
- 남은 일: HUD, 화면, 버튼, 효과음, 파티클, 프리팹, 테스트 씬
- 알려진 버그: 없음
