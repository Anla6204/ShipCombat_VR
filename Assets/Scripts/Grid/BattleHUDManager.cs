using UnityEngine;
using TMPro;
using System.Collections;

public class BattleHUDManager : MonoBehaviour
{
    public static BattleHUDManager Instance;

    [Header("Turn Indicators")]
    public TextMeshPro playerTurnText;
    public TextMeshPro enemyTurnText;

    [Header("Event Message")]
    public TextMeshPro eventText;
    public float messageDuration = 2.0f;

    private Coroutine _eventCoroutine;
    private string _lastMessage;
    private float _lastMessageTime;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        if (eventText != null) eventText.text = "";
        
        // Subscribe to turn changes
        if (BattleTurnManager.Instance != null)
        {
            BattleTurnManager.Instance.OnTurnChanged += UpdateTurnDisplay;
            UpdateTurnDisplay(BattleTurnManager.Instance.currentBattleTurn);
        }
    }

    private void OnDestroy()
    {
        if (BattleTurnManager.Instance != null)
        {
            BattleTurnManager.Instance.OnTurnChanged -= UpdateTurnDisplay;
        }
    }

    public void UpdateTurnDisplay(BattleTurn turn)
    {
        bool isPlayerTurn = (turn == BattleTurn.Player);
        
        if (playerTurnText != null) 
            playerTurnText.color = isPlayerTurn ? Color.green : Color.gray;
            
        if (enemyTurnText != null)
            enemyTurnText.color = isPlayerTurn ? Color.gray : Color.red;

        ShowEventMessage(isPlayerTurn ? "YOUR TURN" : "ENEMY TURN");
    }

    public void ShowEventMessage(string message)
    {
        if (eventText == null) return;

        // Prevent duplicate messages in the same frame or very short window (e.g. 5x "SUNK")
        if (message == _lastMessage && Time.time - _lastMessageTime < 0.1f) return;

        _lastMessage = message;
        _lastMessageTime = Time.time;

        if (_eventCoroutine != null) StopCoroutine(_eventCoroutine);
        _eventCoroutine = StartCoroutine(DisplayMessageRoutine(message));
    }

    private IEnumerator DisplayMessageRoutine(string message)
    {
        eventText.text = message;
        
        // Simple color based on message
        if (message.Contains("HIT")) eventText.color = Color.orange;
        else if (message.Contains("MISS")) eventText.color = Color.white;
        else if (message.Contains("SUNK")) eventText.color = Color.red;
        else if (message.Contains("YOUR")) eventText.color = Color.green;
        else eventText.color = Color.yellow;

        yield return new WaitForSeconds(messageDuration);
        eventText.text = "";
        _eventCoroutine = null;
    }
}
