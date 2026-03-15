using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

public class BattleManager : MonoBehaviour
{
    public GridManager gridManager;
    public BattleTurnManager turnManager;

    void Update()
    {
        if (turnManager == null || turnManager.currentGameState != GameState.Battle) return;
        if (turnManager.currentBattleTurn != BattleTurn.Player) return;

        var mouse = Mouse.current;
        if (mouse != null)
        {
            if (mouse.leftButton.wasPressedThisFrame)
            {
                Ray ray = Camera.main.ScreenPointToRay(mouse.position.ReadValue());
                ProcessShootInput(ray);
            }
        }
    }

    public void ProcessShootInput(Ray ray)
    {
        if (turnManager == null || turnManager.currentGameState != GameState.Battle) return;
        if (turnManager.currentBattleTurn != BattleTurn.Player) return;

        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            if (gridManager.GetGridPosition(hit.point, out int ownerId, out int x, out int y))
            {
                if (ownerId == 1) Shoot(1, x, y);
            }
        }
    }

    public void Shoot(int targetOwnerId, int x, int y)
    {
        if (gridManager.WasShot(targetOwnerId, x, y)) return;

        gridManager.MarkShot(targetOwnerId, x, y);
        ShipComponent ship = gridManager.GetShipAt(targetOwnerId, x, y);

        if (ship != null)
        {
            Debug.Log("HIT at " + x + "," + y);
            ship.TakeDamage();
            ShowHitEffect(targetOwnerId, x, y, true);
            ShipManager.Instance.CheckGameOver();
            if (targetOwnerId == 0 && turnManager.currentGameState == GameState.Battle) StartCoroutine(EnemyTurnRoutine());
        }
        else
        {
            Debug.Log("MISS at " + x + "," + y);
            ShowHitEffect(targetOwnerId, x, y, false);
            turnManager.SwitchTurn();
            if (turnManager.currentBattleTurn == BattleTurn.Enemy && turnManager.currentGameState == GameState.Battle) StartCoroutine(EnemyTurnRoutine());
        }
    }

    void ShowHitEffect(int ownerId, int x, int y, bool isHit)
    {
        GameObject marker = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        marker.name = isHit ? "Marker_Hit" : "Marker_Miss";
        
        Destroy(marker.GetComponent<SphereCollider>());

        Vector3 basePos = gridManager.GetWorldPosition(ownerId, x, y, 1, GridManager.Orientation.Horizontal);
        
        // Use grid transform for positioning and scale marker relative to cellSize
        marker.transform.position = basePos + gridManager.transform.up * (gridManager.cellSize * 0.15f); 
        marker.transform.localScale = Vector3.one * (gridManager.cellSize * 0.45f); 

        Renderer r = marker.GetComponent<Renderer>();
        if (r != null)
        {
            Material mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            Color markerColor = isHit ? Color.red : Color.white;
            mat.SetColor("_BaseColor", markerColor);
            
            if (isHit)
            {
                mat.EnableKeyword("_EMISSION");
                mat.SetColor("_EmissionColor", Color.red * 2f);
            }
            
            r.material = mat;
        }
    }

    IEnumerator EnemyTurnRoutine()
    {
        yield return new WaitForSeconds(1.0f);
        if (turnManager.currentBattleTurn == BattleTurn.Enemy && turnManager.currentGameState == GameState.Battle)
        {
            int rx, ry;
            do { rx = Random.Range(0, gridManager.gridSize); ry = Random.Range(0, gridManager.gridSize); } while (gridManager.WasShot(0, rx, ry));
            Shoot(0, rx, ry);
        }
    }
}