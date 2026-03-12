using UnityEngine;

using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.InputSystem;

public class VirtualMonitorInteraction : MonoBehaviour
{
    public Camera monitorCamera;
    public XRSimpleInteractable interactable;
    
    [Header("Input Actions")]
    public InputActionReference selectAction; // Trigger or Primary Button
    public InputActionReference rotateAction; // Secondary Button (B or Y)

    private ShipPlacementController placementController;
    private BattleManager battleManager;

    void Start()
    {
        placementController = FindFirstObjectByType<ShipPlacementController>();
        battleManager = FindFirstObjectByType<BattleManager>();

        if (interactable == null) interactable = GetComponent<XRSimpleInteractable>();
    }

    void Update()
    {
        if (interactable == null || monitorCamera == null) return;

        // Check if any interactor is hovering/selecting the monitor
        foreach (var interactor in interactable.interactorsHovering)
        {
            if (interactor is UnityEngine.XR.Interaction.Toolkit.Interactors.Visuals.ILineRenderable lineRenderable)
            {
                // We need to find where the ray hits the quad
                RaycastHit hit;
                if (GetCurrentRaycastHit(interactor, out hit))
                {
                    Vector2 uv = hit.textureCoord;
                    if (uv != Vector2.zero)
                    {
                        Ray cameraRay = monitorCamera.ViewportPointToRay(new Vector3(uv.x, uv.y, 0));
                        
                        bool isSelectPressed = selectAction != null && selectAction.action.WasPressedThisFrame();
                        bool isRotatePressed = rotateAction != null && rotateAction.action.WasPressedThisFrame();

                        // Feed to managers
                        if (placementController != null && BattleTurnManager.Instance.currentGameState == GameState.Placement)
                        {
                            placementController.ProcessPlacement(cameraRay, isRotatePressed, isSelectPressed);
                        }
                        else if (battleManager != null && BattleTurnManager.Instance.currentGameState == GameState.Battle)
                        {
                            if (isSelectPressed) battleManager.ProcessShootInput(cameraRay);
                        }
                    }
                }
            }
        }
    }

    private bool GetCurrentRaycastHit(UnityEngine.XR.Interaction.Toolkit.Interactors.IXRInteractor interactor, out RaycastHit hit)
    {
        hit = default;
        if (interactor is UnityEngine.XR.Interaction.Toolkit.Interactors.XRRayInteractor rayInteractor)
        {
            return rayInteractor.TryGetCurrent3DRaycastHit(out hit);
        }
        return false;
    }
}