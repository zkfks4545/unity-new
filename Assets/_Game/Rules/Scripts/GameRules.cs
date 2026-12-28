using UnityEngine;

/// <summary>게임 시작 숫자표. 값은 Rules/Data의 에셋에서 조절한다.</summary>
[CreateAssetMenu(fileName = "GameRules", menuName = "Defense/Game Rules")]
public class GameRules : ScriptableObject
{
    [SerializeField, Min(0)] private int startGold;
    [SerializeField, Min(1)] private int startLives = 1;

    public int StartGold => startGold;
    public int StartLives => startLives;
}
