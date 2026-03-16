using UnityEngine;
using UnityEngine.Networking;
using System.Collections;
using System.Text;

public class MatchApiClient : MonoBehaviour
{
    public static MatchApiClient Instance;
    private string baseUrl = "https://shipcombat-vr.onrender.com/api/match/";

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void FireAt(int matchId, int playerId, int x, int y)
    {
        StartCoroutine(FireAtRoutine(matchId, playerId, x, y));
    }

    private IEnumerator FireAtRoutine(int matchId, int playerId, int x, int y)
    {
        string url = $"{baseUrl}{matchId}/fire?playerId={playerId}";
        FireRequest request = new FireRequest { x = x, y = y };
        string json = JsonUtility.ToJson(request);
        
        using (UnityWebRequest webRequest = new UnityWebRequest(url, "POST"))
        {
            byte[] bodyRaw = Encoding.UTF8.GetBytes(json);
            webRequest.uploadHandler = new UploadHandlerRaw(bodyRaw);
            webRequest.downloadHandler = new DownloadHandlerBuffer();
            webRequest.SetRequestHeader("Content-Type", "application/json");

            string token = PlayerPrefs.GetString("AuthToken", "");
            if (!string.IsNullOrEmpty(token))
            {
                webRequest.SetRequestHeader("Authorization", "Bearer " + token);
            }

            yield return webRequest.SendWebRequest();

            if (webRequest.result != UnityWebRequest.Result.Success)
            {
                string errorMsg = webRequest.downloadHandler.text;
                Debug.LogError($"[FireAPI] Failed: {webRequest.error} - Response: {errorMsg}");
            }
            else
            {
                Debug.Log($"[FireAPI] Shot sent at ({x},{y}). Waiting for SignalR update...");
            }
        }
    }
}
