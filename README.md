# Unity2DBackend

A small ASP.NET Core (.NET 9) server with a SignalR hub for 2D multiplayer games in Unity,
plus the Unity client scripts.

I made it to learn how a Unity client and a .NET server talk in real time with SignalR.
It is a starting point, not a finished game backend.

## What it does

Server (`src/Unity2D.WebApi`):

- `GET /` returns the server status and the hub path. `GET /health` returns `Healthy`.
- The SignalR hub is at `/hubs/game`. Every client joins the group `Lobby` when it connects.
- Hub methods:
  - `SendMovement(PlayerMovementDto)`: sends the position to the other players as `OnPlayerMoved`.
  - `SendChatMessage(ChatMessageDto)`: sends the message to the other players in the room as
    `OnChatMessageReceived`.
  - `JoinRoom(name)` and `LeaveRoom(name)`.
  - When a client leaves, the others get `OnPlayerLeft`.
- JSON keeps PascalCase names, so the Unity DTOs match the server DTOs.
- CORS allows any origin, so the Unity editor and WebGL builds can connect.

Unity client (`scripts/UnityScripts`): a network manager, a spawner for remote players,
a player controller that sends its position only after it moves past a small distance,
a chat UI with a proximity mode (10 units by default), and a main menu.

`scripts/build-signalr-unity.sh` (or `.bat`) builds the SignalR client DLLs for
.NET Standard 2.1, so you can copy them into `Assets/Plugins` in Unity.

## Projects

The solution `Unity2DBackend.slnx` has four projects: `Domain`, `Application`, `Infrastructure`
and `WebApi`. Today only `WebApi` and the DTOs in `Application` have real code. `Domain` has
`Player` and `InteractiveNode` entities that nothing uses yet. `Infrastructure` is empty.

## How to run it

You need the .NET 9 SDK.

```bash
dotnet run --project src/Unity2D.WebApi
```

With `dotnet run` the server uses the port in `launchSettings.json` (http://localhost:5095).
The Unity `NetworkManager` connects to `http://localhost:5240/hubs/game` by default, so change
one of them to match.

With Docker the server listens on port 5240:

```bash
docker compose up -d --build
```

The compose file also starts PostgreSQL and Redis, but the server does not use them yet.
The database password in the compose file is only for local use.

## What is missing

- No database. Players and messages are not saved.
- No login. The player id is the SignalR connection id.
- Proximity chat is filtered on the client, not on the server.
- No tests.
- There are two `NetworkManager.cs` files in `scripts/UnityScripts`. The one in `Networking/`
  is the newer one.
