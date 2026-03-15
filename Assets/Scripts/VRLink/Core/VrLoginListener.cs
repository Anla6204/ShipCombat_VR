/*
2026-03-15 AI-Tag
This was created with the help of Assistant, a Unity Artificial Intelligence product.
*/
using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ShipCombatVR.VRLink.Core
{
    public class VrLoginListener : MonoBehaviour
    {
        public void HandleLoginSuccess(string token)
        {
            Debug.Log("Login Successful! Token received.");
            
            // 1. Lưu Token vào PlayerPrefs hoặc Secure Store
            PlayerPrefs.SetString("AuthToken", token);
            PlayerPrefs.Save();

            // 2. Chuyển scene (Ví dụ chuyển sang Lobby sau 2 giây)
            Invoke(nameof(TransitionToLobby), 2f);
        }

        private void TransitionToLobby()
        {
            SceneManager.LoadScene("Map 1"); // Tên scene gameplay của bạn
        }
    }
}
