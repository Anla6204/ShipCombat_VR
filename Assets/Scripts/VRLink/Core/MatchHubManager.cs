using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.AspNetCore.Http.Connections;
using System.Threading.Tasks;
using System.Text.Json;

namespace ShipCombatVR.VRLink.Core
{
    public class MatchHubManager : MonoBehaviour
    {
        public static MatchHubManager Instance { get; private set; }

        private HubConnection _hubConnection;
        private string _hubUrl = "https://shipcombat-vr.onrender.com/hubs/match";
        public GameStateResponse LastGameState { get; private set; }
        private bool _isConnecting = false;
        private UnityMainThreadDispatcher _mainThreadDispatcher;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            if (transform.parent != null) transform.SetParent(null);
            DontDestroyOnLoad(gameObject);

            _mainThreadDispatcher = UnityMainThreadDispatcher.Instance();
        }

        public async void StartConnection()
        {
            if (_isConnecting) return;
            if (_hubConnection != null && _hubConnection.State == HubConnectionState.Connected) return;

            _isConnecting = true;
            string token = PlayerPrefs.GetString("AuthToken", "");
            int playerId = PlayerPrefs.GetInt("PlayerId", 0);

            string urlWithToken = $"{_hubUrl}?access_token={token}";

            _hubConnection = new HubConnectionBuilder()
                .WithUrl(urlWithToken, options => {
                    options.Transports = HttpTransportType.LongPolling;
                })
                .WithAutomaticReconnect()
                .Build();

            _hubConnection.On<int, int>("ReceiveGameStarted", (starterId, levelId) => {
                Debug.Log($"<color=cyan>[MatchHub] Game Started: Level {levelId}</color>");
            });

            // Receive as object to debug what's coming in
            _hubConnection.On<object>("ReceiveGameState", (rawState) => 
            {
                if (rawState == null) return;
                
                string json = rawState.ToString();
                Debug.Log($"<color=green>[MatchHub] RECEIVED RAW GameState: {json}</color>");

                try 
                {
                    // Manually deserialize using System.Text.Json which is present in the project
                    var gameState = JsonSerializer.Deserialize<GameStateResponse>(json);
                    
                    if (gameState != null)
                    {
                        Debug.Log($"<color=green>[MatchHub] Deserialized Success! Match: {gameState.matchId}, Status: '{gameState.status}'</color>");
                        LastGameState = gameState;
                        
                        if (_mainThreadDispatcher != null)
                        {
                            _mainThreadDispatcher.Enqueue(() => {
                                string currentScene = SceneManager.GetActiveScene().name;
                                if ((gameState.status == "Playing" || gameState.status == "Completed") && currentScene == "Lobby")
                                {
                                    Debug.Log("[MatchHub] Transitioning to Multi Player scene...");
                                    SceneManager.LoadScene("Multi Player");
                                }
                                else if (currentScene == "Multi Player")
                                {
                                    var battleManager = FindFirstObjectByType<BattleManager>();
                                    if (battleManager != null) battleManager.UpdateFromHub(gameState);
                                }
                            });
                        }
                    }
                }
                catch (Exception ex)
                {
                    Debug.LogError($"[MatchHub] Deserialization Error: {ex.Message}");
                }
            });

            try
            {
                await _hubConnection.StartAsync();
                await _hubConnection.InvokeAsync("RegisterPlayer", playerId, true);
                Debug.Log("[MatchHub] Connected and Registered.");
            }
            catch (Exception ex)
            {
                Debug.LogError($"[MatchHub] Connection Failed: {ex.Message}");
            }
            finally { _isConnecting = false; }
        }

        private void OnDestroy()
        {
            if (_hubConnection != null)
            {
                _hubConnection.StopAsync();
                _hubConnection.DisposeAsync();
            }
        }
    }
}
