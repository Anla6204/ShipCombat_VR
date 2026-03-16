using UnityEngine;
using System.Collections.Generic;

public class GridManager : MonoBehaviour
{
    public int gridSize = 10;
    public float cellSize = 8f;
    public float gridSpacing = 40f; 
    public float shipVerticalOffset = 0.5f; // Đã chỉnh để khớp với mực nước sau khi di chuyển GridManager

    [Header("Camera References")]
    public Camera playerCamera;
    public Camera enemyCamera;

    [Header("Marker Prefabs")]
    public GameObject hitMarkerPrefab;
    public GameObject missMarkerPrefab;
    public GameObject sunkMarkerPrefab;

    private Dictionary<string, GameObject> activeMarkers = new Dictionary<string, GameObject>();

    public void InitializeGrid(int size) 
    {
        this.gridSize = size;
        ClearVisualGrid();
        GenerateVisualGrid();
        CenterCameras();
    }

    private void CenterCameras()
    {
        if (playerCamera == null) playerCamera = GameObject.Find("Camera_PlayerGrid")?.GetComponent<Camera>();
        if (enemyCamera == null) enemyCamera = GameObject.Find("Camera_EnemyGrid")?.GetComponent<Camera>();

        float gridFullSize = gridSize * cellSize;
        float centerOffset = (gridFullSize - cellSize) / 2f;

        // Position for Player Grid (Owner 0)
        // We want (0,0) to be at Top-Left. 
        // In Unity, +Z is Forward (Top), +X is Right.
        if (playerCamera != null)
        {
            Vector3 localCenter = new Vector3(centerOffset, 0, centerOffset);
            Vector3 worldCenter = transform.TransformPoint(localCenter);
            playerCamera.transform.position = worldCenter + Vector3.up * 100f; // Height 100m
            playerCamera.transform.rotation = Quaternion.Euler(90, 0, 0); // Look straight down
            if (playerCamera.orthographic) playerCamera.orthographicSize = gridFullSize * 0.7f;
            Debug.Log($"[Grid] PlayerCamera centered at {playerCamera.transform.position}");
        }

        // Position for Enemy Grid (Owner 1)
        if (enemyCamera != null)
        {
            float grid1OffsetX = (gridSize * cellSize + gridSpacing);
            Vector3 localCenter = new Vector3(grid1OffsetX + centerOffset, 0, centerOffset);
            Vector3 worldCenter = transform.TransformPoint(localCenter);
            enemyCamera.transform.position = worldCenter + Vector3.up * 100f;
            enemyCamera.transform.rotation = Quaternion.Euler(90, 0, 0);
            if (enemyCamera.orthographic) enemyCamera.orthographicSize = gridFullSize * 0.7f;
            Debug.Log($"[Grid] EnemyCamera centered at {enemyCamera.transform.position}");
        }
    }

    public Vector3 GetWorldPosition(int ownerId, int x, int y, int length, Orientation orientation)
    {
        float gridOffsetX = ownerId * (gridSize * cellSize + gridSpacing);
        
        // Match web coordinate system: y=0 is TOP, y=max is BOTTOM.
        // In Unity, +Z is Forward/Up. So y=0 maps to highest Z.
        float localX = x * cellSize;
        float localZ = (gridSize - 1 - y) * cellSize; 
        
        Vector3 localPos = new Vector3(gridOffsetX + localX, 0, localZ);
        return transform.TransformPoint(localPos) + Vector3.up * shipVerticalOffset;
    }

    public bool GetGridPosition(Vector3 worldPosition, out int ownerId, out int x, out int y)
    {
        Vector3 localPos = transform.InverseTransformPoint(worldPosition);
        float totalWidthPerGrid = (gridSize * cellSize) + gridSpacing;
        
        ownerId = Mathf.FloorToInt((localPos.x + cellSize / 2f) / totalWidthPerGrid);
        float gridLocalX = localPos.x - (ownerId * totalWidthPerGrid);
        
        x = Mathf.RoundToInt(gridLocalX / cellSize);
        
        float localZ = localPos.z;
        // Invert back: y = (MaxIndex) - (Z units / cellSize)
        y = (gridSize - 1) - Mathf.RoundToInt(localZ / cellSize);

        return ownerId >= 0 && ownerId < 2 && x >= 0 && x < gridSize && y >= 0 && y < gridSize;
    }

    public void UpdateCellVisual(int ownerId, int x, int y, string status)
    {
        if (status == "Ship") return;
        string key = $"{ownerId}_{x}_{y}";
        if (activeMarkers.TryGetValue(key, out GameObject existing)) {
            if (existing != null && existing.name.Contains(status)) return;
            if (existing != null) Object.DestroyImmediate(existing);
            activeMarkers.Remove(key);
        }

        GameObject prefab = (status == "Hit") ? hitMarkerPrefab : (status == "Miss") ? missMarkerPrefab : (status == "Sunk") ? sunkMarkerPrefab : null;
        if (prefab != null) {
            Vector3 pos = GetWorldPosition(ownerId, x, y, 1, Orientation.Horizontal);
            GameObject marker = Object.Instantiate(prefab, pos, transform.rotation, transform);
            marker.name = $"Marker_{status}_{key}";
            activeMarkers[key] = marker;
        }
    }

    public bool WasShot(int ownerId, int x, int y) => activeMarkers.ContainsKey($"{ownerId}_{x}_{y}");

    public void GenerateVisualGrid()
    {
        for (int id = 0; id < 2; id++) {
            float offset = id * (gridSize * cellSize + gridSpacing);
            for (int x = 0; x < gridSize; x++) {
                for (int y = 0; y < gridSize; y++) {
                    GameObject tile = GameObject.CreatePrimitive(PrimitiveType.Plane);
                    tile.name = $"Tile_{id}_{x}_{y}";
                    tile.transform.parent = this.transform;
                    float localX = x * cellSize;
                    float localZ = (gridSize - 1 - y) * cellSize;
                    tile.transform.localPosition = new Vector3(offset + localX, 0, localZ);
                    tile.transform.localScale = Vector3.one * (cellSize / 10f) * 0.95f;
                }
            }
        }
    }

    private void ClearVisualGrid() {
        List<GameObject> toDestroy = new List<GameObject>();
        foreach (Transform child in transform) {
            if (child.name.StartsWith("Tile_") || child.name.StartsWith("Marker_") || child.name.StartsWith("Ship_")) 
                toDestroy.Add(child.gameObject);
        }
        foreach(var go in toDestroy) { if(Application.isPlaying) Object.Destroy(go); else Object.DestroyImmediate(go); }
        activeMarkers.Clear();
    }

    public enum Orientation { Horizontal, Vertical }
}
