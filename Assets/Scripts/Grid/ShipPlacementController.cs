using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class ShipPlacementController : MonoBehaviour
{
    public GridManager gridManager;
    public List<GameObject> shipPrefabs;
    
    private int currentShipIndex = 0;
    private GridManager.Orientation currentOrientation = GridManager.Orientation.Horizontal;
    private GameObject previewShip;

    void Start()
    {
        if (gridManager == null)
            gridManager = FindFirstObjectByType<GridManager>();
            
        UpdatePreview();
    }

    void Update()
    {
        if (gridManager == null) return;

        var keyboard = Keyboard.current;
        var mouse = Mouse.current;
        if (keyboard == null || mouse == null) return;

        // Toggle Orientation with 'R'
        if (keyboard.rKey.wasPressedThisFrame)
        {
            currentOrientation = (currentOrientation == GridManager.Orientation.Horizontal) ? 
                GridManager.Orientation.Vertical : GridManager.Orientation.Horizontal;
            UpdatePreview();
        }

        // Switch Ship with numbers 1-5
        for (int i = 0; i < shipPrefabs.Count; i++)
        {
            Key key = (Key)((int)Key.Digit1 + i);
            if (keyboard[key].wasPressedThisFrame)
            {
                currentShipIndex = i;
                UpdatePreview();
            }
        }

        // Mouse Raycast
        Vector2 mousePos = mouse.position.ReadValue();
        Ray ray = Camera.main.ScreenPointToRay(mousePos);
        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            if (gridManager.GetGridPosition(hit.point, out int x, out int y))
            {
                if (shipPrefabs == null || shipPrefabs.Count == 0 || currentShipIndex >= shipPrefabs.Count) return;

                GameObject currentPrefab = shipPrefabs[currentShipIndex];
                if (currentPrefab == null) return;

                ShipComponent shipCompOnPrefab = currentPrefab.GetComponent<ShipComponent>();
                if (shipCompOnPrefab == null) return;

                int length = shipCompOnPrefab.length;
                bool canPlace = gridManager.CanPlaceShip(x, y, length, currentOrientation);
                
                if (previewShip == null) UpdatePreview();
                if (previewShip == null) return;

                // Adjust rotation based on growth direction
                // Growth along X (Horizontal) -> 90 deg rotation to face X
                // Growth along Z (Vertical) -> 0 deg rotation to face Z
                previewShip.transform.rotation = (currentOrientation == GridManager.Orientation.Horizontal) ? 
                    Quaternion.Euler(0, 90, 0) : Quaternion.identity;

                // Uniform scale based on local bounds
                AdjustShipScale(previewShip, length);

                // Position preview based on its center
                previewShip.transform.position = gridManager.GetWorldPosition(x, y, length, currentOrientation, previewShip);

                // Highlight validity
                UpdatePreviewColor(canPlace);

                // Place on click
                if (mouse.leftButton.wasPressedThisFrame && canPlace)
                {
                    GameObject newShipObj = Instantiate(currentPrefab);
                    newShipObj.transform.rotation = previewShip.transform.rotation;
                    AdjustShipScale(newShipObj, length);
                    
                    ShipComponent shipComp = newShipObj.GetComponent<ShipComponent>();
                    if (gridManager.PlaceShip(shipComp, x, y, currentOrientation))
                    {
                        newShipObj.transform.position = gridManager.GetWorldPosition(x, y, length, currentOrientation, newShipObj);
                        Debug.Log($"Placed {shipComp.shipName} at ({x}, {y})");
                    }
                    else
                    {
                        Destroy(newShipObj);
                    }
                }
            }
        }
    }

    void AdjustShipScale(GameObject shipObj, int tileLength)
    {
        // Use local bounds to avoid rotation-induced expansion in world space
        Bounds localBounds = gridManager.GetLocalBounds(shipObj);

        // Standard ships are long along Z or X. Use the largest dimension for scaling.
        float modelLength = Mathf.Max(localBounds.size.x, localBounds.size.z);
        if (modelLength < 0.1f) modelLength = 1.0f;

        float targetWorldLength = tileLength * gridManager.cellSize;
        
        // Calculate uniform scale factor
        float scaleFactor = targetWorldLength / modelLength;

        // Apply uniform scale to avoid distortion
        shipObj.transform.localScale = Vector3.one * scaleFactor;
    }

    void UpdatePreview()
    {
        if (previewShip != null) Destroy(previewShip);
        if (shipPrefabs == null || shipPrefabs.Count == 0 || currentShipIndex >= shipPrefabs.Count) return;

        GameObject currentPrefab = shipPrefabs[currentShipIndex];
        if (currentPrefab == null) return;

        previewShip = Instantiate(currentPrefab);
        previewShip.name = "ShipPreview";
        
        var colliders = previewShip.GetComponentsInChildren<Collider>();
        foreach (var c in colliders) c.enabled = false;
        
        UpdatePreviewColor(true);
    }

    void UpdatePreviewColor(bool isValid)
    {
        if (previewShip == null) return;
        var renderers = previewShip.GetComponentsInChildren<Renderer>();
        Color c = isValid ? new Color(0, 1, 0, 0.4f) : new Color(1, 0, 0, 0.4f);
        foreach (var r in renderers)
        {
            r.material.SetColor("_BaseColor", c);
            r.material.SetFloat("_SurfaceType", 1.0f); 
        }
    }
}
