using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.InputSystem;

public class VirtualMonitorInteraction : MonoBehaviour
{
    public Camera monitorCamera;
    public XRSimpleInteractable interactable;
    public InputActionReference selectAction;
    private BattleManager battleManager;

    void Start() {
        battleManager = FindFirstObjectByType<BattleManager>();
        if (interactable == null) interactable = GetComponent<XRSimpleInteractable>();
        if (selectAction != null && selectAction.action != null) selectAction.action.Enable();
        Debug.Log($"[Monitor] Started on '{gameObject.name}'. Interactable: {interactable != null}, SelectAction: {selectAction != null}");
    }

    void Update() {
        if (interactable == null || monitorCamera == null) return;
        
        bool isHovering = interactable.interactorsHovering.Count > 0;
        
        foreach (var interactor in interactable.interactorsHovering) {
            RaycastHit hit;
            if (GetCurrentRaycastHit(interactor, out hit)) {
                Vector2 uv = hit.textureCoord;
                if (uv != Vector2.zero) {
                    if (selectAction != null && selectAction.action.WasPressedThisFrame()) {
                        Ray cameraRay = monitorCamera.ViewportPointToRay(new Vector3(uv.x, uv.y, 0));
                        Debug.Log($"<color=white>[Monitor] TRIGGER PRESSED at UV {uv}. Sending ray to BattleManager.</color>");
                        battleManager?.ProcessShootInput(cameraRay);
                    }
                }
            }
        }
    }

    private bool GetCurrentRaycastHit(UnityEngine.XR.Interaction.Toolkit.Interactors.IXRInteractor interactor, out RaycastHit hit) {
        hit = default;
        if (interactor is UnityEngine.XR.Interaction.Toolkit.Interactors.XRRayInteractor rayInteractor)
            return rayInteractor.TryGetCurrent3DRaycastHit(out hit);
        return false;
    }
}
