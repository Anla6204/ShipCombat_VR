/*
2026-03-15 AI-Tag
This was created with the help of Assistant, a Unity Artificial Intelligence product.
*/
using System;
using UnityEditor;
using UnityEngine;

namespace ShipCombatVR.VRLink.Models
{
    [Serializable]
    public class CodeResponse
    {
        public string code;
        public string expiresAt;
    }

    [Serializable]
    public class LoginTokenResponse
    {
        public string token;
        public string username;
    }
}
