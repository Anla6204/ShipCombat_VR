using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using Microsoft.AspNetCore.SignalR.Client;
using System.Threading.Tasks;

namespace ShipCombatVR.VRLink.Core
{
    public class MatchHubManager : MonoBehaviour
    {
        public static MatchHubManager Instance { get; private set; }

        private HubConnection _hubConnection;
        private string _hubUrl = "wss://shipcombat-vr.onrender.com/hubs/match";
        public GameStateResponse LastGameState { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public async void StartConnection()
        {
            if (_hubConnection != null && _hubConnection.State == HubConnectionState.Connected)
                return;

            string token = PlayerPrefs.GetString("AuthToken", "");
            if (string.IsNullOrEmpty(token))
            {
                Debug.LogError("[MatchHub] No Auth Token found in PlayerPrefs!");
                return;
            }

            _hubConnection = new HubConnectionBuilder()
                .WithUrl($"{_hubUrl}?access_token={token}")
                .WithAutomaticReconnect()
                .Build();

            // Event 1: ReceiveGameStarted
            _hubConnection.On<int>("ReceiveGameStarted", (starterPlayerId) =>
            {
                // starterPlayerId: ID của người được đi lượt ĐẦU TIÊN (luôn là Player1)
                // → Dùng để hiển thị "Người X đi trước"
                Debug.Log($"Game bắt đầu! Người đi trước: {starterPlayerId}");
                // You can update UI or local state here if needed
            });

            // Event 2: ReceiveGameState (đây là sự kiện chính — chứa mọi thứ)
            _hubConnection.On<GameStateResponse>("ReceiveGameState", (gameState) =>
            {
                Debug.Log("[MatchHub] Received GameState. Transitioning to Multi Map...");
                LastGameState = gameState;
                
                UnityMainThreadDispatcher.Instance().Enqueue(() =>
                {
                    LoadGameBoard(gameState);
                });
            });

            try
            {
                Debug.Log("[MatchHub] Connecting...");
                await _hubConnection.StartAsync();
                Debug.Log("[MatchHub] Connected successfully!");
            }
            catch (Exception ex)
            {
                Debug.LogError($"[MatchHub] Connection Error: {ex.Message}");
                _hubConnection = null;
            }
        }

        private void LoadGameBoard(GameStateResponse gameState)
        {
            // Ngay sau ReceiveGameStarted, server gửi toàn bộ trạng thái bàn cờ
            // → Dùng dữ liệu này để load màn hình game VR
            Debug.Log("[MatchHub] Loading Scene: Muilti Map");
            // NOTE: The scene name in the project is 'Muilti Map' (with a typo)
            SceneManager.LoadScene("Muilti Map");
        }

        private void OnDestroy()
        {
            if (_hubConnection != null)
            {
                _hubConnection.StopAsync();
            }
        }
    }
}
