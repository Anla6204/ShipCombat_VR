using UnityEngine;
using System.Collections.Generic;

public class GridManager : MonoBehaviour
{
    public int gridSize = 10;
    public float cellSize = 8f;
    public float gridSpacing = 20f; 
    public float shipVerticalOffset = 0.5f;

    private ShipComponent[,,] grid;
    private bool[,,] shotHistory;

    private void Awake() { InitializeGrid(); }

    public void InitializeGrid()
    {
        grid = new ShipComponent[2, gridSize, gridSize];
        shotHistory = new bool[2, gridSize, gridSize];
    }

    public enum Orientation { Horizontal, Vertical }

    public bool CanPlaceShip(int ownerId, int x, int y, int length, Orientation orientation)
    {
        if (grid == null) InitializeGrid();
        for (int i = 0; i < length; i++)
        {
            int checkX = x + (orientation == Orientation.Horizontal ? i : 0);
            int checkY = y + (orientation == Orientation.Vertical ? i : 0);
            if (checkX < 0 || checkX >= gridSize || checkY < 0 || checkY >= gridSize) return false; 
            if (grid[ownerId, checkX, checkY] != null) return false; 
        }
        return true;
    }

    public bool PlaceShip(int ownerId, ShipComponent ship, int x, int y, Orientation orientation)
    {
        if (!CanPlaceShip(ownerId, x, y, ship.length, orientation)) return false;
        ship.ownerId = ownerId; ship.originX = x; ship.originY = y; ship.orientation = orientation;
        ship.Initialize();
        for (int i = 0; i < ship.length; i++)
        {
            int cellX = x + (orientation == Orientation.Horizontal ? i : 0);
            int cellY = y + (orientation == Orientation.Vertical ? i : 0);
            grid[ownerId, cellX, cellY] = ship;
        }
        ship.transform.rotation = transform.rotation * (orientation == Orientation.Horizontal ? Quaternion.Euler(0, 90, 0) : Quaternion.identity);
        ship.transform.position = GetWorldPosition(ownerId, x, y, ship.length, orientation, ship.gameObject);
        return true;
    }

    public bool WasShot(int ownerId, int x, int y) { if (shotHistory == null) InitializeGrid(); return shotHistory[ownerId, x, y]; }
    public void MarkShot(int ownerId, int x, int y) { if (shotHistory == null) InitializeGrid(); shotHistory[ownerId, x, y] = true; }
    public ShipComponent GetShipAt(int ownerId, int x, int y) { if (grid == null) InitializeGrid(); return grid[ownerId, x, y]; }

    public Vector3 GetWorldPosition(int ownerId, int x, int y, int length, Orientation orientation, GameObject shipObj = null)
    {
        float gridOffsetX = ownerId * (gridSize * cellSize + gridSpacing);
        float centerX = x + (orientation == Orientation.Horizontal ? (length - 1) / 2f : 0);
        float centerY = y + (orientation == Orientation.Vertical ? (length - 1) / 2f : 0);
        Vector3 localPos = new Vector3(gridOffsetX + centerX * cellSize, 0, centerY * cellSize);
        Vector3 worldPos = transform.TransformPoint(localPos);
        if (shipObj != null)
        {
            Bounds localBounds = GetLocalBounds(shipObj);
            Vector3 scaledLocalCenter = Vector3.Scale(localBounds.center, shipObj.transform.localScale);
            Vector3 worldCenterOffset = shipObj.transform.rotation * scaledLocalCenter;
            worldCenterOffset -= transform.up * Vector3.Dot(worldCenterOffset, transform.up);
            float bottomY = localBounds.min.y * shipObj.transform.localScale.y;
            float yOffset = -bottomY + 0.05f;
            return worldPos - worldCenterOffset + transform.up * yOffset;
        }
        return worldPos + transform.up * shipVerticalOffset;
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

    [ContextMenu("Generate Visual Grid")]
    public void GenerateVisualGrid()
    {
        List<GameObject> children = new List<GameObject>();
        foreach (Transform child in transform) children.Add(child.gameObject);
        foreach (var c in children) DestroyImmediate(c);
        for (int id = 0; id < 2; id++)
        {
            float gridOffsetX = id * (gridSize * cellSize + gridSpacing);
            for (int x = 0; x < gridSize; x++)
            {
                for (int y = 0; y < gridSize; y++)
                {
                    GameObject tile = GameObject.CreatePrimitive(PrimitiveType.Plane);
                    tile.name = "Tile_" + id + "_" + x + "_" + y;
                    tile.transform.parent = this.transform;
                    tile.transform.localPosition = new Vector3(gridOffsetX + x * cellSize, 0f, y * cellSize);
                    float visualScale = (cellSize / 10f) * 0.95f; 
                    tile.transform.localScale = new Vector3(visualScale, 1f, visualScale);
                    Renderer r = tile.GetComponent<Renderer>();
                    if (r != null)
                    {
                        Material mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                        float colorVal = ((x + y) % 2 == 0) ? 0.2f : 0.15f;
                        Color baseColor = id == 0 ? new Color(colorVal, colorVal, colorVal + 0.1f) : new Color(colorVal + 0.1f, colorVal, colorVal);
                        mat.SetColor("_BaseColor", baseColor);
                        mat.SetFloat("_Smoothness", 0.2f);
                        r.material = mat;
                    }
                }
            }
        }
    }

    public Bounds GetLocalBounds(GameObject obj)
    {
        Bounds bounds = new Bounds(Vector3.zero, Vector3.zero);
        Renderer[] renderers = obj.GetComponentsInChildren<Renderer>();
        bool first = true;
        foreach (Renderer r in renderers)
        {
            if (r.name.Contains("Tile") || r.name.Contains("Cell")) continue;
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
                Vector3 worldVtx = r.transform.TransformPoint(corner);
                Vector3 localVtx = obj.transform.InverseTransformPoint(worldVtx);
                if (first) { bounds = new Bounds(localVtx, Vector3.zero); first = false; }
                else bounds.Encapsulate(localVtx);
            }
        }
        return bounds;
    }

    private void OnDrawGizmos()
    {
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.color = Color.cyan;
        for (int id = 0; id < 2; id++)
        {
            float gridOffsetX = id * (gridSize * cellSize + gridSpacing);
            for (int x = 0; x < gridSize; x++)
            {
                for (int y = 0; y < gridSize; y++)
                {
                    Gizmos.DrawWireCube(new Vector3(gridOffsetX + x * cellSize, 0, y * cellSize), new Vector3(cellSize, 0.1f, cellSize));
                }
            }
        }
    }
}