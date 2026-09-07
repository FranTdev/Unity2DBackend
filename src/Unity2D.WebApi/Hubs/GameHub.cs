using Microsoft.AspNetCore.SignalR;
using Unity2D.Application.DTOs;

namespace Unity2D.WebApi.Hubs;

public class GameHub : Hub
{
    public override async Task OnConnectedAsync()
    {
        // Aseguramos que el cliente entre al grupo "Lobby" apenas se conecta
        await Groups.AddToGroupAsync(Context.ConnectionId, "Lobby");
        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        // Notificar a los demás jugadores que un jugador se ha desconectado
        await Clients.OthersInGroup("Lobby").SendAsync("OnPlayerLeft", Context.ConnectionId);
        await base.OnDisconnectedAsync(exception);
    }

    public async Task JoinRoom(string roomName)
    {
        if (string.IsNullOrWhiteSpace(roomName)) return;
        await Groups.AddToGroupAsync(Context.ConnectionId, roomName);
    }

    public async Task LeaveRoom(string roomName)
    {
        if (string.IsNullOrWhiteSpace(roomName)) return;
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, roomName);
    }

    public async Task SendMovement(PlayerMovementDto movement)
    {
        movement.PlayerId = Context.ConnectionId;
        
        // Retransmitir a TODOS los demás jugadores en "Lobby"
        await Clients.OthersInGroup("Lobby").SendAsync("OnPlayerMoved", movement);
    }

    public async Task SendChatMessage(ChatMessageDto message)
    {
        message.SenderId = Context.ConnectionId;
        string room = string.IsNullOrEmpty(message.RoomId) ? "Lobby" : message.RoomId;

        // Retransmitir mensaje de chat
        await Clients.OthersInGroup(room).SendAsync("OnChatMessageReceived", message);
    }
}