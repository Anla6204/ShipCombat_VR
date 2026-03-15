/*
2026-03-15 AI-Tag
This was created with the help of Assistant, a Unity Artificial Intelligence product.
*/
using System;
using UnityEditor;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using ShipCombatVR.VRLink.Core;

namespace ShipCombatVR.VRLink.UI
{
    public class MenuUIController : MonoBehaviour
    {
        [Header("Panels")]
        public GameObject panelVRLink;
        public GameObject panelSuccess;
        public GameObject loadingSpinner;

        [Header("Text Elements")]
        public TextMeshProUGUI textStatus;
        public TextMeshProUGUI textCodeDisplay;

        [Header("Buttons")]
        public Button btnGenerateCode;
        public Button btnRetry;

        [Header("References")]
        public VrConnectionManager connectionManager;
        public VrCodeGenerator codeGenerator;
        public VrLoginListener loginListener;

        private void Start()
        {
            SetupEventListeners();
            StartInitialConnection();
        }

        private void SetupEventListeners()
        {
            // SignalR Events
            connectionManager.OnConnectionStarted += () => {
                textStatus.text = "VR Connected. Click to get code.";
                btnGenerateCode.interactable = true;
                loadingSpinner.SetActive(false);
            };

            connectionManager.OnTokenReceived += (token) => {
                ShowSuccessState();
                loginListener.HandleLoginSuccess(token);
            };

            // Code Gen Events
            codeGenerator.OnCodeGenerated += (code) => {
                textCodeDisplay.text = code;
                textStatus.text = "Enter this code on your Web Dashboard";
                loadingSpinner.SetActive(false);
            };

            // Button Listeners
            btnGenerateCode.onClick.AddListener(OnGenerateCodeClicked);
            btnRetry.onClick.AddListener(StartInitialConnection);
        }

        private void StartInitialConnection()
        {
            panelVRLink.SetActive(true);
            panelSuccess.SetActive(false);
            loadingSpinner.SetActive(true);
            btnGenerateCode.interactable = false;
            textStatus.text = "Connecting to VR Hub...";
            
            connectionManager.StartSignalR();
        }

        private void OnGenerateCodeClicked()
        {
            loadingSpinner.SetActive(true);
            codeGenerator.RequestNewCode(connectionManager.ConnectionId);
        }

        private void ShowSuccessState()
        {
            panelVRLink.SetActive(false);
            panelSuccess.SetActive(true);
            textStatus.text = "Login Confirmed!";
        }
    }
}
