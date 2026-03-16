using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using ShipCombatVR.VRLink.Core;

public class ShipPlacementController : MonoBehaviour
{
    public GridManager gridManager;
    
    [Header("Tên Prefab tàu phải trùng với modelCode từ server")]
    public List<GameObject> shipPrefabs = new List<GameObject>();

    [Header("Cấu hình tỉ lệ")]
    public float modelBaseSize = 1.0f; // Kích thước cơ sở của 1 ô trong prefab (mặc định là 1 unit)

    [Header("Cấu hình xoay")]
    public float shipRotationOffset = 0f; // Góc bù để sửa lỗi Ngang/Dọc (ví dụ: -90 hoặc 90)

    private Dictionary<string, GameObject> activeShips = new Dictionary<string, GameObject>();

    private void Awake()
    {
        if (gridManager == null) gridManager = FindFirstObjectByType<GridManager>();
    }

    private void Start() { this.enabled = false; }

    public void RenderShipsFromData(int ownerId, List<global::PlacedShipDto> ships)
    {
        if (ships == null || gridManager == null) return;
        Debug.Log($"[ShipSpawn] Owner {ownerId}: Processing {ships.Count} ships.");

        foreach (var ship in ships)
        {
            string key = $"{ownerId}_{ship.modelCode}_{ship.x}_{ship.y}";
            if (activeShips.ContainsKey(key)) continue;

            GameObject prefab = shipPrefabs.Find(p => p != null && p.name == ship.modelCode);
            if (prefab == null && shipPrefabs.Count > 0) prefab = shipPrefabs[0];

            if (prefab != null)
            {
                // 1. Position from anchor
                Vector3 worldPos = gridManager.GetWorldPosition(ownerId, ship.x, ship.y, 1, GridManager.Orientation.Horizontal);

                // 2. Initial Setup and Rotation Fix
                float rotationFix = 0f;
                ShipComponent prefabSc = prefab.GetComponent<ShipComponent>();
                if (prefabSc != null && prefabSc.orientation == GridManager.Orientation.Vertical)
                {
                    rotationFix = 90f;
                }

                // Match Unity orientation to Web/Server orientation
                float serverRot = ship.rotation;
                float finalUnityRotation = (180f - serverRot + shipRotationOffset + rotationFix) % 360f;

                Quaternion worldRot = gridManager.transform.rotation * Quaternion.Euler(0, finalUnityRotation, 0);
                
                // 3. Instantiate
                GameObject instance = Instantiate(prefab, worldPos, worldRot, gridManager.transform);
                instance.name = $"Ship_{key}";
                
                // 4. FIX PHYSICS - Disable all rigidbodies on root and children to prevent falling
                foreach (var rb in instance.GetComponentsInChildren<Rigidbody>(true)) {
                    rb.useGravity = false;
                    rb.isKinematic = true;
                    rb.linearVelocity = Vector3.zero;
                    rb.angularVelocity = Vector3.zero;
                }

                // Disable any buoyancy scripts that might try to move the ship
                var buoyancy = instance.GetComponentInChildren<BuoyancyOnWater>();
                if (buoyancy != null) buoyancy.enabled = false;

                // 5. SCALE TO MATCH GRID
                ShipComponent sc = instance.GetComponent<ShipComponent>();
                int shipLength = (sc != null) ? sc.length : 1;
                
                Quaternion originalRot = instance.transform.rotation;
                instance.transform.rotation = Quaternion.identity;
                Vector3 naturalSize = GetNativeSize(instance);
                instance.transform.rotation = originalRot;

                float targetLength = shipLength * gridManager.cellSize;
                bool isLongerOnZ = naturalSize.z >= naturalSize.x;
                float modelLen = isLongerOnZ ? naturalSize.z : naturalSize.x;

                float scaleFactor = (targetLength / modelLen) * modelBaseSize;
                instance.transform.localScale = Vector3.one * scaleFactor;

                // 6. OFFSET POSITION (Match Server Anchor)
                if (shipLength > 1)
                {
                    // Tự động tính anchorIndex dựa trên quy tắc floor(length/2)
                    // Tàu 3 -> 1, Tàu 5 -> 2, Tàu 2 -> 1, Tàu 4 -> 2
                    int anchorIndex = shipLength / 2; 

                    // Tính toán offset để đưa tâm tàu về đúng vị trí anchor
                    // Công thức: Center = Anchor - ((Length-1)/2 - AnchorIndex) * forward
                    // Vì transform.forward hướng về mũi tàu (index 0)
                    float cellOffsetFromAnchorToCenter = ((shipLength - 1) / 2.0f) - anchorIndex;
                    Vector3 forwardDir = instance.transform.forward; 
                    
                    // Trừ đi offset thay vì cộng để bù lại hướng của transform.forward (Bow)
                    instance.transform.position -= forwardDir * (cellOffsetFromAnchorToCenter * gridManager.cellSize);
                    
                    Debug.Log($"[ShipSpawn] {ship.modelCode} Length {shipLength}, Anchor {anchorIndex}, Offset {cellOffsetFromAnchorToCenter} -> Aligned.");
                }

                if (ship.isSunk) ApplySunkMaterial(instance);
                activeShips[key] = instance;
                Debug.Log($"<color=cyan>[ShipSpawn] {ship.modelCode} (Len:{shipLength}) at ({ship.x},{ship.y}) Sunk:{ship.isSunk}</color>");
            }
        }
    }

    private void ApplySunkMaterial(GameObject ship)
    {
        ShipComponent sc = ship.GetComponent<ShipComponent>();
        if (sc != null) sc.currentHealth = 0;

        foreach (var r in ship.GetComponentsInChildren<Renderer>(true))
        {
            if (r.gameObject.name.Contains("Tile") || r.gameObject.name.Contains("Marker")) continue;

            Material[] mats = r.materials;
            for (int i = 0; i < mats.Length; i++)
            {
                if (mats[i].HasProperty("_BaseColor")) mats[i].SetColor("_BaseColor", Color.black);
                else if (mats[i].HasProperty("_Color")) mats[i].color = Color.black;
                
                if (mats[i].HasProperty("_EmissiveColor")) mats[i].SetColor("_EmissiveColor", Color.black);
            }
            r.materials = mats;
        }
    }

    private Vector3 GetNativeSize(GameObject target)
    {
        Renderer[] renderers = target.GetComponentsInChildren<Renderer>(true);
        if (renderers.Length == 0) return Vector3.one;
        
        Bounds b = new Bounds();
        bool first = true;
        foreach (var r in renderers)
        {
            if (!(r is MeshRenderer) && !(r is SkinnedMeshRenderer)) continue;
            
            Bounds rb = r.bounds;
            Vector3 localMin = target.transform.InverseTransformPoint(rb.min);
            Vector3 localMax = target.transform.InverseTransformPoint(rb.max);
            
            if (first) { b = new Bounds(localMin, Vector3.zero); b.Encapsulate(localMax); first = false; }
            else { b.Encapsulate(localMin); b.Encapsulate(localMax); }
        }
        return b.size;
    }

    public void RenderShipsFromData(int ownerId, List<ShipCombatVR.VRLink.Core.PlacedShipDto> ships)
    {
        if (ships == null) return;
        var converted = new List<global::PlacedShipDto>();
        foreach(var s in ships) converted.Add(new global::PlacedShipDto { 
            modelCode = s.modelCode, x = s.x, y = s.y, rotation = s.rotation, isSunk = s.isSunk 
        });
        RenderShipsFromData(ownerId, converted);
    }

    public void ClearShips()
    {
        foreach (var s in activeShips.Values) if (s != null) Destroy(s);
        activeShips.Clear();
    }

    public void LoadShips(List<global::LevelConfig> levels) { } 
    public void ProcessPlacement(Ray r, bool rot, bool place) { }
}
