using UnityEngine;
using System.Collections.Generic;
using ShipCombatVR.VRLink.Core;

namespace ShipCombatVR.VRLink.Core
{
    public class MultiPlayerSyncManager : MonoBehaviour
    {
        public static MultiPlayerSyncManager Instance { get; private set; }

        [Header("References")]
        public GridManager gridManager;
        public ShipPlacementController shipPlacementManager;

        private void Awake()
        {
            if (Instance == null) Instance = this;
            else Destroy(gameObject);
        }

        public void SyncWithServerState()
        {
            if (MatchHubManager.Instance == null || MatchHubManager.Instance.LastGameState == null) return;

            var state = MatchHubManager.Instance.LastGameState;
            if (gridManager == null) gridManager = FindFirstObjectByType<GridManager>();
            if (shipPlacementManager == null) shipPlacementManager = FindFirstObjectByType<ShipPlacementController>();

            if (gridManager == null || shipPlacementManager == null) return;

            var battleManager = FindFirstObjectByType<BattleManager>();
            if (battleManager != null)
            {
                battleManager.UpdateFromHub(state);
            }
            else
            {
                ClearScene();
                if (state.myBoard != null) RenderBoardData(0, state.myBoard);
                if (state.opponentBoard != null) RenderBoardData(1, state.opponentBoard);
            }
        }

        private void RenderBoardData(int ownerId, BoardState board)
        {
            if (board == null) return;

            if (board.grid != null)
            {
                foreach (var cell in board.grid)
                {
                    gridManager.UpdateCellVisual(ownerId, cell.x, cell.y, cell.status);
                }
            }

            if (board.placedShips != null && shipPlacementManager != null)
            {
                shipPlacementManager.RenderShipsFromData(ownerId, board.placedShips);
            }
        }

        private void ClearScene()
        {
            if (gridManager == null) return;
            foreach (Transform child in gridManager.transform)
            {
                if (child.name.StartsWith("Marker_")) Destroy(child.gameObject);
            }
            if (shipPlacementManager != null) shipPlacementManager.ClearShips();
        }
    }
}
