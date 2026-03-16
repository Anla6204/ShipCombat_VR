using UnityEngine;

namespace ShipCombatVR.VRLink.Core
{
    /// <summary>
    /// This class ensures that session-specific tokens are not persisted between game runs.
    /// Every time the game starts or quits, it clears any previously saved AuthToken and PlayerId.
    /// </summary>
    public class SessionManager : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void InitializeSession()
        {
            Debug.Log("[SessionManager] Starting new session. Clearing old tokens...");
            ClearSessionData();

            // Create a persistent object to handle application quit
            GameObject go = new GameObject("SessionManager");
            go.AddComponent<SessionManager>();
            Object.DontDestroyOnLoad(go);
        }

        private void OnApplicationQuit()
        {
            Debug.Log("[SessionManager] Application quitting. Clearing session tokens...");
            ClearSessionData();
        }

        private static void ClearSessionData()
        {
            PlayerPrefs.DeleteKey("AuthToken");
            PlayerPrefs.DeleteKey("PlayerId");
            PlayerPrefs.Save();
            Debug.Log("[SessionManager] Session tokens cleared.");
        }
    }
}