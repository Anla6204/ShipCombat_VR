using UnityEngine;
using System;

public class BattleTurnManager : MonoBehaviour
{
    public static BattleTurnManager Instance;

    public GameState currentGameState = GameState.Placement;
    public BattleTurn currentBattleTurn = BattleTurn.Player;

    public event Action<GameState> OnGameStateChanged;
    public event Action<BattleTurn> OnTurnChanged;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void ChangeGameState(GameState newState)
    {
        currentGameState = newState;
        Debug.Log("Game State Changed: " + newState);
        OnGameStateChanged?.Invoke(newState);
    }

    public void SetTurn(BattleTurn newTurn)
    {
        if (currentBattleTurn != newTurn)
        {
            currentBattleTurn = newTurn;
            Debug.Log("Battle Turn Changed to: " + currentBattleTurn);
            OnTurnChanged?.Invoke(currentBattleTurn);
        }
    }

    public bool IsPlayerTurn() => currentGameState == GameState.Battle && currentBattleTurn == BattleTurn.Player;
    public bool IsEnemyTurn() => currentGameState == GameState.Battle && currentBattleTurn == BattleTurn.Enemy;
}