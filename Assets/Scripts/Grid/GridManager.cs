using UnityEngine;
using System.Collections.Generic;

public class GridManager : MonoBehaviour
{
    public int gridSize = 10;
    public float cellSize = 8f;
    public float gridSpacing = 40f; 
    public float shipVerticalOffset = 0.5f; 

    [Header("Camera References")]
    public Camera playerCamera;
    public Camera enemyCamera;

    [System.Serializable]
    public class CellEffectSettings
    {
        public GameObject persistentMarker; 
        public GameObject oneShotVFX;       
        public AudioClip sound;              
    }

    [Header("Effect Settings (Cài đặt hiệu ứng)")]
    public CellEffectSettings hit;
    public CellEffectSettings miss;
    public CellEffectSettings sunk;
    [Range(0f, 1f)] public float soundVolume = 0.7f;

    [Header("Ocean Sync (Đồng bộ ngoài biển)")]
    public Transform oceanWorldAnchor; 
    public float oceanScaleMultiplier = 1.0f;

    private Dictionary<string, GameObject> activeMarkers = new Dictionary<string, GameObject>();
    private Dictionary<string, string> cellStatuses = new Dictionary<string, string>();
    private Dictionary<string, float> lastEffectPlayTime = new Dictionary<string, float>();
    private AudioSource audioSource;
    private const float EFFECT_THROTTLE_TIME = 0.2f; 

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f; 
    }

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
            Vector3 localCenter = new Vector3(centerOffset, 0, centerOffset);
            playerCamera.transform.position = transform.TransformPoint(localCenter) + Vector3.up * 100f;
            playerCamera.transform.rotation = Quaternion.Euler(90, 0, 0);
            if (playerCamera.orthographic) playerCamera.orthographicSize = gridFullSize * 0.7f;
        }

        if (enemyCamera != null) {
            float grid1OffsetX = (gridSize * cellSize + gridSpacing);
            Vector3 localCenter = new Vector3(grid1OffsetX + centerOffset, 0, centerOffset);
            enemyCamera.transform.position = transform.TransformPoint(localCenter) + Vector3.up * 100f;
            enemyCamera.transform.rotation = Quaternion.Euler(90, 0, 0);
            if (enemyCamera.orthographic) enemyCamera.orthographicSize = gridFullSize * 0.7f;
        }
    }

    public Vector3 GetWorldPosition(int ownerId, int x, int y, int length, Orientation orientation)
    {
        float gridOffsetX = ownerId * (gridSize * cellSize + gridSpacing);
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
        y = (gridSize - 1) - Mathf.RoundToInt(localPos.z / cellSize);
        return ownerId >= 0 && ownerId < 2 && x >= 0 && x < gridSize && y >= 0 && y < gridSize;
    }

    [Header("Layer Settings (Cấu hình lớp hiển thị)")]
    [Tooltip("Layer dành cho Marker chỉ hiện trên Monitor (VD: Layer Grid)")]
    public int monitorLayer = 0; 
    [Tooltip("Layer dành cho VFX và Marker Sunk hiện ở cả 2 nơi (VD: Default)")]
    public int worldLayer = 0;

    public void UpdateCellVisual(int ownerId, int x, int y, string status, bool playEffects = true)
    {
        if (status == "Ship" || string.IsNullOrEmpty(status)) return;
        string key = $"{ownerId}_{x}_{y}";

        if (cellStatuses.TryGetValue(key, out string oldStatus)) {
            if (oldStatus == status) return; 
        }
        cellStatuses[key] = status;

        if (activeMarkers.TryGetValue(key, out GameObject existing)) {
            if (existing != null) Object.Destroy(existing);
            activeMarkers.Remove(key);
        }

        CellEffectSettings settings = (status == "Hit") ? hit : (status == "Miss") ? miss : (status == "Sunk") ? sunk : null;
        if (settings == null) return;

        Vector3 pos = GetWorldPosition(ownerId, x, y, 1, Orientation.Horizontal);
        float markerScale = cellSize * 0.6f;

        if (status == "Sunk") {
            pos += Vector3.up * 2.0f;
            markerScale = cellSize * 0.85f;
        } else if (status == "Hit") {
            pos += Vector3.up * 1.0f;
        }

        bool canPlayGlobalEffect = false;
        float lastTime = 0;
        lastEffectPlayTime.TryGetValue(status, out lastTime);
        if (Time.time - lastTime > EFFECT_THROTTLE_TIME) {
            canPlayGlobalEffect = true;
            lastEffectPlayTime[status] = Time.time;
        }

        // 1. Play Sound & VFX (Sync to Ocean)
        if (playEffects && canPlayGlobalEffect) {
            if (settings.sound != null && audioSource != null) {
                audioSource.PlayOneShot(settings.sound, soundVolume);
            }
            if (settings.oneShotVFX != null) {
                // Hiệu ứng trên Monitor
                GameObject vfx = Object.Instantiate(settings.oneShotVFX, pos, Quaternion.identity);
                vfx.transform.localScale = Vector3.one * markerScale;
                SetLayerRecursively(vfx, worldLayer); // VFX luôn hiện ở cả 2

                if (oceanWorldAnchor != null) {
                    // Hiệu ứng ngoài biển
                    Vector3 relativePos = transform.InverseTransformPoint(pos);
                    Vector3 seaPos = oceanWorldAnchor.TransformPoint(relativePos * oceanScaleMultiplier);
                    GameObject seaVfx = Object.Instantiate(settings.oneShotVFX, seaPos, Quaternion.identity);
                    seaVfx.transform.localScale = Vector3.one * markerScale * oceanScaleMultiplier;
                    SetLayerRecursively(seaVfx, worldLayer);
                }
            }
            if (BattleHUDManager.Instance != null) {
                BattleHUDManager.Instance.ShowEventMessage(status.ToUpper());
            }
        }

        // 2. Persistent Marker (Selective Sync)
        if (settings.persistentMarker != null) {
            // Spawn trên Monitor
            GameObject marker = Object.Instantiate(settings.persistentMarker, pos, transform.rotation, transform);
            marker.name = $"Marker_{status}_{key}";
            marker.transform.localScale = Vector3.one * markerScale;
            
            // Hit/Miss thì gán MonitorLayer, Sunk thì gán WorldLayer
            int targetLayer = (status == "Sunk") ? worldLayer : monitorLayer;
            SetLayerRecursively(marker, targetLayer);
            
            activeMarkers[key] = marker;

            // ĐỒNG BỘ SUNK (LỬA) RA BIỂN:
            // Chỉ đồng bộ Marker nếu là trạng thái Sunk (vì lửa tàu cháy cần hiện ngoài biển)
            if (status == "Sunk" && oceanWorldAnchor != null) {
                Vector3 relativePos = transform.InverseTransformPoint(pos);
                Vector3 seaPos = oceanWorldAnchor.TransformPoint(relativePos * oceanScaleMultiplier);
                GameObject seaMarker = Object.Instantiate(settings.persistentMarker, seaPos, transform.rotation, oceanWorldAnchor);
                seaMarker.transform.localScale = Vector3.one * markerScale * oceanScaleMultiplier;
                SetLayerRecursively(seaMarker, worldLayer);
            }
        }
    }

    private void SetLayerRecursively(GameObject obj, int newLayer)
    {
        obj.layer = newLayer;
        foreach (Transform child in obj.transform) {
            SetLayerRecursively(child.gameObject, newLayer);
        }
    }

    public bool WasShot(int ownerId, int x, int y) => cellStatuses.ContainsKey($"{ownerId}_{x}_{y}");

    public void GenerateVisualGrid()
    {
        for (int id = 0; id < 2; id++) {
            float offset = id * (gridSize * cellSize + gridSpacing);
            for (int x = 0; x < gridSize; x++) {
                for (int y = 0; y < gridSize; y++) {
                    GameObject tile = GameObject.CreatePrimitive(PrimitiveType.Plane);
                    tile.name = $"Tile_{id}_{x}_{y}";
                    tile.transform.parent = this.transform;
                    tile.transform.localPosition = new Vector3(offset + x * cellSize, 0, (gridSize - 1 - y) * cellSize);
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
        cellStatuses.Clear();
        lastEffectPlayTime.Clear();
    }

    public enum Orientation { Horizontal, Vertical }
}

