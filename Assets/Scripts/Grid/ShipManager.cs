using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class ShipManager : MonoBehaviour
{
    public static ShipManager Instance;
    public List<ShipComponent> playerShips = new List<ShipComponent>();
    public List<ShipComponent> enemyShips = new List<ShipComponent>();

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    // These methods are left for backward compatibility but modified for server logic
    public void RegisterShip(ShipComponent ship, int ownerId)
    {
        if (ownerId == 0) playerShips.Add(ship);
        else enemyShips.Add(ship);
        ship.ownerId = ownerId;
    }

    public void CheckGameOver()
    {
        // Now server handles Game Over, so we just log here if needed.
    }
}