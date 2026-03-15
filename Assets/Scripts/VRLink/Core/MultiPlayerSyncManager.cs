using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using ShipCombatVR.VRLink.Core;

namespace ShipCombatVR.VRLink.Core
{
    public class MultiPlayerSyncManager : MonoBehaviour
    {
        public static MultiPlayerSyncManager Instance { get; private set; }

        [Header("References")]
        public GridManager gridManager;
        public List<GameObject> shipPrefabs;

        [Header("Settings")]
        public bool autoSyncOnStart = true;

        private void Awake()
        {
            if (Instance == null) Instance = this;
            else Destroy(gameObject);
        }

        private void Start()
        {
            if (autoSyncOnStart)
            {
                SyncWithServerState();
            }
        }

        public void SyncWithServerState()
        {
            if (MatchHubManager.Instance == null || MatchHubManager.Instance.LastGameState == null)
            {
                Debug.LogWarning("[SyncManager] No GameState found to sync.");
                return;
            }

            var state = MatchHubManager.Instance.LastGameState;
            Debug.Log($"[SyncManager] Syncing Match {state.matchId}. Turn: {state.turnPlayerId}");

            if (gridManager == null) gridManager = FindFirstObjectByType<GridManager>();
            if (gridManager == null)
            {
                Debug.LogError("[SyncManager] GridManager not found in scene!");
                return;
            }

            // 1. Khởi tạo lại Grid
            gridManager.InitializeGrid();

            // 2. Xóa các tàu và marker cũ nếu có (đề phòng sync lại)
            ClearScene();

            // 3. Hiển thị tàu của tôi (Player Grid - Owner 0)
            if (state.myBoard != null && state.myBoard.ships != null)
            {
                foreach (var shipData in state.myBoard.ships)
                {
                    PlaceShipInScene(0, shipData);
                }
                
                foreach (var shot in state.myBoard.shots)
                {
                    ShowShotMarker(0, shot.x, shot.y, shot.isHit);
                }
            }

            // 4. Hiển thị tàu của đối thủ (Enemy Grid - Owner 1)
            // Lưu ý: Thường chỉ hiện tàu đối thủ khi đã chìm (isSunk) hoặc ta bắn trúng
            if (state.opponentBoard != null && state.opponentBoard.ships != null)
            {
                foreach (var shipData in state.opponentBoard.ships)
                {
                    // Chỉ hiện tàu đối thủ nếu nó đã bị chìm hoặc server cho phép thấy
                    if (shipData.isSunk)
                    {
                        PlaceShipInScene(1, shipData);
                    }
                }

                foreach (var shot in state.opponentBoard.shots)
                {
                    ShowShotMarker(1, shot.x, shot.y, shot.isHit);
                }
            }
        }

        private void PlaceShipInScene(int ownerId, ShipData data)
        {
            GameObject prefab = FindPrefabForType(data.type, data.size);
            if (prefab == null)
            {
                Debug.LogWarning($"[SyncManager] Prefab not found for ship type: {data.type}, size: {data.size}");
                return;
            }

            GameObject shipObj = Instantiate(prefab);
            ShipComponent shipComp = shipObj.GetComponent<ShipComponent>();
            
            // Ép kích thước model theo cell size
            AdjustShipScale(shipObj, data.size);

            GridManager.Orientation orientation = data.isHorizontal ? GridManager.Orientation.Horizontal : GridManager.Orientation.Vertical;
            
            if (!gridManager.PlaceShip(ownerId, shipComp, data.x, data.y, orientation))
            {
                Debug.LogError($"[SyncManager] Failed to place ship {data.type} at {data.x},{data.y}");
                Destroy(shipObj);
                return;
            }

            // Nếu là tàu đối thủ và chưa chìm, ẩn renderer đi (phòng hờ)
            if (ownerId == 1 && !data.isSunk)
            {
                foreach (var r in shipObj.GetComponentsInChildren<Renderer>()) r.enabled = false;
            }
            
            // Nếu đã chìm, áp dụng hiệu ứng chìm (màu đen)
            if (data.isSunk)
            {
                shipComp.currentHealth = 0;
                // Force call visual update for sunk ship
                shipComp.TakeDamage(); 
            }
            else
            {
                shipComp.currentHealth = data.health;
            }
        }

        private void ShowShotMarker(int ownerId, int x, int y, bool isHit)
        {
            gridManager.MarkShot(ownerId, x, y);
            
            GameObject marker = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            marker.name = $"Marker_{ownerId}_{x}_{y}_{(isHit ? "Hit" : "Miss")}";
            marker.tag = "Marker"; // Dùng để ClearScene
            
            Destroy(marker.GetComponent<SphereCollider>());

            Vector3 basePos = gridManager.GetWorldPosition(ownerId, x, y, 1, GridManager.Orientation.Horizontal);
            marker.transform.position = basePos + gridManager.transform.up * (gridManager.cellSize * 0.15f);
            marker.transform.localScale = Vector3.one * (gridManager.cellSize * 0.45f);

            Renderer r = marker.GetComponent<Renderer>();
            if (r != null)
            {
                Material mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                Color markerColor = isHit ? Color.red : Color.white;
                mat.SetColor("_BaseColor", markerColor);
                if (isHit)
                {
                    mat.EnableKeyword("_EMISSION");
                    mat.SetColor("_EmissionColor", Color.red * 2f);
                }
                r.material = mat;
            }
        }

        private GameObject FindPrefabForType(string type, int size)
        {
            // Tìm prefab dựa trên size trước (vì tên prefab trong project theo size)
            foreach (var p in shipPrefabs)
            {
                if (p == null) continue;
                var comp = p.GetComponent<ShipComponent>();
                if (comp != null && comp.length == size) return p;
            }
            return shipPrefabs.Count > 0 ? shipPrefabs[0] : null;
        }

        private void AdjustShipScale(GameObject shipObj, int tileLength)
        {
            Bounds localBounds = gridManager.GetLocalBounds(shipObj);
            float modelLength = Mathf.Max(localBounds.size.x, localBounds.size.z);
            if (modelLength < 0.1f) modelLength = 1.0f;
            
            float baseScale = (tileLength * gridManager.cellSize / modelLength);
            shipObj.transform.localScale = Vector3.one * baseScale;

            if (tileLength == 5) // Fix đặc biệt cho HeavyBattleship
            {
                Vector3 currentScale = shipObj.transform.localScale;
                currentScale.x *= 0.8f;
                shipObj.transform.localScale = currentScale;
            }
        }

        private void ClearScene()
        {
            // Xóa tất cả các tàu hiện có
            var ships = FindObjectsByType<ShipComponent>(FindObjectsSortMode.None);
            foreach (var s in ships)
            {
                if (s.gameObject.scene.name != "DontDestroyOnLoad")
                    Destroy(s.gameObject);
            }

            // Xóa tất cả marker
            var markers = GameObject.FindGameObjectsWithTag("Marker");
            foreach (var m in markers) Destroy(m);
        }
    }
}
