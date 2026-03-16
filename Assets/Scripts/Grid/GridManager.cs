using UnityEngine;
using System.Collections.Generic;

public class GridManager : MonoBehaviour
{
    public int gridSize = 10;
    public float cellSize = 8f;
    public float gridSpacing = 20f; 
    public float shipVerticalOffset = 0.5f;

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

        if (playerCamera != null) {
            Vector3 worldCenter = transform.TransformPoint(new Vector3(centerOffset, 0, centerOffset));
            playerCamera.transform.position = worldCenter + transform.up * 150f;
            playerCamera.transform.rotation = Quaternion.LookRotation(-transform.up, transform.forward);
            if (playerCamera.orthographic) playerCamera.orthographicSize = gridFullSize * 0.65f;
        }

        if (enemyCamera != null) {
            float grid1OffsetX = (gridSize * cellSize + gridSpacing);
            Vector3 worldCenter = transform.TransformPoint(new Vector3(grid1OffsetX + centerOffset, 0, centerOffset));
            enemyCamera.transform.position = worldCenter + transform.up * 150f;
            enemyCamera.transform.rotation = Quaternion.LookRotation(-transform.up, transform.forward);
            if (enemyCamera.orthographic) enemyCamera.orthographicSize = gridFullSize * 0.65f;
        }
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

    public Vector3 GetWorldPosition(int ownerId, int x, int y, int length, Orientation orientation)
    {
        float gridOffsetX = ownerId * (gridSize * cellSize + gridSpacing);
        Vector3 localPos = new Vector3(gridOffsetX + x * cellSize, 0, y * cellSize);
        return transform.TransformPoint(localPos) + transform.up * shipVerticalOffset;
    }

    public bool GetGridPosition(Vector3 worldPosition, out int ownerId, out int x, out int y)
    {
        Vector3 localPos = transform.InverseTransformPoint(worldPosition);
        float totalWidthPerGrid = (gridSize * cellSize) + gridSpacing;
        ownerId = Mathf.FloorToInt((localPos.x + cellSize / 2f) / totalWidthPerGrid);
        float gridLocalX = localPos.x - (ownerId * totalWidthPerGrid);
        x = Mathf.FloorToInt((gridLocalX + cellSize / 2f) / cellSize);
        y = Mathf.FloorToInt((localPos.z + cellSize / 2f) / cellSize);
        return ownerId >= 0 && ownerId < 2 && x >= 0 && x < gridSize && y >= 0 && y < gridSize;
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
                    tile.transform.localPosition = new Vector3(offset + x * cellSize, 0, y * cellSize);
                    tile.transform.localScale = Vector3.one * (cellSize / 10f) * 0.95f;
                }
            }
        }
    }

    private void ClearVisualGrid() {
        foreach (Transform child in transform) if (child.name.StartsWith("Tile_") || child.name.StartsWith("Marker_")) Object.Destroy(child.gameObject);
        activeMarkers.Clear();
    }

    public enum Orientation { Horizontal, Vertical }
}
