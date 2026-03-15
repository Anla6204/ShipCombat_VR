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
using UnityEngine.SceneManagement;

namespace ShipCombatVR.VRLink.Core
{
    [Serializable]
    public class CodeResponse { public string code; }

    public class VRButtonFix : MonoBehaviour, UnityEngine.EventSystems.IPointerDownHandler, UnityEngine.EventSystems.IPointerClickHandler
    {
        public UnityEngine.Events.UnityEvent OnClickEvent = new UnityEngine.Events.UnityEvent();
        
        public void OnPointerDown(UnityEngine.EventSystems.PointerEventData eventData)
        {
            Debug.Log($"[VRButtonFix] PointerDown on {gameObject.name}");
            OnClickEvent.Invoke(); // Trigger immediately on Down
        }

        public void OnPointerClick(UnityEngine.EventSystems.PointerEventData eventData)
        {
            // Already handled in Down, but could add Up logic here if needed
        }
    }

    public class VRLinkSystem : MonoBehaviour
    {
        [Header("Config")]
        public string baseUrl = "https://shipcombat-vr.onrender.com";
        // ... (rest of the class)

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

        [Header("UI Lists (Auto-populated if empty)")]
        public List<GameObject> panelsMain = new List<GameObject>();
        public List<GameObject> panelsModeSelect = new List<GameObject>();
        public List<GameObject> panelsVRLink = new List<GameObject>();
        public List<GameObject> panelsSuccess = new List<GameObject>();
        public List<GameObject> loadingSpinners = new List<GameObject>();
        public List<TextMeshProUGUI> statusTexts = new List<TextMeshProUGUI>();
        public List<TextMeshProUGUI> codeDisplays = new List<TextMeshProUGUI>();
        public List<Button> generateCodeButtons = new List<Button>();
        public List<Button> retryButtons = new List<Button>();

        private void Start()
        {
            Debug.Log("[VRLink] System Starting...");
            FindAndWireAllUI();
            InitializeUI();
        }

        private void FindAndWireAllUI()
        {
            Debug.Log("[VRLink] Starting UI Discovery...");
            panelsMain.Clear();
            panelsModeSelect.Clear();
            panelsVRLink.Clear();
            panelsSuccess.Clear();
            loadingSpinners.Clear();
            statusTexts.Clear();
            codeDisplays.Clear();
            generateCodeButtons.Clear();
            retryButtons.Clear();

            Transform[] allTransforms = UnityEngine.Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            
            foreach (var t in allTransforms)
            {
                GameObject go = t.gameObject;
                string n = go.name;

                Button btn = go.GetComponent<Button>();
                if (btn != null)
                {
                    btn.onClick.RemoveAllListeners();
                    UnityEngine.UI.Image img = go.GetComponent<UnityEngine.UI.Image>();
                    if (img != null) img.raycastTarget = true;

                    VRButtonFix fix = go.GetComponent<VRButtonFix>();
                    if (fix == null) fix = go.AddComponent<VRButtonFix>();
                    fix.OnClickEvent.RemoveAllListeners();

                    UnityEngine.Events.UnityAction action = null;
                    if (n == "Button_Play") action = OnPlayClicked;
                    else if (n == "Button_Exit") action = OnExitClicked;
                    else if (n == "Button_Single") action = OnSingleClicked;
                    else if (n == "Button_Multi") action = OnMultiClicked;
                    else if (n == "Button_Back" || n == "Button_BackToMain") action = OnBackToMainClicked;
                    else if (n == "Button_BackToMode") action = OnBackToModeClicked;
                    else if (n == "Button_GenerateCode") action = OnRequestCodeClicked;
                    else if (n == "Button_RetryConnection") action = ConnectToHub;
                    else if (n == "Button_Logout") action = OnLogoutClicked;

                    if (action != null)
                    {
                        btn.onClick.AddListener(() => { Debug.Log($"[VRLink] Button {n} Clicked (Standard)"); action(); });
                        fix.OnClickEvent.AddListener(() => { Debug.Log($"[VRLink] Button {n} Clicked (VR Fix)"); action(); });
                    }
                }

                if (n == "Panel_Main") panelsMain.Add(go);
                else if (n == "Panel_Mode") panelsModeSelect.Add(go);
                else if (n == "Panel_VRLink") panelsVRLink.Add(go);
                else if (n == "Panel_Success") panelsSuccess.Add(go);
                else if (n == "LoadingSpinner") loadingSpinners.Add(go);
                
                if (n == "StatusText") statusTexts.Add(go.GetComponent<TextMeshProUGUI>());
                if (n == "Text_CodeDisplay") codeDisplays.Add(go.GetComponent<TextMeshProUGUI>());
                if (n == "Button_GenerateCode") generateCodeButtons.Add(go.GetComponent<Button>());
                if (n == "Button_RetryConnection") retryButtons.Add(go.GetComponent<Button>());

                // Assign primary references for single access points
                if (n == "StatusText" && textStatus == null) textStatus = go.GetComponent<TextMeshProUGUI>();
                if (n == "Text_CodeDisplay" && textCodeDisplay == null) textCodeDisplay = go.GetComponent<TextMeshProUGUI>();
                if (n == "Button_GenerateCode" && btnGenerateCode == null) btnGenerateCode = btn;
                if (n == "Button_RetryConnection" && btnRetry == null) btnRetry = btn;
                if (n == "Button_Play" && btnPlay == null) btnPlay = btn;
                if (n == "Button_Single" && btnSingle == null) btnSingle = btn;
                if (n == "Button_Multi" && btnMulti == null) btnMulti = btn;
            }
            
            Debug.Log($"[VRLink] Discovery Complete. Main Panels: {panelsMain.Count}, Mode Panels: {panelsModeSelect.Count}, Status Texts: {statusTexts.Count}");
        }

        private void OnLogoutClicked()
        {
            Debug.Log("[VRLink] Manual Logout...");
            PlayerPrefs.DeleteKey("AuthToken");
            PlayerPrefs.DeleteKey("PlayerId");
            PlayerPrefs.Save();
            
            UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
        }

        private void OnBackToMainClicked()
        {
            SetPanelsActive(panelsModeSelect, false);
            SetPanelsActive(panelsMain, true);
        }

        private void OnBackToModeClicked()
        {
            SetPanelsActive(panelsVRLink, false);
            SetPanelsActive(panelsModeSelect, true);
            if (_hubConnection != null) _ = _hubConnection.DisposeAsync();
        }

        private void InitializeUI()
        {
            SetPanelsActive(panelsMain, true);
            SetPanelsActive(panelsModeSelect, false);
            SetPanelsActive(panelsVRLink, false);
            SetPanelsActive(panelsSuccess, false);
            
            SetPanelsActive(loadingSpinners, false);
            SetButtonsInteractable(generateCodeButtons, false);
            SetObjectsActive(retryButtons, false);
            SetTexts(codeDisplays, "------");
            UpdateStatus("Ready", false);
        }

        private void SetPanelsActive(List<GameObject> list, bool active)
        {
            foreach (var go in list) 
            {
                if (go != null) 
                {
                    go.SetActive(active);
                    if (active) Canvas.ForceUpdateCanvases();
                }
            }
        }

        private void SetButtonsInteractable(List<Button> list, bool interactable)
        {
            foreach (var b in list) if (b != null) b.interactable = interactable;
        }

        private void SetObjectsActive(List<Button> list, bool active)
        {
            foreach (var b in list) if (b != null) b.gameObject.SetActive(active);
        }

        private void SetTexts(List<TextMeshProUGUI> list, string text)
        {
            foreach (var t in list) if (t != null) t.text = text;
        }

        private void OnPlayClicked()
        {
            Debug.Log("[VRLink] Logic Executing: OnPlayClicked");
            SetPanelsActive(panelsMain, false);
            SetPanelsActive(panelsModeSelect, true);
        }

        private void OnExitClicked()
        {
            Debug.Log("[VRLink] Exiting Application...");
            #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
            #else
            Application.Quit();
            #endif
        }

        private void OnSingleClicked()
        {
            Debug.Log("<color=yellow>[VRLink] LOGIC: OnSingleClicked called!</color>");
            SceneManager.LoadScene("Single Map");
        }

        private void OnMultiClicked()
        {
            Debug.Log("<color=yellow>[VRLink] LOGIC: OnMultiClicked called!</color>");
            
            string token = PlayerPrefs.GetString("AuthToken", "");
            if (string.IsNullOrEmpty(token))
            {
                SetPanelsActive(panelsModeSelect, false);
                SetPanelsActive(panelsVRLink, true);
                ConnectToHub();
            }
            else
            {
                Debug.Log("[VRLink] Existing token found. Loading Lobby...");
                SceneManager.LoadScene("Lobby");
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
                        HandleLoginSuccess(tkn?.ToString(), pId);
                        // Send confirmation with original ID type
                        ConfirmLink(pId);
                    });
                });

                _hubConnection.Closed += (err) => { UpdateStatus("Offline", false); return Task.CompletedTask; };

                await _hubConnection.StartAsync();
                _connectionId = _hubConnection.ConnectionId;
                
                UnityMainThreadDispatcher.Instance().Enqueue(() => {
                    UpdateStatus("Connected (Stable)!", false);
                    SetButtonsInteractable(generateCodeButtons, true);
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
            SetButtonsInteractable(generateCodeButtons, false);

            string url = $"{baseUrl}/api/vr/generate-code?connectionId={_connectionId}";
            using (UnityWebRequest webRequest = UnityWebRequest.Get(url))
            {
                webRequest.timeout = 15;
                yield return webRequest.SendWebRequest();

                if (webRequest.result == UnityWebRequest.Result.Success)
                {
                    var response = JsonUtility.FromJson<CodeResponse>(webRequest.downloadHandler.text);
                    SetTexts(codeDisplays, response.code);
                    UpdateStatus("Enter code on Web", false);
                    SetButtonsInteractable(generateCodeButtons, true);
                }
                else
                {
                    HandleError("API Error.");
                    SetButtonsInteractable(generateCodeButtons, true);
                }
            }
        }

        private void HandleLoginSuccess(string token, object pId)
        {
            if (string.IsNullOrEmpty(token)) return;
            PlayerPrefs.SetString("AuthToken", token);
            
            if (pId != null)
            {
                if (int.TryParse(pId.ToString(), out int playerId))
                {
                    PlayerPrefs.SetInt("PlayerId", playerId);
                    Debug.Log($"[VRLink] Saved PlayerId to PlayerPrefs: {playerId}");
                }
            }

            PlayerPrefs.Save();
            SetPanelsActive(panelsVRLink, false);
            SetPanelsActive(panelsSuccess, true);
            
            // Wait a moment so user can see success message, then load Lobby
            Invoke("LoadLobbyScene", 1.5f);
        }

        private async void LoadLobbyScene()
        {
            if (_hubConnection != null)
            {
                Debug.Log("[VRLink] Stopping VrHub connection before scene transition...");
                await _hubConnection.StopAsync();
                await _hubConnection.DisposeAsync();
                _hubConnection = null;
            }
            SceneManager.LoadScene("Lobby");
        }

        private void EnableGameplay()
        {
            if (gameplayRoot != null) gameplayRoot.SetActive(true);
            
            SetPanelsActive(panelsMain, false);
            SetPanelsActive(panelsModeSelect, false);
            SetPanelsActive(panelsVRLink, false);
            SetPanelsActive(panelsSuccess, false);

            Canvas canvas = GetComponentInChildren<Canvas>();
            if (canvas != null) canvas.enabled = false;
            
            this.enabled = false;
        }

        private void HandleError(string msg)
        {
            _isConnecting = false;
            UpdateStatus(msg, false);
            SetObjectsActive(retryButtons, true);
        }

        private void UpdateStatus(string msg, bool loading)
        {
            string state = (_hubConnection != null) ? $"[{_hubConnection.State}] " : "";
            string fullMsg = state + msg + $"\n<size=10>ID: {_connectionId}</size>";
            SetTexts(statusTexts, fullMsg);
            SetPanelsActive(loadingSpinners, loading);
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