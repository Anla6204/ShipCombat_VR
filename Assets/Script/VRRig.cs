using UnityEngine;
using UnityEngine.Animations.Rigging;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using UnityEngine.Rendering.HighDefinition;

[System.Serializable]
public class VRMap
{
    public Transform vrTarget;
    public Transform rigTarget;
    public Vector3 trackingPositionOffset;
    public Vector3 trackingRotationOffset;
    
    [Header("Ray Offset")]
    public Vector3 rayRotationOffset;

    [HideInInspector] public Transform rayProxy;

    public void Map()
    {
        if (vrTarget == null || rigTarget == null) return;

        rigTarget.position = vrTarget.TransformPoint(trackingPositionOffset);
        rigTarget.rotation = vrTarget.rotation * Quaternion.Euler(trackingRotationOffset);
        
        // Update Ray Proxy position/rotation to match bone every frame
        if (rayProxy != null)
        {
            rayProxy.position = rigTarget.position;
            rayProxy.rotation = rigTarget.rotation * Quaternion.Euler(rayRotationOffset);
        }
    }
}

public class VRRig : MonoBehaviour
{
    [Header("Multiplayer Settings")]
    public bool isLocalPlayer = true;

    [Header("Head Hiding (Local Only)")]
    public Transform headBoneToHide;

    [Header("Rig Mapping")]
    public VRMap head;
    public VRMap leftHand;
    public VRMap rightHand;

    [Header("Ray Settings")]
    public bool syncRaysToHands = true;
    public Material laserMaterial; // Allow user to assign a proper HDRP Unlit material

    public Transform headConstraint;
    public Vector3 headBodyOffset;
    
    public bool followHMDRotation = true;

    private RigBuilder rigBuilder;
    private Rig rig;
    private float groundY;

    void Start()
    {
        rigBuilder = GetComponent<RigBuilder>();
        rig = GetComponentInChildren<Rig>();
        groundY = transform.position.y;

        if (isLocalPlayer)
        {
            if (Camera.main != null) Camera.main.nearClipPlane = 0.01f;

            if (syncRaysToHands)
            {
                SetupRay(leftHand, "Left");
                SetupRay(rightHand, "Right");
            }
        }

        if (headConstraint != null)
        {
            headBodyOffset = transform.position - headConstraint.position;
        }

        UpdateRigWeights();
    }

    private void SetupRay(VRMap handMap, string side)
    {
        if (handMap.vrTarget != null && handMap.rigTarget != null)
        {
            XRRayInteractor ray = handMap.vrTarget.GetComponentInChildren<XRRayInteractor>();
            if (ray != null)
            {
                // 1. Create Proxy if missing (Parented to vrTarget for better VR stability, but mapped to bone)
                if (handMap.rayProxy == null)
                {
                    GameObject go = new GameObject("RayOriginProxy_" + side);
                    handMap.rayProxy = go.transform;
                    handMap.rayProxy.SetParent(handMap.vrTarget); 
                }

                // 2. Assign Proxy as Ray Origin
                ray.rayOriginTransform = handMap.rayProxy;
                ray.attachTransform = handMap.rayProxy;

                // 3. FIX: Check and fix Material (HDRP Pink Laser fix)
                LineRenderer lr = ray.GetComponent<LineRenderer>();
                if (lr != null)
                {
                    if (laserMaterial != null)
                    {
                        lr.sharedMaterial = laserMaterial;
                    }
                    else if (lr.sharedMaterial == null || lr.sharedMaterial.shader.name.Contains("InternalErrorShader"))
                    {
                        // Fallback to a basic HDRP material if possible
                        Debug.LogWarning("[VRRig] No Laser Material assigned! Laser might only show in one eye.");
                    }
                }
            }
        }
    }

    void LateUpdate()
    {
        UpdateRigWeights();

        if (isLocalPlayer && headBoneToHide != null)
        {
            headBoneToHide.localScale = Vector3.zero;
        }

        if (head.vrTarget != null && head.vrTarget.position.sqrMagnitude > 0.01f)
        {
            Vector3 headPos = head.vrTarget.position;
            float targetY = headPos.y + headBodyOffset.y;
            if (targetY < groundY - 5f) targetY = groundY;

            transform.position = new Vector3(headPos.x, targetY, headPos.z);

            if (followHMDRotation)
            {
                Vector3 headForward = head.vrTarget.forward;
                Vector3 projectedForward = Vector3.ProjectOnPlane(headForward, Vector3.up).normalized;
                if (projectedForward.sqrMagnitude > 0.001f)
                {
                    transform.rotation = Quaternion.LookRotation(projectedForward, Vector3.up);
                }
            }
        }

        head.Map();
        leftHand.Map();
        rightHand.Map();
    }

    private void UpdateRigWeights()
    {
        bool hasTracking = head.vrTarget != null && head.vrTarget.position.sqrMagnitude > 0.001f;
        if (rigBuilder != null && rigBuilder.enabled != hasTracking) rigBuilder.enabled = hasTracking;
        if (rig != null && rig.weight != (hasTracking ? 1f : 0f)) rig.weight = hasTracking ? 1f : 0f;
    }
}
