using UnityEngine;

public class AudioListenerJanitor : MonoBehaviour
{
    private void Awake() { DontDestroyOnLoad(gameObject); }

    private void Update()
    {
        AudioListener[] listeners = Object.FindObjectsByType<AudioListener>(FindObjectsSortMode.None);
        if (listeners.Length > 1)
        {
            AudioListener main = null;
            foreach (var l in listeners)
            {
                if (l.gameObject.CompareTag("MainCamera")) { main = l; break; }
            }

            foreach (var l in listeners)
            {
                if (l != main && l.enabled)
                {
                    l.enabled = false;
                    Debug.Log($"[Janitor] Disabled redundant AudioListener on '{l.gameObject.name}'");
                }
            }
        }
    }
}