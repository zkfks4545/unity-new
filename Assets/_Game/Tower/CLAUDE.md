# Tower · 타워와 총알

## 1. 담당과 범위

- 담당: 팀원 4, 브랜치 `tower`
- Claude가 고쳐도 되는 곳은 `Assets/_Game/Tower`뿐이다.

## 2. 만드는 것

- `Tower`: 공통 부분. 사거리 안의 가장 가까운 적 찾기
- `ArrowTower`: 머리를 돌려 화살을 쏜다.
- `CannonTower`: 느리지만 강한 포탄을 쏜다.
- `Bullet`: 적에 닿으면 데미지를 준다.
- `TowerPlacer`: 풀밭을 클릭해 설치, 키 1·2로 선택
- 프리팹: `ArrowTower`, `CannonTower`, `Bullet`

## 3. 약속 (바꾸지 말 것)

원본은 루트 `CLAUDE.md`의 '팀원 사이의 약속'이다.

- **받는 것** (적): `IDamageable.TakeDamage(int amount)`. `Enemy`를 직접 찾지 않고 `IDamageable`로 찾는다.
- **받는 것** (맵): `TryGetBuildCell(...)`, `MarkOccupied(...)`
- **받는 것** (규칙): `TrySpendGold(int)`
- **주는 것** (화면): `static Tower.Fired`(위치), `static Bullet.Hit`(위치), `TowerPlacer.SelectTower(int index)`. 0은 ArrowTower, 1은 CannonTower

## 4. 시험 방법

- 씬: `Scenes/Test_Tower.unity`
- 임시 대역: `IDamageable`을 구현하고 Collider가 있는 가짜 적 큐브
- 정상인 모습: 사거리 안의 가장 가까운 큐브를 쏘고, 맞으면 `TakeDamage`가 한 번 불린다. 골드가 부족하거나 풀밭이 아니면 설치되지 않는다.

## 5. 이 폴더만의 규칙

- 가격·공격력·사거리·공격 속도는 `Data`의 `TowerData`에 둔다.
- 설치 순서: `TryGetBuildCell` → `TrySpendGold` → 설치 → `MarkOccupied`. 자리를 먼저 확인해야 골드만 빠지는 일이 없다.
- 날아가는 동안 목표가 사라지면 총알도 오류 없이 사라진다.
- 화면 버튼을 누른 클릭으로는 타워를 설치하지 않는다.

## 6. 지금 상태

- 완료: `Tower`, `Bullet`, `TowerPlacer` 뼈대
- 남은 일: 적 찾기, `ArrowTower`, `CannonTower`, 총알 이동, 설치, 데이터 에셋, 프리팹, 테스트 씬
- 알려진 버그: 없음
