using UnityEngine;

public class ShipComponent : MonoBehaviour
{
    public string shipName;
    public int length = 1;
    public GridManager.Orientation orientation = GridManager.Orientation.Horizontal;
    public int originX = -1;
    public int originY = -1;

    // Optional: Add logic for damage and sinking
    public int currentHealth;

    private void Start()
    {
        currentHealth = length;
    }
}
