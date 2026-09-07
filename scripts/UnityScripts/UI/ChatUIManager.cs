using System.Threading.Tasks; // Corrección para Task
using UnityEngine; // Corrección para Vector2, Transform, Debug
using UnityEngine.UI;
using TMPro;

public class ChatUIManager : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private TextMeshProUGUI textChatHistory;
    [SerializeField] private TMP_InputField inputChatMessage;
    [SerializeField] private Button btnSendChat;
    [SerializeField] private ScrollRect scrollRect;

    [Header("Configuración Espacial")]
    [SerializeField] private Transform playerTransform;
    [SerializeField] private float maxProximityDistance = 10f;

    private bool isSubscribed = false;

    private void OnEnable()
    {
        TrySubscribe();

        if (btnSendChat != null) btnSendChat.onClick.AddListener(OnSendButtonClicked);
        if (inputChatMessage != null) inputChatMessage.onSubmit.AddListener(OnInputSubmit);
    }

    private void Start()
    {
        TrySubscribe();
    }

    private void OnDisable()
    {
        Unsubscribe();

        if (btnSendChat != null) btnSendChat.onClick.RemoveListener(OnSendButtonClicked);
        if (inputChatMessage != null) inputChatMessage.onSubmit.RemoveListener(OnInputSubmit);
    }

    private void TrySubscribe()
    {
        if (!isSubscribed && NetworkManager.Instance != null)
        {
            NetworkManager.Instance.OnChatMessageReceived += HandleMessageReceived;
            isSubscribed = true;
        }
    }

    private void Unsubscribe()
    {
        if (isSubscribed && NetworkManager.Instance != null)
        {
            NetworkManager.Instance.OnChatMessageReceived -= HandleMessageReceived;
            isSubscribed = false;
        }
    }

    private async void OnSendButtonClicked() => await SendCurrentMessage();
    private async void OnInputSubmit(string text) => await SendCurrentMessage();

    private async Task SendCurrentMessage()
    {
        if (inputChatMessage == null) return;

        string messageText = inputChatMessage.text.Trim();
        if (string.IsNullOrEmpty(messageText)) return;

        inputChatMessage.text = "";
        inputChatMessage.ActivateInputField();

        string myName = NetworkManager.Instance != null ? NetworkManager.Instance.PlayerName : "Yo";
        AppendMessage(myName, messageText);

        Vector2 currentPos = playerTransform != null ? (Vector2)playerTransform.position : Vector2.zero;

        if (NetworkManager.Instance != null)
        {
            await NetworkManager.Instance.SendChatMessage(messageText, currentPos);
        }
    }

    private void HandleMessageReceived(ChatMessageDto dto)
    {
        if (NetworkManager.Instance != null && !string.IsNullOrEmpty(NetworkManager.Instance.ConnectionId))
        {
            // Si el mensaje lo enviamos nosotros mismos, lo ignoramos (ya se agregó localmente)
            if (dto.SenderId.Equals(NetworkManager.Instance.ConnectionId, System.StringComparison.OrdinalIgnoreCase))
                return;
        }

        // Comprobación opcional de proximidad
        if (dto.IsProximity && playerTransform != null)
        {
            Vector2 senderPos = new Vector2(dto.SenderX, dto.SenderY);
            float distance = Vector2.Distance(playerTransform.position, senderPos);

            // Si la distancia es mayor al rango, descartamos el mensaje
            if (distance > maxProximityDistance)
            {
                Debug.LogWarning($"[ChatUI] Mensaje descartado por proximidad. Distancia: {distance} (Max: {maxProximityDistance})");
                return;
            }
        }

        // Formatear la etiqueta del usuario emisor
        string username = string.IsNullOrEmpty(dto.SenderUsername) ? "Remoto" : dto.SenderUsername;
        AppendMessage(username, dto.Message);
    }

    private void AppendMessage(string sender, string message)
    {
        if (textChatHistory != null)
        {
            textChatHistory.text += $"<b><color=#4CAF50>{sender}:</color></b> {message}\n";
            Canvas.ForceUpdateCanvases();
            if (scrollRect != null)
            {
                scrollRect.verticalNormalizedPosition = 0f;
            }
        }
    }
}