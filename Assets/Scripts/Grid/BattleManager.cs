using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using System.Collections.Generic;
using ShipCombatVR.VRLink.Core;

public class BattleManager : MonoBehaviour
{
    public GridManager gridManager;
    public BattleTurnManager turnManager;
    public ShipPlacementController shipPlacementManager;

    public int currentMatchId;
    public int currentPlayerId;
    private bool isInitialized = false;

    private void Awake() {
        if (gridManager == null) gridManager = FindFirstObjectByType<GridManager>();
        if (turnManager == null) turnManager = FindFirstObjectByType<BattleTurnManager>();
        if (shipPlacementManager == null) shipPlacementManager = FindFirstObjectByType<ShipPlacementController>();
        EnsureComponents();
    }

    private void EnsureComponents() {
        if (FindFirstObjectByType<AudioListenerJanitor>() == null) new GameObject("Janitor").AddComponent<AudioListenerJanitor>();
        if (LevelConfigClient.Instance == null) gameObject.AddComponent<LevelConfigClient>();
        if (MatchApiClient.Instance == null) gameObject.AddComponent<MatchApiClient>();
        if (SignalRMatchClient.Instance == null) gameObject.AddComponent<SignalRMatchClient>();
    }

    private void Start() {
        Debug.Log("<color=yellow>[BattleManager] Awake and Starting...</color>");
        StartCoroutine(SubscribeToEvents());
        Invoke(nameof(ForceSyncFromHub), 1.0f);
    }

    private IEnumerator SubscribeToEvents() {
        yield return new WaitUntil(() => SignalRMatchClient.Instance != null);
        SignalRMatchClient.Instance.OnGameStateReceived += (s) => UpdateFromSignalR(s);
    }

    private void ForceSyncFromHub() {
        if (MatchHubManager.Instance?.LastGameState != null) {
            Debug.Log("[BattleManager] Initial state detected in MatchHub. Syncing...");
            UpdateFromHub(MatchHubManager.Instance.LastGameState);
        } else {
            Debug.LogWarning("[BattleManager] MatchHub LastGameState is NULL.");
        }
    }

    public void UpdateFromHub(ShipCombatVR.VRLink.Core.GameStateResponse state) {
        if (state == null) return;
        currentMatchId = state.matchId;
        currentPlayerId = state.yourPlayerId;
        StartCoroutine(InitRoutineHub(state));
    }

    public void UpdateFromSignalR(global::GameStateResponse state) {
        // Implement logic for global state if needed
    }

    private IEnumerator InitRoutineHub(ShipCombatVR.VRLink.Core.GameStateResponse state) {
        bool done = false;
        LevelConfigClient.Instance.GetLevelConfig(state.levelId, (cfg) => {
            if (cfg != null && gridManager != null) gridManager.InitializeGrid(cfg.boardSize);
            done = true;
        });
        yield return new WaitUntil(() => done);
        isInitialized = true;
        
        if (turnManager != null) {
            turnManager.SetTurn(state.turnPlayerId == currentPlayerId ? BattleTurn.Player : BattleTurn.Enemy);
            turnManager.ChangeGameState(state.status == "Playing" ? GameState.Battle : GameState.GameOver);
        }

        if (shipPlacementManager != null) shipPlacementManager.ClearShips();
        
        // CRITICAL LOGGING
        int myShips = (state.myBoard != null && state.myBoard.placedShips != null) ? state.myBoard.placedShips.Count : -1;
        int enemyShips = (state.opponentBoard != null && state.opponentBoard.placedShips != null) ? state.opponentBoard.placedShips.Count : -1;
        Debug.Log($"<color=cyan>[BattleManager] Syncing Match {state.matchId}. My Ships: {myShips}, Enemy Ships: {enemyShips}</color>");

        if (state.myBoard != null) RenderBoardHub(0, state.myBoard);
        if (state.opponentBoard != null) RenderBoardHub(1, state.opponentBoard);
        
        Debug.Log("<color=cyan>[BattleManager] Sync Success Processed.</color>");
    }

    private void RenderBoardHub(int ownerId, ShipCombatVR.VRLink.Core.BoardState board) {
        if (board == null) return;
        if (shipPlacementManager != null && board.placedShips != null) {
            Debug.Log($"[BattleManager] Calling RenderShipsFromData for Owner {ownerId} with {board.placedShips.Count} ships.");
            shipPlacementManager.RenderShipsFromData(ownerId, board.placedShips);
        }
        if (gridManager != null && board.grid != null) {
            foreach (var cell in board.grid)
                gridManager.UpdateCellVisual(ownerId, cell.x, cell.y, cell.status);
        }
    }

    public void ProcessShootInput(Ray ray) {
        if (!isInitialized) { Debug.LogWarning("[BattleManager] Shoot ignored: Grid not initialized."); return; }
        if (turnManager?.currentBattleTurn != BattleTurn.Player) { 
            Debug.LogWarning($"[BattleManager] Not your turn! Current turn: {turnManager?.currentBattleTurn}"); 
            return; 
        }

        if (Physics.Raycast(ray, out RaycastHit hit)) {
            if (gridManager.GetGridPosition(hit.point, out int owner, out int x, out int y)) {
                if (owner == 1) FireAt(x, y);
                else Debug.LogWarning("[BattleManager] You clicked your own board!");
            } else {
                Debug.LogWarning($"[BattleManager] Ray hit '{hit.collider.name}' but not a grid cell.");
            }
        } else {
            Debug.LogWarning("[BattleManager] Ray missed everything.");
        }
    }

    private void FireAt(int x, int y) {
        if (gridManager.WasShot(1, x, y)) { Debug.LogWarning("[BattleManager] Already shot there!"); return; }
        Debug.Log($"<color=orange>[Fire] Requesting shot at ({x},{y}) Match {currentMatchId}</color>");
        MatchApiClient.Instance.FireAt(currentMatchId, currentPlayerId, x, y);
    }
}
