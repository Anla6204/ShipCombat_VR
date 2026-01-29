/*
2026-01-29 AI-Tag
This was created with the help of Assistant, a Unity Artificial Intelligence product.
*/
using System;
using UnityEditor;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class BuoyancyOnWater : MonoBehaviour
{
    public float waterLevel = 0f;
    public float floatStrength = 12f;
    public float damping = 0.6f;

    private Rigidbody rb;

    void Start() => rb = GetComponent<Rigidbody>();

    void FixedUpdate()
    {
        var pos = transform.position;
        if (pos.y < waterLevel)
        {
            float displacement = waterLevel - pos.y;
            rb.AddForce(Vector3.up * displacement * floatStrength - rb.linearVelocity * damping, ForceMode.Acceleration);
        }
    }
}
