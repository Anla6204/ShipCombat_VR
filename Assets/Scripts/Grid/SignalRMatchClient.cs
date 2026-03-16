using System;
using System.Threading.Tasks;
using UnityEngine;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.AspNetCore.Http.Connections;
using System.Text.Json;
using System.Collections.Generic;

public class SignalRMatchClient : MonoBehaviour
{
    public static SignalRMatchClient Instance { get; private set; }

    private HubConnection _hubConnection;
    private string _hubUrl = "https://shipcombat-vr.onrender.com/hubs/match";

    public event Action<GameStateResponse> OnGameStateReceived;
    public event Action<ShotResult> OnShotResultReceived;
    public event Action<int> OnPlayerDisconnected;
    public event Action<int> OnPlayerReconnected;
    public event Action<int?> OnGameOver;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public async Task StartConnection()
    {
        if (_hubConnection != null && _hubConnection.State == HubConnectionState.Connected) return;

        string token = PlayerPrefs.GetString("AuthToken", "");
        string urlWithToken = $"{_hubUrl}?access_token={token}";

        _hubConnection = new HubConnectionBuilder()
            .WithUrl(urlWithToken, options => {
                options.Transports = HttpTransportType.LongPolling;
            })
            .WithAutomaticReconnect()
            .Build();

        _hubConnection.On<JsonElement>("ReceiveGameState", (json) => {
            Debug.Log("[SignalR] ReceiveGameState");
            string jsonString = json.GetRawText();
            GameStateResponse state = JsonSerializer.Deserialize<GameStateResponse>(jsonString);
            EnqueueOnMainThread(() => OnGameStateReceived?.Invoke(state));
        });

        _hubConnection.On<JsonElement>("ReceiveShotResult", (json) => {
            Debug.Log("[SignalR] ReceiveShotResult");
            string jsonString = json.GetRawText();
            ShotResult result = JsonSerializer.Deserialize<ShotResult>(jsonString);
            EnqueueOnMainThread(() => OnShotResultReceived?.Invoke(result));
        });

        _hubConnection.On<int>("ReceivePlayerDisconnected", (playerId) => {
            Debug.Log($"[SignalR] Player Disconnected: {playerId}");
            EnqueueOnMainThread(() => OnPlayerDisconnected?.Invoke(playerId));
        });

        _hubConnection.On<int>("ReceivePlayerReconnected", (playerId) => {
            Debug.Log($"[SignalR] Player Reconnected: {playerId}");
            EnqueueOnMainThread(() => OnPlayerReconnected?.Invoke(playerId));
        });

        _hubConnection.On<int?>("ReceiveGameOver", (winnerId) => {
            Debug.Log($"[SignalR] Game Over. Winner: {winnerId}");
            EnqueueOnMainThread(() => OnGameOver?.Invoke(winnerId));
        });

        try
        {
            await _hubConnection.StartAsync();
            int playerId = PlayerPrefs.GetInt("PlayerId", 0);
            await _hubConnection.InvokeAsync("RegisterPlayer", playerId, true);
            Debug.Log("[SignalR] Connection established and player registered.");
        }
        catch (Exception ex)
        {
            Debug.LogError($"[SignalR] Connection failed: {ex.Message}");
        }
    }

    private void EnqueueOnMainThread(Action action)
    {
        UnityMainThreadDispatcher.Instance().Enqueue(action);
    }

    private async void OnDestroy()
    {
        if (_hubConnection != null)
        {
            await _hubConnection.StopAsync();
            await _hubConnection.DisposeAsync();
        }
    }
}
