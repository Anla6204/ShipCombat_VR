using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using System.Collections.Generic;

public class ShipPlacementController : MonoBehaviour
{
    public GridManager gridManager;
    public List<GameObject> shipPrefabs; 
    
    // Inventory: 2x Tàu 2, 1x Tàu 3, 1x Tàu 4, 1x Tàu 5
    private int[] inventory = { 2, 1, 1, 1 };
    private int currentShipIndex = 0; 
    private GridManager.Orientation currentOrientation = GridManager.Orientation.Horizontal;
    private GameObject previewShip;
    private int totalPlaced = 0;

    void Awake()
    {
        // Khởi tạo cứng để tránh giá trị sai từ Inspector
        inventory = new int[] { 2, 1, 1, 1 };
    }

    void Start() 
    { 
        if (gridManager == null) gridManager = FindFirstObjectByType<GridManager>();
        AutoSelectAvailableShip();
        UpdatePreview(); 
    }

    void AutoSelectAvailableShip()
    {
        // Tìm loại tàu đầu tiên còn trong kho
        for (int i = 0; i < inventory.Length; i++)
        {
            if (inventory[i] > 0)
            {
                currentShipIndex = i;
                return;
            }
        }
    }

    void Update()
    {
        if (gridManager == null || BattleTurnManager.Instance == null || BattleTurnManager.Instance.currentGameState != GameState.Placement) 
        {
            if (previewShip != null) Destroy(previewShip);
            return;
        }

        if (totalPlaced >= 5) 
        {
            if (previewShip != null) Destroy(previewShip);
            return;
        }

        var keyboard = Keyboard.current;
        var mouse = Mouse.current;
        if (keyboard == null || mouse == null) return;

        // Chọn tàu (1-4). Chỉ cho phép đổi nếu tàu đó CÒN trong kho.
        int targetIndex = -1;
        if (keyboard.digit1Key.wasPressedThisFrame) targetIndex = 0;
        else if (keyboard.digit2Key.wasPressedThisFrame) targetIndex = 1;
        else if (keyboard.digit3Key.wasPressedThisFrame) targetIndex = 2;
        else if (keyboard.digit4Key.wasPressedThisFrame) targetIndex = 3;

        if (targetIndex != -1 && targetIndex < inventory.Length)
        {
            if (inventory[targetIndex] > 0)
            {
                currentShipIndex = targetIndex;
                UpdatePreview();
                Debug.Log("Chuyển sang tàu loại " + (targetIndex + 2) + " ô. Còn lại: " + inventory[targetIndex]);
            }
            else
            {
                Debug.LogWarning("Tàu loại " + (targetIndex + 2) + " ô đã hết hàng!");
            }
        }

        // Xoay tàu
        if (keyboard.rKey.wasPressedThisFrame) 
        { 
            currentOrientation = (currentOrientation == GridManager.Orientation.Horizontal) ? 
                GridManager.Orientation.Vertical : GridManager.Orientation.Horizontal; 
            UpdatePreview(); 
        }

        // Đặt tàu
        Ray ray = Camera.main.ScreenPointToRay(mouse.position.ReadValue());
        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            if (gridManager.GetGridPosition(hit.point, out int ownerId, out int x, out int y))
            {
                if (ownerId == 0) // Lưới người chơi
                {
                    // KIỂM TRA LẠI KHO HÀNG TRƯỚC KHI XỬ LÝ
                    if (inventory[currentShipIndex] <= 0)
                    {
                        AutoSelectAvailableShip();
                        UpdatePreview();
                        return;
                    }

                    GameObject currentPrefab = shipPrefabs[currentShipIndex];
                    int length = currentPrefab.GetComponent<ShipComponent>().length;
                    bool canPlace = gridManager.CanPlaceShip(0, x, y, length, currentOrientation);
                    
                    if (previewShip == null) UpdatePreview();
                    
                    previewShip.transform.rotation = (currentOrientation == GridManager.Orientation.Horizontal) ? 
                        Quaternion.Euler(0, 90, 0) : Quaternion.identity;
                    AdjustShipScale(previewShip, length);
                    previewShip.transform.position = gridManager.GetWorldPosition(0, x, y, length, currentOrientation, previewShip);

                    UpdatePreviewColor(canPlace);

                    // THỰC HIỆN ĐẶT TÀU
                    if (mouse.leftButton.wasPressedThisFrame && canPlace)
                    {
                        if (TryFinalPlace(currentPrefab, x, y, currentOrientation))
                        {
                            inventory[currentShipIndex]--;
                            totalPlaced++;
                            
                            Debug.Log("Đã đặt tàu. Kho hiện tại: [" + inventory[0] + "," + inventory[1] + "," + inventory[2] + "," + inventory[3] + "]");

                            if (totalPlaced >= 5)
                            {
                                StartCoroutine(ProceedToBattlePhase());
                            }
                            else
                            {
                                if (inventory[currentShipIndex] <= 0) AutoSelectAvailableShip();
                                UpdatePreview();
                            }
                        }
                    }
                }
            }
        }
    }

    bool TryFinalPlace(GameObject prefab, int x, int y, GridManager.Orientation orientation)
    {
        GameObject newShipObj = Instantiate(prefab);
        ShipComponent shipComp = newShipObj.GetComponent<ShipComponent>();
        AdjustShipScale(newShipObj, shipComp.length);
        
        if (gridManager.PlaceShip(0, shipComp, x, y, orientation))
        {
            ShipManager.Instance.RegisterShip(shipComp, 0);
            return true;
        }
        else
        {
            Destroy(newShipObj);
            return false;
        }
    }

    IEnumerator ProceedToBattlePhase()
    {
        if (previewShip != null) Destroy(previewShip);
        Debug.Log("ĐÃ ĐẶT XONG 5 TÀU. ĐANG CHUẨN BỊ CHIẾN ĐẤU...");
        AutoPlaceEnemyShips();
        yield return new WaitForSeconds(1f);
        BattleTurnManager.Instance.ChangeGameState(GameState.Battle);
    }

    void AutoPlaceEnemyShips()
    {
        int[] enemyInv = { 2, 1, 1, 1 };
        for (int i = 0; i < enemyInv.Length; i++)
        {
            for (int j = 0; j < enemyInv[i]; j++)
            {
                GameObject prefab = shipPrefabs[i];
                int length = prefab.GetComponent<ShipComponent>().length;
                int rx, ry; GridManager.Orientation ro;
                int attempts = 0;
                do { 
                    rx = Random.Range(0, gridManager.gridSize); 
                    ry = Random.Range(0, gridManager.gridSize); 
                    ro = (Random.value > 0.5f) ? GridManager.Orientation.Horizontal : GridManager.Orientation.Vertical; 
                    attempts++;
                } while (!gridManager.CanPlaceShip(1, rx, ry, length, ro) && attempts < 100);
                
                if (attempts < 100) 
                {
                    GameObject eShip = Instantiate(prefab);
                    ShipComponent eComp = eShip.GetComponent<ShipComponent>();
                    AdjustShipScale(eShip, length);
                    if (gridManager.PlaceShip(1, eComp, rx, ry, ro))
                    {
                        ShipManager.Instance.RegisterShip(eComp, 1);
                        foreach (var r in eShip.GetComponentsInChildren<Renderer>()) r.enabled = false;
                    }
                    else Destroy(eShip);
                }
            }
        }
    }

    void AdjustShipScale(GameObject shipObj, int tileLength)
    {
        Bounds localBounds = gridManager.GetLocalBounds(shipObj);
        float modelLength = Mathf.Max(localBounds.size.x, localBounds.size.z);
        if (modelLength < 0.1f) modelLength = 1.0f;
        
        float baseScale = (tileLength * gridManager.cellSize / modelLength);
        shipObj.transform.localScale = Vector3.one * baseScale;

        // Đặc biệt: Nếu là tàu 5 ô, bóp chiều rộng (X) lại một chút để không bị lấn sang ô bên cạnh
        if (tileLength == 5)
        {
            Vector3 currentScale = shipObj.transform.localScale;
            currentScale.x *= 0.8f;
            shipObj.transform.localScale = currentScale;
        }
    }

    void UpdatePreview()
    {
        if (previewShip != null) Destroy(previewShip);
        
        // Nếu loại đang chọn hết hàng, tự tìm loại khác
        if (inventory[currentShipIndex] <= 0) AutoSelectAvailableShip();

        if (totalPlaced < 5 && inventory[currentShipIndex] > 0)
        {
            previewShip = Instantiate(shipPrefabs[currentShipIndex]);
            previewShip.name = "PlacementPreview";
            foreach (var c in previewShip.GetComponentsInChildren<Collider>()) c.enabled = false;
            UpdatePreviewColor(true);
        }
    }

    void UpdatePreviewColor(bool isValid)
    {
        if (previewShip == null) return;
        Color c = isValid ? new Color(0, 1, 0, 0.4f) : new Color(1, 0, 0, 0.4f);
        foreach (var r in previewShip.GetComponentsInChildren<Renderer>()) 
        { 
            if (r.material.HasProperty("_BaseColor")) r.material.SetColor("_BaseColor", c);
            else r.material.color = c;
            r.material.SetFloat("_SurfaceType", 1.0f); 
        }
    }
}