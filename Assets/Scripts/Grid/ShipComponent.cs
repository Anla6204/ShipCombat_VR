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
            
            // Reveal all parts of the ship and make them dark
            Renderer[] renderers = GetComponentsInChildren<Renderer>(true);
            foreach (Renderer r in renderers)
            {
                // Skip grid tiles or markers
                if (r.gameObject.name.Contains("Tile") || r.gameObject.name.Contains("Marker") || r.gameObject.name.Contains("Cell")) continue;
                
                r.enabled = true;
                
                // Affect all material slots in the renderer
                Material[] mats = r.materials;
                for (int i = 0; i < mats.Length; i++)
                {
                    // Tắt màu gốc
                    if (mats[i].HasProperty("_BaseColor"))
                    {
                        mats[i].SetColor("_BaseColor", Color.black);
                    }
                    else
                    {
                        mats[i].color = Color.black;
                    }

                    // Tắt cả ánh sáng tự thân (Emission) nếu có
                    if (mats[i].HasProperty("_EmissiveColor"))
                    {
                        mats[i].SetColor("_EmissiveColor", Color.black);
                    }
                }
                r.materials = mats; // Re-assign to apply changes
            }
        }
    }
}