using UnityEngine;
using System;

public class ShipComponent : MonoBehaviour
{
    public string shipName;
    public int length = 1;
    public GridManager.Orientation orientation = GridManager.Orientation.Horizontal;
    public int originX = -1;
    public int originY = -1;
    public int ownerId = 0; // 0 for Player, 1 for Enemy

    public int currentHealth;
    public bool isSunk => currentHealth <= 0;

    public event Action<ShipComponent> OnShipSunk;

    public void Initialize()
    {
        currentHealth = length;
    }

    public void TakeDamage()
    {
        if (isSunk) return;

        currentHealth--;
        Debug.Log(shipName + " (Owner: " + ownerId + ") took damage! Health: " + currentHealth + "/" + length);

        if (isSunk)
        {
            Debug.Log("<color=orange>BOOM! " + shipName + " has been SUNK!</color>");
            OnShipSunk?.Invoke(this);
            
            var renderers = GetComponentsInChildren<Renderer>(true);
            foreach (var r in renderers)
            {
                if (r.gameObject.name.Contains("Tile") || r.gameObject.name.Contains("Marker")) continue;
                r.enabled = true;
                if (r.material.HasProperty("_BaseColor")) r.material.SetColor("_BaseColor", Color.black);
                else r.material.color = Color.black;
            }
        }
    }
}