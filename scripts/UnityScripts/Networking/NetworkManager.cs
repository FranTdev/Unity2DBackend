using Microsoft.AspNetCore.SignalR.Client;
using System;
using System.Threading.Tasks;
using UnityEngine;
using Microsoft.Extensions.DependencyInjection;

public class NetworkManager : MonoBehaviour
{
    public static NetworkManager Instance { get; private set; }

    [Header("Configuración de Red")]
    [SerializeField] private string hubUrl = "http://localhost:5240/hubs/game";

    public string PlayerName { get; set; } = "Jugador";
    public int PlayerAvatarIndex { get; set; } = 0;
    public string CurrentRoomId { get; set; } = "Lobby";

    public string ConnectionId => hubConnection != null ? hubConnection.ConnectionId : string.Empty;
    public HubConnection hubConnection;

    public event Action<ChatMessageDto> OnChatMessageReceived;
    public event Action<PlayerMovementDto> OnPlayerMovedReceived;
    public event Action<string> OnPlayerLeftReceived;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            // Asegurar que el despachador del hilo principal se inicialice en el hilo principal de Unity
            UnityMainThreadDispatcher.Instance();
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    private async void Start()
    {
        await InitializeSignalR();
    }

    private async Task InitializeSignalR()
    {
        hubConnection = new HubConnectionBuilder()
            .WithUrl(hubUrl)
            .AddJsonProtocol(options =>
            {
                // 1. Permite serializar campos públicos
                options.PayloadSerializerOptions.IncludeFields = true;

                // 2. Mantiene los nombres exactos de C# (PascalCase: PositionX, SenderUsername, etc.)
                options.PayloadSerializerOptions.PropertyNamingPolicy = null;
            })
            .WithAutomaticReconnect()
            .Build();

        RegisterHubHandlers();

        try
        {
            await hubConnection.StartAsync();
            Debug.Log("[NetworkManager] Conexión establecida con SignalR con éxito. ConnectionID: " + ConnectionId);
        }
        catch (Exception ex)
        {
            Debug.LogError($"[NetworkManager] Error al conectar con SignalR: {ex.Message}");
        }
    }

    private void RegisterHubHandlers()
    {
        if (hubConnection == null) return;

        // 1. Recepción de Movimiento
        hubConnection.On<PlayerMovementDto>("OnPlayerMoved", (movementDto) =>
        {
            Debug.Log($"[NetworkManager] Recibido movimiento de: {movementDto?.PlayerId} ({movementDto?.Username}) en pos ({movementDto?.PositionX}, {movementDto?.PositionY})");

            UnityMainThreadDispatcher.Instance().Enqueue(() =>
            {
                OnPlayerMovedReceived?.Invoke(movementDto);
            });
        });

        // 2. Recepción de Chat
        hubConnection.On<ChatMessageDto>("OnChatMessageReceived", (chatDto) =>
        {
            Debug.Log($"[NetworkManager] Recibido mensaje de {chatDto?.SenderUsername}: {chatDto?.Message}");

            UnityMainThreadDispatcher.Instance().Enqueue(() =>
            {
                OnChatMessageReceived?.Invoke(chatDto);
            });
        });

        // 3. Jugador desconectado
        hubConnection.On<string>("OnPlayerLeft", (connectionId) =>
        {
            Debug.Log($"[NetworkManager] Jugador desconectado: {connectionId}");

            UnityMainThreadDispatcher.Instance().Enqueue(() =>
            {
                OnPlayerLeftReceived?.Invoke(connectionId);
            });
        });
    }

    public async Task SendMovement(Vector2 position, string direction)
    {
        if (hubConnection == null || hubConnection.State != HubConnectionState.Connected) return;

        var dto = new PlayerMovementDto
        {
            PlayerId = ConnectionId,
            Username = string.IsNullOrEmpty(PlayerName) ? "Jugador" : PlayerName,
            PositionX = position.x,
            PositionY = position.y,
            Direction = direction,
            AvatarIndex = PlayerAvatarIndex
        };

        Debug.Log($"[Local Outgoing] Enviando Pos: ({dto.PositionX}, {dto.PositionY})");

        await hubConnection.SendAsync("SendMovement", dto);
    }

    public async Task SendChatMessage(string messageText, Vector2 currentPosition)
    {
        if (hubConnection == null || hubConnection.State != HubConnectionState.Connected) return;

        var dto = new ChatMessageDto
        {
            SenderId = ConnectionId,
            SenderUsername = string.IsNullOrEmpty(PlayerName) ? "Jugador" : PlayerName,
            Message = messageText,
            RoomId = string.IsNullOrEmpty(CurrentRoomId) ? "Lobby" : CurrentRoomId,
            SenderX = currentPosition.x,
            SenderY = currentPosition.y,
            IsProximity = true
        };

        Debug.Log($"[Local Outgoing Chat] Enviando: {dto.SenderUsername} -> {dto.Message}");

        await hubConnection.SendAsync("SendChatMessage", dto);
    }

    public async Task JoinRoom(string newRoomId)
    {
        if (hubConnection == null || hubConnection.State != HubConnectionState.Connected) return;
        if (string.IsNullOrEmpty(newRoomId)) return;

        await hubConnection.SendAsync("JoinRoom", newRoomId);
        CurrentRoomId = newRoomId;
    }

    public async Task LeaveRoom(string roomName)
    {
        if (hubConnection == null || hubConnection.State != HubConnectionState.Connected) return;
        if (string.IsNullOrEmpty(roomName)) return;

        await hubConnection.SendAsync("LeaveRoom", roomName);
    }

    private async void OnDestroy()
    {
        if (hubConnection != null)
        {
            await hubConnection.StopAsync();
            await hubConnection.DisposeAsync();
        }
    }
}