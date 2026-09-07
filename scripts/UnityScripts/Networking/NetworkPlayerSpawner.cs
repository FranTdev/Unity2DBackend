using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class NetworkPlayerSpawner : MonoBehaviour
{
    [Header("Configuración de Prefabs")]
    [SerializeField] private GameObject remotePlayerPrefab;
    [SerializeField] private Sprite[] avatarSprites;

    private Dictionary<string, GameObject> activeRemotePlayers = new Dictionary<string, GameObject>();
    private bool isSubscribed = false;

    private void OnEnable()
    {
        TrySubscribe();
    }

    private void Start()
    {
        TrySubscribe();
    }

    private void OnDisable()
    {
        Unsubscribe();
    }

    private void TrySubscribe()
    {
        if (!isSubscribed && NetworkManager.Instance != null)
        {
            NetworkManager.Instance.OnPlayerMovedReceived += HandlePlayerMoved;
            NetworkManager.Instance.OnPlayerLeftReceived += HandlePlayerLeft;
            isSubscribed = true;
        }
    }

    private void Unsubscribe()
    {
        if (isSubscribed && NetworkManager.Instance != null)
        {
            NetworkManager.Instance.OnPlayerMovedReceived -= HandlePlayerMoved;
            NetworkManager.Instance.OnPlayerLeftReceived -= HandlePlayerLeft;
            isSubscribed = false;
        }
    }

    private void HandlePlayerMoved(PlayerMovementDto dto)
    {
        if (dto == null || string.IsNullOrEmpty(dto.PlayerId)) return;

        // Usar la propiedad ConnectionId expuesta en NetworkManager
        string myConnectionId = NetworkManager.Instance != null ? NetworkManager.Instance.ConnectionId : string.Empty;

        // Ignorar si el paquete proviene de nuestro propio cliente
        if (!string.IsNullOrEmpty(myConnectionId) && dto.PlayerId.Equals(myConnectionId, System.StringComparison.OrdinalIgnoreCase))
            return;

        // Si es la primera vez que recibimos movimiento de este jugador, lo instanciamos
        if (!activeRemotePlayers.ContainsKey(dto.PlayerId))
        {
            SpawnRemotePlayer(dto);
        }

        // Mover el objeto del jugador remoto
        if (activeRemotePlayers.TryGetValue(dto.PlayerId, out GameObject remotePlayer))
        {
            if (remotePlayer != null)
            {
                remotePlayer.transform.position = new Vector3(dto.PositionX, dto.PositionY, 0f);
            }
        }
    }

    private void SpawnRemotePlayer(PlayerMovementDto dto)
    {
        if (remotePlayerPrefab == null)
        {
            Debug.LogWarning("[NetworkPlayerSpawner] remotePlayerPrefab no está asignado en el Inspector.");
            return;
        }

        string displayName = string.IsNullOrEmpty(dto.Username) ? "Jugador Remoto" : dto.Username;
        Vector3 initialPos = new Vector3(dto.PositionX, dto.PositionY, 0f);
        GameObject newRemote = Instantiate(remotePlayerPrefab, initialPos, Quaternion.identity);
        newRemote.name = $"RemotePlayer_{dto.PlayerId}";

        // Asignar el texto del Nombre
        TextMeshPro nameText = newRemote.GetComponentInChildren<TextMeshPro>();
        if (nameText != null)
        {
            nameText.text = displayName;
        }

        // Asignar el Sprite del Avatar
        SpriteRenderer spriteRenderer = newRemote.GetComponentInChildren<SpriteRenderer>();
        if (spriteRenderer != null && avatarSprites != null && dto.AvatarIndex >= 0 && dto.AvatarIndex < avatarSprites.Length)
        {
            spriteRenderer.sprite = avatarSprites[dto.AvatarIndex];
        }

        activeRemotePlayers.Add(dto.PlayerId, newRemote);
    }

    private void HandlePlayerLeft(string playerId)
    {
        if (string.IsNullOrEmpty(playerId)) return;

        if (activeRemotePlayers.TryGetValue(playerId, out GameObject remotePlayer))
        {
            if (remotePlayer != null)
            {
                Destroy(remotePlayer);
            }
            activeRemotePlayers.Remove(playerId);
        }
    }
}