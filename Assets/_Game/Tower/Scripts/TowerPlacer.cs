using UnityEngine;

/// <summary>풀밭을 클릭해 선택한 타워를 설치한다.</summary>
public class TowerPlacer : MonoBehaviour
{
    // TODO(팀원 4): TryGetBuildCell로 자리를 확인하고, TrySpendGold가 성공하면 설치한 뒤 MarkOccupied를 부른다.

    /// <summary>설치할 타워를 고른다. 0은 ArrowTower, 1은 CannonTower.</summary>
    public void SelectTower(int index)
    {
        // TODO(팀원 4): 키 1·2와 화면의 타워 버튼이 함께 사용한다.
    }
}
