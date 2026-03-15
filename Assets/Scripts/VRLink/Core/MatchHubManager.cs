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

            // Khởi tạo và cache Dispatcher ngay trên Main Thread
            _mainThreadDispatcher = UnityMainThreadDispatcher.Instance();
            Debug.Log($"[MatchHub] Manager Awake. Dispatcher state: {(_mainThreadDispatcher != null ? "Ready" : "Failed")}");
        }

        public async void StartConnection()
        {
            if (_isConnecting) return;
            if (_hubConnection != null && _hubConnection.State == HubConnectionState.Connected)
            {
                Debug.Log("[MatchHub] Already connected.");
                return;
            }

            _isConnecting = true;
            string token = PlayerPrefs.GetString("AuthToken", "");
            int playerId = PlayerPrefs.GetInt("PlayerId", 0);

            if (string.IsNullOrEmpty(token))
            {
                Debug.LogError("[MatchHub] No Auth Token found in PlayerPrefs!");
                _isConnecting = false;
                return;
            }

            Debug.Log($"[MatchHub] Initializing connection for PlayerId: {playerId}...");

            // Sử dụng Query String cho token và ép LongPolling giống VrHub để ổn định trên Render.com
            string urlWithToken = $"{_hubUrl}?access_token={token}";

            _hubConnection = new HubConnectionBuilder()
                .WithUrl(urlWithToken, options => {
                    options.Transports = HttpTransportType.LongPolling;
                })
                .WithAutomaticReconnect()
                .Build();

            // --- ĐĂNG KÝ CÁC BIẾN THỂ CỦA SỰ KIỆN ---

            // 1. ReceiveGameStarted (Bắt cả 0 tham số và 1 tham số)
            _hubConnection.On("ReceiveGameStarted", () => {
                Debug.Log("<color=cyan>[MatchHub] RECEIVED: ReceiveGameStarted (0 params)</color>");
            });
            _hubConnection.On<object>("ReceiveGameStarted", (payload) => {
                Debug.Log($"<color=cyan>[MatchHub] RECEIVED: ReceiveGameStarted (1 param). Payload: {payload}</color>");
            });

            // 2. ReceiveGameState (Sử dụng trực tiếp kiểu dữ liệu GameStateResponse)
            _hubConnection.On<GameStateResponse>("ReceiveGameState", (gameState) => 
            {
                if (gameState == null)
                {
                    Debug.LogError("[MatchHub] RECEIVED: ReceiveGameState but data is NULL!");
                    return;
                }

                Debug.Log($"<color=green>[MatchHub] RECEIVED: ReceiveGameState! status: '{gameState.status}'</color>");
                LastGameState = gameState;
                
                if (_mainThreadDispatcher != null)
                {
                    _mainThreadDispatcher.Enqueue(() => {
                        Debug.Log("[MatchHub] Dispatcher: Executing transition logic on Main Thread...");
                        
                        string currentScene = SceneManager.GetActiveScene().name;
                        Debug.Log($"[MatchHub] Current Scene: {currentScene}");

                        if (currentScene == "Multi Player")
                        {
                            if (MultiPlayerSyncManager.Instance != null)
                            {
                                Debug.Log("[MatchHub] Syncing existing Multi Player scene...");
                                MultiPlayerSyncManager.Instance.SyncWithServerState();
                            }
                            else
                            {
                                Debug.LogWarning("[MatchHub] MultiPlayerSyncManager.Instance is null in Multi Player scene!");
                            }
                        }
                        else
                        {
                            Debug.Log($"[MatchHub] Initiating transition from {currentScene} to Multi Player...");
                            LoadGameBoard(gameState);
                        }
                    });
                }
                else
                {
                    Debug.LogError("[MatchHub] CRITICAL: _mainThreadDispatcher is NULL when receiving event! Trying to get instance...");
                    UnityMainThreadDispatcher.Instance()?.Enqueue(() => LoadGameBoard(gameState));
                }
            });

            // 3. Dự phòng nếu kiểu dữ liệu trả về là object (Dictionary)
            _hubConnection.On<object>("ReceiveGameState", (data) => {
                // Chỉ xử lý nếu handler bên trên không bắt được hoặc data khác kiểu
                if (LastGameState != null) return; 
                Debug.LogWarning("[MatchHub] Received ReceiveGameState as generic object. Retrying parse...");
                // (Logic fallback nếu cần)
            });

            // Log trạng thái kết nối định kỳ để đảm bảo không bị ngắt quãng
            InvokeRepeating(nameof(CheckConnectionStatus), 5f, 10f);
            
            try
            {
                Debug.Log($"[MatchHub] Connecting to {_hubUrl}...");
                await _hubConnection.StartAsync();
                Debug.Log("[MatchHub] Connection established.");

                Debug.Log($"[MatchHub] Registering Player: {playerId} (isVrDevice=true)...");
                await _hubConnection.InvokeAsync("RegisterPlayer", playerId, true);
                Debug.Log("[MatchHub] Player registered successfully on MatchHub!");
            }
            catch (Exception ex)
            {
                Debug.LogError($"[MatchHub] Connection/Registration Failed: {ex.Message}");
                _hubConnection = null;
            }
            finally { _isConnecting = false; }
        }

        private void CheckConnectionStatus()
        {
            if (_hubConnection != null)
            {
                Debug.Log($"[MatchHub] Heartbeat - State: {_hubConnection.State}, ID: {_hubConnection.ConnectionId}");
            }
        }

        private void LoadGameBoard(GameStateResponse gameState)
        {
            // Kiểm tra trạng thái trận đấu
            if (gameState.status == "Playing" || gameState.status == "Completed")
            {
                Debug.Log($"[MatchHub] Transitioning to Scene: Multi Player");
                SceneManager.LoadScene("Multi Player");
            }
            else
            {
                Debug.Log($"[MatchHub] status is '{gameState.status}', waiting for 'Playing' state.");
            }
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
