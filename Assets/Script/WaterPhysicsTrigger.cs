/*
2026-01-29 AI-Tag
This was created with the help of Assistant, a Unity Artificial Intelligence product.
*/
using System;
using UnityEditor;
using UnityEngine;

public class WaterPhysicsTrigger : MonoBehaviour
{
    public ParticleSystem splashEffect;
    public float splashForce = 5f;

    private void OnTriggerEnter(Collider other)
    {
        Rigidbody rb = other.attachedRigidbody;
        if (rb != null)
        {
            // Thêm lực đẩy lên trên (văng nước)
            rb.AddForce(Vector3.up * splashForce, ForceMode.Impulse);
        }

        // Hiệu ứng nước bắn
        if (splashEffect != null)
        {
            Instantiate(splashEffect, other.transform.position, Quaternion.identity);
        }
    }
}
