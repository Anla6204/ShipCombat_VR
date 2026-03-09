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

    public void RegisterShip(ShipComponent ship, int ownerId)
    {
        if (ownerId == 0) playerShips.Add(ship);
        else enemyShips.Add(ship);
        ship.ownerId = ownerId;
        ship.Initialize();
        ship.OnShipSunk += (s) => CheckGameOver();
    }

    public void CheckGameOver()
    {
        if (playerShips.Count > 0 && playerShips.All(s => s.isSunk))
        {
            Debug.Log("<color=red>ENEMY WINS!</color>");
            BattleTurnManager.Instance.ChangeGameState(GameState.GameOver);
        }
        else if (enemyShips.Count > 0 && enemyShips.All(s => s.isSunk))
        {
            Debug.Log("<color=green>PLAYER WINS!</color>");
            BattleTurnManager.Instance.ChangeGameState(GameState.GameOver);
        }
    }
}