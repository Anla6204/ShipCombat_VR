/*
2026-03-15 AI-Tag
This was created with the help of Assistant, a Unity Artificial Intelligence product.
*/
using System;
using UnityEditor;
using UnityEngine;
using System.Collections;
using UnityEngine.Networking;
using ShipCombatVR.VRLink.Models;

namespace ShipCombatVR.VRLink.Core
{
    public class VrCodeGenerator : MonoBehaviour
    {
        private string _apiUrl = "https://shipcombat-vr.onrender.com/api/vr/generate-code";
        
        public event Action<string> OnCodeGenerated;
        public event Action<string> OnError;

        public void RequestNewCode(string connectionId)
        {
            StartCoroutine(GenerateCodeRoutine(connectionId));
        }

        private IEnumerator GenerateCodeRoutine(string connectionId)
        {
            string url = $"{_apiUrl}?connectionId={connectionId}";
            using (UnityWebRequest webRequest = UnityWebRequest.Get(url))
            {
                yield return webRequest.SendWebRequest();

                if (webRequest.result == UnityWebRequest.Result.Success)
                {
                    var response = JsonUtility.FromJson<CodeResponse>(webRequest.downloadHandler.text);
                    OnCodeGenerated?.Invoke(response.code);
                }
                else
                {
                    OnError?.Invoke("Failed to generate code. Please try again.");
                }
            }
        }
    }
}
