using UnityEngine;
using UnityEngine.Networking;
using System;
using System.Collections;

public class LevelConfigClient : MonoBehaviour
{
    public static LevelConfigClient Instance;
    private string baseUrl = "https://shipcombat-vr.onrender.com/api/game/config/";

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void GetLevelConfig(int levelId, Action<LevelConfig> callback)
    {
        StartCoroutine(GetLevelConfigRoutine(levelId, callback));
    }

    private IEnumerator GetLevelConfigRoutine(int levelId, Action<LevelConfig> callback)
    {
        string url = $"{baseUrl}{levelId}";
        
        using (UnityWebRequest webRequest = UnityWebRequest.Get(url))
        {
            string token = PlayerPrefs.GetString("AuthToken", "");
            if (!string.IsNullOrEmpty(token))
            {
                webRequest.SetRequestHeader("Authorization", "Bearer " + token);
            }

            yield return webRequest.SendWebRequest();

            if (webRequest.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError($"[LevelConfigAPI] Failed: {webRequest.error}");
                callback?.Invoke(null);
            }
            else
            {
                try
                {
                    string json = webRequest.downloadHandler.text;
                    LevelConfig config = JsonUtility.FromJson<LevelConfig>(json);
                    callback?.Invoke(config);
                }
                catch (Exception ex)
                {
                    Debug.LogError($"[LevelConfigAPI] Parse Error: {ex.Message}");
                    callback?.Invoke(null);
                }
            }
        }
    }
}
