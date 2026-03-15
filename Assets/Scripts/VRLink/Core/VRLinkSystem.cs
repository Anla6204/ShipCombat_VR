using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;
using TMPro;
using UnityEngine.UI;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.AspNetCore.Http.Connections;

namespace ShipCombatVR.VRLink.Core
{
    [Serializable]
    public class CodeResponse { public string code; }

    public class VRLinkSystem : MonoBehaviour
    {
        [Header("Config")]
        public string baseUrl = "https://shipcombat-vr.onrender.com";

        [Header("UI Panels")]
        public GameObject panelMain;
        public GameObject panelModeSelect;
        public GameObject panelVRLink;
        public GameObject panelSuccess;
        public GameObject loadingSpinner;

        [Header("Main Buttons")]
        public Button btnPlay;
        public Button btnSettings;
        public Button btnExit;

        [Header("Mode Buttons")]
        public Button btnSingle;
        public Button btnMulti;

        [Header("Link Elements")]
        public TextMeshProUGUI textStatus;
        public TextMeshProUGUI textCodeDisplay;
        public Button btnGenerateCode;
        public Button btnRetry;

        [Header("Game Control")]
        public GameObject gameplayRoot;

        private HubConnection _hubConnection;
        private string _connectionId;
        private bool _isConnecting = false;

        public Button btnBackToMain;
        public Button btnBackToMode;
        public Button btnLogout;

        private void Start()
        {
            Debug.Log("[VRLink] System Starting...");
            
            // Setup Button Listeners
            btnPlay.onClick.AddListener(OnPlayClicked);
            btnExit.onClick.AddListener(OnExitClicked);
            btnSingle.onClick.AddListener(OnSingleClicked);
            btnMulti.onClick.AddListener(OnMultiClicked);
            btnBackToMain.onClick.AddListener(OnBackToMainClicked);
            btnBackToMode.onClick.AddListener(OnBackToModeClicked);
            btnGenerateCode.onClick.AddListener(OnRequestCodeClicked);
            btnRetry.onClick.AddListener(ConnectToHub);
            
            if (btnLogout != null)
            {
                btnLogout.onClick.AddListener(OnLogoutClicked);
                // Show logout button only if a token is saved
                string existingToken = PlayerPrefs.GetString("AuthToken", "");
                btnLogout.gameObject.SetActive(!string.IsNullOrEmpty(existingToken));
            }

            InitializeUI();
        }

        private void OnLogoutClicked()
        {
            Debug.Log("[VRLink] Manual Logout...");
            PlayerPrefs.DeleteKey("AuthToken");
            PlayerPrefs.Save();
            
            // Restart scene to refresh state
            UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
        }

        private void OnBackToMainClicked()
        {
            panelModeSelect.SetActive(false);
            panelMain.SetActive(true);
        }

        private void OnBackToModeClicked()
        {
            panelVRLink.SetActive(false);
            panelModeSelect.SetActive(true);
            // Optionally stop connection if going back
            if (_hubConnection != null) _ = _hubConnection.DisposeAsync();
        }

        private void InitializeUI()
        {
            // Show only Main Panel at start
            panelMain.SetActive(true);
            panelModeSelect.SetActive(false);
            panelVRLink.SetActive(false);
            panelSuccess.SetActive(false);
            
            if (loadingSpinner != null) loadingSpinner.SetActive(false);
            btnGenerateCode.interactable = false;
            btnRetry.gameObject.SetActive(false);
            textCodeDisplay.text = "------";
            UpdateStatus("Ready", false);
        }

        private void OnPlayClicked()
        {
            panelMain.SetActive(false);
            panelModeSelect.SetActive(true);
        }

        private void OnExitClicked()
        {
            Debug.Log("[VRLink] Exiting Application...");
            Application.Quit();
        }

        private void OnSingleClicked()
        {
            Debug.Log("[VRLink] Starting Single Player...");
            EnableGameplay();
        }

        private void OnMultiClicked()
        {
            Debug.Log("[VRLink] Starting Multiplayer Link...");
            panelModeSelect.SetActive(false);
            panelVRLink.SetActive(true);
            
            string token = PlayerPrefs.GetString("AuthToken", "");
            if (string.IsNullOrEmpty(token))
            {
                ConnectToHub();
            }
            else
            {
                Debug.Log("[VRLink] Existing token found. Validating...");
                // For now, we'll just allow entry, but in production, 
                // you might want to validate the token with the server first.
                EnableGameplay();
            }
        }

        public async void ConnectToHub()
        {
            if (_isConnecting) return;
            _isConnecting = true;

            UpdateStatus("Connecting...", true);
            if (_hubConnection != null) await _hubConnection.DisposeAsync();

            try
            {
                _hubConnection = new HubConnectionBuilder()
                    .WithUrl($"{baseUrl}/hubs/vr", options => {
                        options.Transports = HttpTransportType.LongPolling;
                    })
                    .WithAutomaticReconnect()
                    .Build();

                _hubConnection.On<object, object, object, object>("ReceiveAuthToken", (tkn, pId, uId, user) => {
                    Debug.Log($"<color=green>[VRLink] AUTH RECEIVED! User: {user}</color>");
                    
                    UnityMainThreadDispatcher.Instance().Enqueue(() => {
                        UpdateStatus($"Welcome, {user}!", false);
                        HandleLoginSuccess(tkn?.ToString());
                        // Send confirmation with original ID type
                        ConfirmLink(pId);
                    });
                });

                _hubConnection.Closed += (err) => { UpdateStatus("Offline", false); return Task.CompletedTask; };

                await _hubConnection.StartAsync();
                _connectionId = _hubConnection.ConnectionId;
                
                UnityMainThreadDispatcher.Instance().Enqueue(() => {
                    UpdateStatus("Connected (Stable)!", false);
                    btnGenerateCode.interactable = true;
                    _isConnecting = false;
                    OnRequestCodeClicked();
                });
            }
            catch (Exception ex)
            {
                Debug.LogError("[VRLink] Hub Connection Error: " + ex.Message);
                UnityMainThreadDispatcher.Instance().Enqueue(() => {
                    HandleError("Connection Failed.");
                    _isConnecting = false;
                });
            }
        }

        private void ConfirmLink(object playerId)
        {
            if (_hubConnection == null || playerId == null) return;

            Debug.Log($"[VRLink] Invoking ConfirmLinkSuccess. ID: {playerId} (Type: {playerId.GetType()})");
            
            _hubConnection.InvokeAsync("ConfirmLinkSuccess", playerId).ContinueWith(task => {
                if (task.IsFaulted) 
                {
                    var ex = task.Exception.Flatten().InnerException;
                    Debug.LogError($"<color=red>[VRLink] SERVER REJECTED CONFIRMATION: {ex.Message}</color>");
                }
                else 
                {
                    Debug.Log("<color=cyan>[VRLink] CONFIRMATION DELIVERED TO SERVER.</color>");
                }
            });
        }

        private void OnRequestCodeClicked()
        {
            if (_hubConnection?.State == HubConnectionState.Connected)
                StartCoroutine(GenerateCodeRoutine());
            else
                ConnectToHub();
        }

        private IEnumerator GenerateCodeRoutine()
        {
            UpdateStatus("Getting Code...", true);
            btnGenerateCode.interactable = false;

            string url = $"{baseUrl}/api/vr/generate-code?connectionId={_connectionId}";
            using (UnityWebRequest webRequest = UnityWebRequest.Get(url))
            {
                webRequest.timeout = 15;
                yield return webRequest.SendWebRequest();

                if (webRequest.result == UnityWebRequest.Result.Success)
                {
                    var response = JsonUtility.FromJson<CodeResponse>(webRequest.downloadHandler.text);
                    textCodeDisplay.text = response.code;
                    UpdateStatus("Enter code on Web", false);
                    btnGenerateCode.interactable = true;
                }
                else
                {
                    HandleError("API Error.");
                    btnGenerateCode.interactable = true;
                }
            }
        }

        private void HandleLoginSuccess(string token)
        {
            if (string.IsNullOrEmpty(token)) return;
            PlayerPrefs.SetString("AuthToken", token);
            PlayerPrefs.Save();
            panelVRLink.SetActive(false);
            panelSuccess.SetActive(true);
            EnableGameplay();
        }

        private void EnableGameplay()
        {
            if (gameplayRoot != null) gameplayRoot.SetActive(true);
            
            panelMain.SetActive(false);
            panelModeSelect.SetActive(false);
            panelVRLink.SetActive(false);
            panelSuccess.SetActive(false);

            Canvas canvas = GetComponentInChildren<Canvas>();
            if (canvas != null) canvas.enabled = false;
            
            this.enabled = false;
        }

        private void HandleError(string msg)
        {
            _isConnecting = false;
            UpdateStatus(msg, false);
            btnRetry.gameObject.SetActive(true);
        }

        private void UpdateStatus(string msg, bool loading)
        {
            if (textStatus != null)
            {
                string state = (_hubConnection != null) ? $"[{_hubConnection.State}] " : "";
                textStatus.text = state + msg + $"\n<size=10>ID: {_connectionId}</size>";
            }
            if (loadingSpinner != null) loadingSpinner.SetActive(loading);
        }

        private void Update() 
        { 
            if (Input.GetKeyDown(KeyCode.L)) EnableGameplay(); 

            if (Input.GetKeyDown(KeyCode.Backspace))
            {
                Debug.Log("[VRLink] Manual Logout.");
                PlayerPrefs.DeleteKey("AuthToken");
                UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
            }
        }
    }
}