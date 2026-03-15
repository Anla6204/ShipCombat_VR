using System;
using UnityEngine;
using System.Threading.Tasks;
using Microsoft.AspNetCore.SignalR.Client;

namespace ShipCombatVR.VRLink.Core
{
    public class VrConnectionManager : MonoBehaviour
    {
        public static VrConnectionManager Instance { get; private set; }

        private HubConnection _hubConnection;
        private string _baseUrl = "https://shipcombat-vr.onrender.com";
        
        public string ConnectionId => _hubConnection?.ConnectionId;
        public bool IsConnected => _hubConnection?.State == HubConnectionState.Connected;

        public event Action<string> OnTokenReceived;
        public event Action OnConnectionStarted;
        public event Action<string> OnConnectionError;

        private void Awake()
        {
            if (Instance == null) Instance = this;
            else Destroy(gameObject);
        }

        public async void StartSignalR()
        {
            _hubConnection = new HubConnectionBuilder()
                .WithUrl($"{_baseUrl}/hubs/vr")
                .WithAutomaticReconnect()
                .Build();

            _hubConnection.On<string>("ReceiveLoginToken", (token) =>
            {
                // Thực thi trên Main Thread của Unity
                UnityMainThreadDispatcher.Instance().Enqueue(() => {
                    OnTokenReceived?.Invoke(token);
                });
            });

            try
            {
                await _hubConnection.StartAsync();
                Debug.Log($"SignalR Connected. ConnectionId: {ConnectionId}");
                OnConnectionStarted?.Invoke();
            }
            catch (Exception ex)
            {
                OnConnectionError?.Invoke(ex.Message);
            }
        }

        private async void OnDestroy()
        {
            if (_hubConnection != null)
                await _hubConnection.StopAsync();
        }
    }
}