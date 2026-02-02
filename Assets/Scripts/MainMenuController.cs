using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    private VisualElement _root;
    private Button _playButton;
    private Button _settingsButton;
    private Button _tutorialButton;
    private Button _exitButton;
    private VisualElement _settingsPanel;
    private VisualElement _tutorialPanel;

    private void Awake()
    {
        var uiDocument = GetComponent<UIDocument>();
        _root = uiDocument.rootVisualElement;

        // cache all buttons
        _playButton = _root.Q<Button>("btn-play");
        _settingsButton = _root.Q<Button>("btn-settings");
        _tutorialButton = _root.Q<Button>("btn-tutorial");
        _exitButton = _root.Q<Button>("btn-exit");
        _settingsPanel = _root.Q<VisualElement>("settings-panel");
        _tutorialPanel = _root.Q<VisualElement>("tutorial-panel");

        // ensure cursor is visible and unlocked
        UnityEngine.Cursor.visible = true;
        UnityEngine.Cursor.lockState = CursorLockMode.None;
        Application.targetFrameRate = 60;

        // disable movement inputs while menu active
        var controller = FindObjectOfType<StarterAssets.ThirdPersonController>();
        var input = FindObjectOfType<StarterAssets.StarterAssetsInputs>();
        if (controller) controller.enabled = false;
        if (input) input.enabled = false;

        // UI fullscreen scale behaviour
        _root.style.width = new Length(100, LengthUnit.Percent);
        _root.style.height = new Length(100, LengthUnit.Percent);
        _root.style.justifyContent = Justify.Center;
        _root.style.alignItems = Align.Center;
        _root.style.flexDirection = FlexDirection.Column;
        _root.style.scale = new Scale(new Vector3(1f, 1f, 1f));

        _playButton.clicked += OnPlayClicked;
        _settingsButton.clicked += OnSettingsClicked;
        _tutorialButton.clicked += OnTutorialClicked;
        _exitButton.clicked += OnExitClicked;

        // clear any GC domain handles leftover
        System.GC.Collect();
        System.GC.WaitForPendingFinalizers();
    }

    private void Update()
    {
        // maintain visible cursor every frame in case UnityUI hides it
        if (!UnityEngine.Cursor.visible) UnityEngine.Cursor.visible = true;
        if (UnityEngine.Cursor.lockState != CursorLockMode.None) UnityEngine.Cursor.lockState = CursorLockMode.None;
    }

    private void OnPlayClicked()
    {
        SceneManager.LoadScene("Map 1");
    }

    private void OnSettingsClicked()
    {
        _settingsPanel.style.display = _settingsPanel.style.display == DisplayStyle.None ? DisplayStyle.Flex : DisplayStyle.None;
    }

    private void OnTutorialClicked()
    {
        _tutorialPanel.style.display = _tutorialPanel.style.display == DisplayStyle.None ? DisplayStyle.Flex : DisplayStyle.None;
    }

    private void OnExitClicked()
    {
        Application.Quit();
    }
}