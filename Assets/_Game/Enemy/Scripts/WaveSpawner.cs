using System;
using UnityEngine;

/// <summary>웨이브 표대로 적을 내보낸다.</summary>
public class WaveSpawner : MonoBehaviour
{
    /// <summary>현재 웨이브, 전체 웨이브.</summary>
    public event Action<int, int> WaveChanged;
    public event Action AllWavesCleared;

    // TODO(팀원 3): GameState.Playing이 되면 웨이브를 시작하고 아래 신호를 알맞은 때에 부른다.

    private void NotifyWaveChanged(int current, int total)
    {
        WaveChanged?.Invoke(current, total);
    }

    // 마지막 적까지 모두 사라졌을 때 한 번만 부른다.
    private void NotifyAllWavesCleared()
    {
        AllWavesCleared?.Invoke();
    }
}
