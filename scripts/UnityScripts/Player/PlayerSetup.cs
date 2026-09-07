using TMPro;
using UnityEngine;

public class PlayerSetup : MonoBehaviour
{
    [Header("Componentes Visuales")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private TextMeshPro nameText;

    [Header("Catalogo de Avatares")]
    [SerializeField] private Sprite[] avatarSprites;

    private void Start()
    {
        ApplyPlayerData();
    }

    private void ApplyPlayerData()
    {
        if (NetworkManager.Instance == null) return;

        if (nameText != null)
        {
            nameText.text = NetworkManager.Instance.PlayerName;
        }

        int avatarIndex = NetworkManager.Instance.PlayerAvatarIndex;

        if (spriteRenderer != null && avatarSprites != null && avatarIndex >= 0 && avatarIndex < avatarSprites.Length)
        {
            spriteRenderer.sprite = avatarSprites[avatarIndex];
        }
        else
        {
            Debug.LogWarning($"Invalid avatar index: {avatarIndex}");
        }
    }
}
