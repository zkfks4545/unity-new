using System;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>약속 ③: 골드·생명과 게임 상태를 관리한다.</summary>
public class GameManager : MonoBehaviour
{
    [SerializeField] private GameRules rules;

    private WaveSpawner waveSpawner;

    public event Action<int> GoldChanged;
    public event Action<int> LivesChanged;
    public event Action<GameState> StateChanged;

    public int Gold { get; private set; }
    public int Lives { get; private set; }
    public GameState State { get; private set; } = GameState.Ready;

    private bool IsGameOver => State == GameState.Won || State == GameState.Lost;

    private void Awake()
    {
        if (rules == null)
        {
            Debug.LogError("GameManager의 Rules 칸에 GameRules 에셋을 연결하세요.", this);
            enabled = false;
            return;
        }

        Gold = rules.StartGold;
        Lives = rules.StartLives;
    }

    private void OnEnable()
    {
        waveSpawner = FindAnyObjectByType<WaveSpawner>();
        if (waveSpawner != null)
        {
            waveSpawner.AllWavesCleared += HandleAllWavesCleared;
        }
    }

    private void OnDisable()
    {
        if (waveSpawner != null)
        {
            waveSpawner.AllWavesCleared -= HandleAllWavesCleared;
        }
    }

    public void StartGame()
    {
        if (State == GameState.Ready)
        {
            SetState(GameState.Playing);
        }
    }

    // TODO(팀원 1): R 키로 호출하고, Main 씬을 Build Profiles의 씬 목록에 넣는다.
    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void AddGold(int amount)
    {
        if (amount <= 0)
        {
            return;
        }

        Gold += amount;
        GoldChanged?.Invoke(Gold);
    }

    /// <summary>골드가 부족하면 쓰지 않고 false를 돌려준다.</summary>
    public bool TrySpendGold(int amount)
    {
        if (amount < 0 || amount > Gold)
        {
            return false;
        }

        Gold -= amount;
        GoldChanged?.Invoke(Gold);
        return true;
    }

    public void LoseLife(int amount)
    {
        if (amount <= 0 || IsGameOver)
        {
            return;
        }

        Lives = Mathf.Max(0, Lives - amount);
        LivesChanged?.Invoke(Lives);

        if (Lives == 0)
        {
            SetState(GameState.Lost);
        }
    }

    private void HandleAllWavesCleared()
    {
        if (State == GameState.Playing)
        {
            SetState(GameState.Won);
        }
    }

    private void SetState(GameState newState)
    {
        State = newState;
        StateChanged?.Invoke(State);
    }
}
