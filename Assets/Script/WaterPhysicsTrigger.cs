using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Khi một Rigidbody (ví dụ: thuyền, vật thể) chạm vùng nước,
/// script sẽ tạo hiệu ứng splash + đẩy nhẹ hướng lên.
/// Dùng tốt nhất khi Ocean có BoxCollider hoặc MeshCollider (isTrigger = true).
/// </summary>
[RequireComponent(typeof(Collider))]
public class WaterPhysicsTrigger : MonoBehaviour
{
    [Header("Splash Effect")]
    public ParticleSystem splashEffect;
    [Tooltip("Lực đẩy lên khi vật thể chạm nước")]
    public float splashForce = 3f;

    [Tooltip("Khoảng cao hơn mặt nước để spawn hiệu ứng (tránh chìm)")]
    public float splashOffsetY = 0.5f;

    // Danh sách Rigidbody đã được xử lý để tránh bị đẩy liên tục
    private readonly HashSet<Rigidbody> _enteredBodies = new HashSet<Rigidbody>();

    private void OnTriggerEnter(Collider other)
    {
        Rigidbody rb = other.attachedRigidbody;
        if (rb == null) return;

        // Nếu vật thể có sức nổi thì bỏ qua lực đẩy để tránh dao động
        if (other.GetComponent<BuoyancyOnWater>() == null)
            rb.AddForce(Vector3.up * splashForce, ForceMode.Impulse);

        // Spawn hiệu ứng splash tại mặt nước, không tại tâm vật thể
        if (splashEffect != null)
        {
            Vector3 spawnPos = new Vector3(
                other.transform.position.x,
                transform.position.y + splashOffsetY,
                other.transform.position.z
            );

            ParticleSystem splash = Instantiate(splashEffect, spawnPos, Quaternion.identity);
            splash.Play();

            // Hủy prefab sau khi hoàn tất (phòng trường hợp nó không tự huỷ)
            Destroy(splash.gameObject, splash.main.duration + splash.main.startLifetime.constantMax);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        Rigidbody rb = other.attachedRigidbody;
        if (rb != null)
        {
            // Khi ra khỏi vùng nước thì xóa khỏi danh sách để có thể kích hoạt lại nếu vào lần nữa
            _enteredBodies.Remove(rb);
        }
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        // Gợi ý vùng spawn hiệu ứng nước
        Gizmos.color = new Color(0f, 0.5f, 1f, 0.3f);
        Bounds b = GetComponent<Collider>().bounds;
        Gizmos.DrawCube(new Vector3(b.center.x, b.center.y + splashOffsetY, b.center.z), b.size);
    }
#endif
}