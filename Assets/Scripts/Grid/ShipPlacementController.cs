using UnityEngine;
using System.Collections.Generic;

public class ShipPlacementController : MonoBehaviour
{
    public GridManager gridManager;
    
    [Header("Tên Prefab tàu phải trùng với modelCode từ server")]
    public List<GameObject> shipPrefabs = new List<GameObject>();

    private Dictionary<string, GameObject> activeShips = new Dictionary<string, GameObject>();

    private void Start() { this.enabled = false; }

    public void RenderShipsFromData(int ownerId, List<global::PlacedShipDto> ships)
    {
        if (ships == null || gridManager == null) return;

        foreach (var ship in ships)
        {
            string key = $"{ownerId}_{ship.modelCode}_{ship.x}_{ship.y}";
            if (activeShips.ContainsKey(key)) continue;

            GameObject prefab = shipPrefabs.Find(p => p != null && p.name == ship.modelCode);
            
            if (prefab == null && shipPrefabs.Count > 0) {
                prefab = shipPrefabs[0];
            }

            if (prefab != null)
            {
                Vector3 worldPos = gridManager.GetWorldPosition(ownerId, ship.x, ship.y, 1, GridManager.Orientation.Horizontal);
                worldPos.y = gridManager.shipVerticalOffset;

                Quaternion worldRot = gridManager.transform.rotation * Quaternion.Euler(0, ship.rotation, 0);
                
                GameObject instance = Instantiate(prefab, worldPos, worldRot, gridManager.transform);
                instance.name = $"Ship_{key}";
                instance.transform.localScale = Vector3.one * (gridManager.cellSize / 8f);

                if (ship.isSunk) ApplySunkMaterial(instance);
                activeShips[key] = instance;
                Debug.Log($"<color=white>[ShipSpawn] Rendered {ship.modelCode} for Owner {ownerId} at ({ship.x},{ship.y})</color>");
            }
        }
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

    private void ApplySunkMaterial(GameObject ship)
    {
        foreach (var r in ship.GetComponentsInChildren<Renderer>())
            foreach (var m in r.materials)
                if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", Color.black);
                else if (m.HasProperty("_Color")) m.color = Color.black;
    }

    public void ClearShips()
    {
        foreach (var s in activeShips.Values) if (s != null) Destroy(s);
        activeShips.Clear();
    }

    public void LoadShips(List<global::LevelConfig> levels) { } 
    public void ProcessPlacement(Ray r, bool rot, bool place) { }
}
