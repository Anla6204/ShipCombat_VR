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

    [Header("Persistent Marker Prefabs (Dấu mốc ở lại)")]
    public GameObject hitPersistentPrefab;
    public GameObject missPersistentPrefab;
    public GameObject sunkPersistentPrefab;

    [Header("One-Shot Visual Effects (Hiệu ứng biến mất)")]
    public GameObject hitEffectPrefab;
    public GameObject missEffectPrefab;
    public GameObject sunkEffectPrefab;

    [Header("Legacy/Fallback (Gán nếu dùng tên cũ)")]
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

    [Header("Sound Effects (Âm thanh)")]
    public AudioClip hitSound;
    public AudioClip missSound;
    public AudioClip sunkSound;
    [Range(0f, 1f)] public float soundVolume = 0.7f;

    public void UpdateCellVisual(int ownerId, int x, int y, string status)
    {
        if (status == "Ship") return;
        string key = $"{ownerId}_{x}_{y}";

        // 1. Remove existing persistent marker if status changed
        bool isNewStatus = true;
        if (activeMarkers.TryGetValue(key, out GameObject existing)) {
            if (existing != null && existing.name.Contains(status)) {
                isNewStatus = false; // Status hasn't changed, don't replay effects/sounds
                return;
            }
            if (existing != null) Object.Destroy(existing);
            activeMarkers.Remove(key);
        }

        Vector3 pos = GetWorldPosition(ownerId, x, y, 1, Orientation.Horizontal);
        
        // Calculate dynamic scale based on current cellSize
        float markerScale = cellSize * 0.6f;

        // SPECIAL HANDLING FOR SUNK:
        if (status == "Sunk")
        {
            pos += Vector3.up * 2.0f;
            markerScale = cellSize * 0.85f;
        }
        else if (status == "Hit")
        {
            pos += Vector3.up * 1.0f;
        }

        // 2. Play Sound (Only if it's a new event, not just a sync/redraw)
        if (isNewStatus) {
            AudioClip clip = (status == "Hit") ? hitSound : (status == "Miss") ? missSound : (status == "Sunk") ? sunkSound : null;
            if (clip != null) {
                // Play sound at the location of the impact
                AudioSource.PlayClipAtPoint(clip, pos, soundVolume);
            }
        }

        // 3. Instantiate One-Shot Visual Effect (Explosion/Splash)
        GameObject effectPrefab = (status == "Hit") ? hitEffectPrefab : 
                                  (status == "Miss") ? missEffectPrefab : 
                                  (status == "Sunk") ? sunkEffectPrefab : null;
        if (effectPrefab != null) {
            GameObject effect = Object.Instantiate(effectPrefab, pos, Quaternion.identity);
            effect.transform.localScale = Vector3.one * markerScale;
        }

        // 4. Instantiate Persistent Marker (The one that stays)
        GameObject markerPrefab = (status == "Hit") ? hitPersistentPrefab : 
                                  (status == "Miss") ? missPersistentPrefab : 
                                  (status == "Sunk") ? sunkPersistentPrefab : null;

        if (markerPrefab == null)
        {
            markerPrefab = (status == "Hit") ? hitMarkerPrefab : 
                           (status == "Miss") ? missMarkerPrefab : 
                           (status == "Sunk") ? sunkMarkerPrefab : null;
        }

        if (markerPrefab != null) {
            GameObject marker = Object.Instantiate(markerPrefab, pos, transform.rotation, transform);
            marker.name = $"Marker_{status}_{key}";
            marker.transform.localScale = Vector3.one * markerScale;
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
