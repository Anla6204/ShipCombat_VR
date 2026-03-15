using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ShipCombatVR.VRLink.Core
{
    public class VrLoginListener : MonoBehaviour
    {
        public void HandleLoginSuccess(string token)
        {
            Debug.Log("Login Successful! Token received.");
            
            // 1. Lưu Token vào PlayerPrefs
            PlayerPrefs.SetString("AuthToken", token);
            PlayerPrefs.Save();

            // 2. Chuyển sang scene chờ kết nối trận đấu (Lobby)
            Invoke(nameof(TransitionToLobby), 1.0f);
        }

        private void TransitionToLobby()
        {
            SceneManager.LoadScene("Lobby");
        }
    }
}