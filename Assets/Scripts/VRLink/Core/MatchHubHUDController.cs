using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

namespace ShipCombatVR.VRLink.Core
{
    public class MatchHubHUDController : MonoBehaviour
    {
        public static MatchHubHUDController Instance { get; private set; }

        private GameObject _hudRoot;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            if (transform.parent != null) transform.SetParent(null);
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private void Start()
        {
            // Initial check if we are already in Lobby, but skip if OnSceneLoaded already handled it.
            // OnSceneLoaded will trigger when the script is first loaded in Lobby.
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (scene.name == "Lobby") 
            { 
                Debug.Log("[MatchHubHUD] Entering Lobby scene. Initiating MatchHub connection...");
                CreateHUD(); 
                if (MatchHubManager.Instance != null)
                {
                    MatchHubManager.Instance.StartConnection();
                }
            }
            else if (_hudRoot != null) 
            { 
                _hudRoot.SetActive(false); 
            }
        }

        private void CreateHUD()
        {
            if (_hudRoot != null) { _hudRoot.SetActive(true); return; }

            _hudRoot = new GameObject("VR_HUD_Minimal");
            _hudRoot.layer = 5;

            var canvas = _hudRoot.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.sortingOrder = 999;

            _hudRoot.transform.localScale = Vector3.one * 0.0008f;

            // Nền đen (500x200)
            GameObject bg = new GameObject("BG");
            bg.transform.SetParent(_hudRoot.transform, false);
            bg.layer = 5;
            var img = bg.AddComponent<UnityEngine.UI.Image>();
            img.color = new Color(0, 0, 0, 0.95f);
            img.rectTransform.sizeDelta = new Vector2(500, 200);

            // Chữ lớn
            GameObject textGo = new GameObject("Text");
            textGo.transform.SetParent(_hudRoot.transform, false);
            textGo.layer = 5;
            var text = textGo.AddComponent<TextMeshProUGUI>();
            text.text = "Đã kết nối thành công\n<size=80%>(vui lòng chuyển qua web để tìm trận)</size>";
            text.color = Color.yellow;
            text.fontSize = 40; 
            text.alignment = TextAlignmentOptions.Center;
            text.rectTransform.sizeDelta = new Vector2(480, 180);
            text.rectTransform.localPosition = new Vector3(0, 0, -1);
        }

        private void Update()
        {
            if (_hudRoot == null || !_hudRoot.activeInHierarchy) return;

            var cam = Camera.main;
            if (cam == null) return;

            float distance = 0.6f;
            float offsetX = 0f;
            float offsetY = 0.18f; 

            _hudRoot.transform.position = cam.transform.position + cam.transform.forward * distance 
                                        + cam.transform.right * offsetX 
                                        + cam.transform.up * offsetY;
            
            _hudRoot.transform.rotation = cam.transform.rotation;
            _hudRoot.transform.localScale = Vector3.one * 0.0008f;
        }

        private void OnDestroy()
        {
            if (Instance == this) SceneManager.sceneLoaded -= OnSceneLoaded;
        }
    }
}
