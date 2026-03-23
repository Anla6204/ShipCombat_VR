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

    private int lastInitializedLevelId = -1;
    private bool hasPerformedFirstSync = false;

    public void UpdateFromHub(ShipCombatVR.VRLink.Core.GameStateResponse state) {
        if (state == null) return;
        currentMatchId = state.matchId;
        currentPlayerId = state.yourPlayerId;

        // Chỉ Initialize Grid nếu levelId thay đổi hoặc chưa khởi tạo
        if (!isInitialized || lastInitializedLevelId != state.levelId) {
            StartCoroutine(InitRoutineHub(state));
        } else {
            // Cập nhật trạng thái trận đấu (không xóa Grid)
            UpdateMatchStateOnly(state, true);
        }
    }

    private IEnumerator InitRoutineHub(ShipCombatVR.VRLink.Core.GameStateResponse state) {
        isInitialized = false;
        lastInitializedLevelId = state.levelId;
        
        if (!isInitialized) {
            bool done = false;
        LevelConfigClient.Instance.GetLevelConfig(state.levelId, (cfg) => {
            if (cfg != null && gridManager != null) gridManager.InitializeGrid(cfg.boardSize);
            done = true;
        });
        yield return new WaitUntil(() => done);
        
        if (shipPlacementManager != null) shipPlacementManager.ClearShips();
        
        isInitialized = true;
        }
        UpdateMatchStateOnly(state, false); // Lần đầu sync không phát hiệu ứng
        hasPerformedFirstSync = true;

        Debug.Log("<color=cyan>[BattleManager] Match Grid Initialized and Synced.</color>");
    }

    private void UpdateMatchStateOnly(ShipCombatVR.VRLink.Core.GameStateResponse state, bool playEffects) {
        if (state == null) return;

        if (turnManager != null) {
            turnManager.SetTurn(state.turnPlayerId == currentPlayerId ? BattleTurn.Player : BattleTurn.Enemy);
            turnManager.ChangeGameState(state.status == "Playing" ? GameState.Battle : GameState.GameOver);
        }

        if (shipPlacementManager != null) {
            if (state.myBoard != null) shipPlacementManager.RenderShipsFromData(0, state.myBoard.placedShips);
            if (state.opponentBoard != null) shipPlacementManager.RenderShipsFromData(1, state.opponentBoard.placedShips);
        }

        if (gridManager != null) {
            if (state.myBoard != null && state.myBoard.grid != null) {
                foreach (var cell in state.myBoard.grid)
                    gridManager.UpdateCellVisual(0, cell.x, cell.y, cell.status, playEffects);
            }
            if (state.opponentBoard != null && state.opponentBoard.grid != null) {
                foreach (var cell in state.opponentBoard.grid)
                    gridManager.UpdateCellVisual(1, cell.x, cell.y, cell.status, playEffects);
            }
        }
    }

    public void UpdateFromSignalR(global::GameStateResponse state) {
        // Implement logic for global state if needed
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
