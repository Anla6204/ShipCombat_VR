using UnityEngine;
using System.Collections.Generic;

public class GridManager : MonoBehaviour
{
    public int gridSize = 10;
    public float cellSize = 10f; // Larger cell size for visibility
    public float shipVerticalOffset = 1.0f; // Lift ships above the grid

    private ShipComponent[,] grid;

    private void Awake()
    {
        InitializeGrid();
    }

    public void InitializeGrid()
    {
        grid = new ShipComponent[gridSize, gridSize];
    }

    [System.Serializable]
    public enum Orientation
    {
        Horizontal,
        Vertical
    }

    public bool CanPlaceShip(int x, int y, int length, Orientation orientation)
    {
        if (grid == null) InitializeGrid();

        for (int i = 0; i < length; i++)
        {
            int checkX = x + (orientation == Orientation.Horizontal ? i : 0);
            int checkY = y + (orientation == Orientation.Vertical ? i : 0);

            if (checkX < 0 || checkX >= gridSize || checkY < 0 || checkY >= gridSize)
                return false; 

            if (grid[checkX, checkY] != null)
                return false; 
        }
        return true;
    }

    public bool PlaceShip(ShipComponent ship, int x, int y, Orientation orientation)
    {
        if (grid == null) InitializeGrid();
        if (!CanPlaceShip(x, y, ship.length, orientation))
            return false;

        ship.originX = x;
        ship.originY = y;
        ship.orientation = orientation;

        for (int i = 0; i < ship.length; i++)
        {
            int cellX = x + (orientation == Orientation.Horizontal ? i : 0);
            int cellY = y + (orientation == Orientation.Vertical ? i : 0);
            grid[cellX, cellY] = ship;
        }

        // Horizontal growth (X axis) requires 90 degree rotation for Z-forward models.
        // Vertical growth (Z axis) requires 0 degree rotation.
        ship.transform.rotation = orientation == Orientation.Horizontal ? Quaternion.Euler(0, 90, 0) : Quaternion.identity;
        
        // Pass the gameObject to GetWorldPosition to ensure pivot compensation is applied to the final placed ship.
        ship.transform.position = GetWorldPosition(x, y, ship.length, orientation, ship.gameObject);

        return true;
    }

    public Vector3 GetWorldPosition(int x, int y, int length, Orientation orientation, GameObject shipObj = null)
    {
        // Calculate the geometric center of the tiles the ship occupies
        float centerX = x + (orientation == Orientation.Horizontal ? (length - 1) / 2f : 0);
        float centerY = y + (orientation == Orientation.Vertical ? (length - 1) / 2f : 0);
        Vector3 targetCenterWorld = transform.position + new Vector3(centerX * cellSize, 0, centerY * cellSize);

        if (shipObj != null)
        {
            Bounds localBounds = GetLocalBounds(shipObj);
            
            // The localCenterOffset is the vector from the local center to the pivot (0,0,0)
            // But we want to move the pivot so that the visual center is at targetCenterWorld.
            // Pivot Position = Target Center World - World Offset of Visual Center from Pivot
            
            // Scale the local bounds center by the object's scale
            Vector3 scaledLocalCenter = Vector3.Scale(localBounds.center, shipObj.transform.localScale);
            Vector3 worldCenterOffset = shipObj.transform.rotation * scaledLocalCenter;
            
            // Only compensate on the horizontal plane (X, Z)
            worldCenterOffset.y = 0;

            // Height offset: bottom of ship should be at grid level
            float bottomY = localBounds.min.y * shipObj.transform.localScale.y;
            float yOffset = -bottomY + 0.05f;

            return targetCenterWorld - worldCenterOffset + new Vector3(0, yOffset, 0);
        }

        return targetCenterWorld + new Vector3(0, shipVerticalOffset, 0);
    }

    public Bounds GetLocalBounds(GameObject obj)
    {
        Bounds bounds = new Bounds(Vector3.zero, Vector3.zero);
        Renderer[] renderers = obj.GetComponentsInChildren<Renderer>();
        bool first = true;
        
        foreach (Renderer r in renderers)
        {
            if (r.name.Contains("Tile") || r.name.Contains("Cell")) continue;
            
            // Use corners of the renderer's local bounds for efficiency
            Bounds b = r.localBounds;
            Vector3[] corners = new Vector3[8];
            corners[0] = b.center + new Vector3(b.extents.x, b.extents.y, b.extents.z);
            corners[1] = b.center + new Vector3(b.extents.x, b.extents.y, -b.extents.z);
            corners[2] = b.center + new Vector3(b.extents.x, -b.extents.y, b.extents.z);
            corners[3] = b.center + new Vector3(b.extents.x, -b.extents.y, -b.extents.z);
            corners[4] = b.center + new Vector3(-b.extents.x, b.extents.y, b.extents.z);
            corners[5] = b.center + new Vector3(-b.extents.x, b.extents.y, -b.extents.z);
            corners[6] = b.center + new Vector3(-b.extents.x, -b.extents.y, b.extents.z);
            corners[7] = b.center + new Vector3(-b.extents.x, -b.extents.y, -b.extents.z);

            foreach (Vector3 corner in corners)
            {
                // Convert corner to world then back to root's local
                Vector3 worldVtx = r.transform.TransformPoint(corner);
                Vector3 localVtx = obj.transform.InverseTransformPoint(worldVtx);
                if (first) { bounds = new Bounds(localVtx, Vector3.zero); first = false; }
                else bounds.Encapsulate(localVtx);
            }
        }
        return bounds;
    }

    public bool GetGridPosition(Vector3 worldPosition, out int x, out int y)
    {
        Vector3 localPos = worldPosition - transform.position;
        x = Mathf.FloorToInt((localPos.x + cellSize / 2f) / cellSize);
        y = Mathf.FloorToInt((localPos.z + cellSize / 2f) / cellSize);

        return x >= 0 && x < gridSize && y >= 0 && y < gridSize;
    }

    [ContextMenu("Generate Visual Grid")]
    public void GenerateVisualGrid()
    {
        // Xóa các ô cũ
        List<GameObject> children = new List<GameObject>();
        foreach (Transform child in transform) children.Add(child.gameObject);
        children.ForEach(c => DestroyImmediate(c));

        for (int x = 0; x < gridSize; x++)
        {
            for (int y = 0; y < gridSize; y++)
            {
                GameObject cellObj = GameObject.CreatePrimitive(PrimitiveType.Plane);
                cellObj.name = $"Tile_{x}_{y}";
                cellObj.transform.parent = this.transform;
                
                // Vị trí ô
                cellObj.transform.localPosition = new Vector3(x * cellSize, 0f, y * cellSize);
                
                // Scale ô nhỏ hơn cellSize một chút (0.95) để tạo đường kẻ giữa các ô
                float visualScale = (cellSize / 10f) * 0.9f; 
                cellObj.transform.localScale = new Vector3(visualScale, 1f, visualScale);
                
                Renderer renderer = cellObj.GetComponent<Renderer>();
                if (renderer != null)
                {
                    Material mat = new Material(Shader.Find("HDRP/Lit"));
                    // Tạo màu caro để dễ nhìn
                    float colorVal = ((x + y) % 2 == 0) ? 0.2f : 0.15f;
                    mat.SetColor("_BaseColor", new Color(colorVal, colorVal, colorVal + 0.05f));
                    mat.SetFloat("_Smoothness", 0.2f);
                    renderer.material = mat;
                }
            }
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.cyan;
        for (int x = 0; x < gridSize; x++)
        {
            for (int y = 0; y < gridSize; y++)
            {
                Gizmos.DrawWireCube(transform.position + new Vector3(x * cellSize, 0, y * cellSize), new Vector3(cellSize, 0.1f, cellSize));
            }
        }
    }
}
