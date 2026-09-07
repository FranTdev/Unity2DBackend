using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MainMenu : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private TMP_InputField playerNameInput;
    [SerializeField] private TMP_Dropdown avatarDropdown; // Referencia al Dropdown

    private void Start()
    {
        // Cargar nombre guardado
        if (PlayerPrefs.HasKey("SavedPlayerName") && playerNameInput != null)
        {
            playerNameInput.text = PlayerPrefs.GetString("SavedPlayerName");
        }

        // Cargar avatar guardado
        if (PlayerPrefs.HasKey("SavedAvatarIndex") && avatarDropdown != null)
        {
            avatarDropdown.value = PlayerPrefs.GetInt("SavedAvatarIndex");
        }
    }

    public void PlayGame()
    {
        if (playerNameInput == null) return;

        string pName = playerNameInput.text.Trim();
        if (string.IsNullOrEmpty(pName))
        {
            Debug.LogWarning("El nombre del jugador no puede estar vacío.");
            return;
        }

        int selectedAvatar = avatarDropdown != null ? avatarDropdown.value : 0;

        // Guardar preferencias localmente
        PlayerPrefs.SetString("SavedPlayerName", pName);
        PlayerPrefs.SetInt("SavedAvatarIndex", selectedAvatar);

        // Enviar datos al NetworkManager inmortal
        if (NetworkManager.Instance != null)
        {
            NetworkManager.Instance.PlayerName = pName;
            NetworkManager.Instance.PlayerAvatarIndex = selectedAvatar;
        }

        // Cargar escena de juego
        SceneManager.LoadScene("GameScene");
    }

    public void QuitGame()
    {
        Debug.Log("El juego se ha cerrado");
        Application.Quit();
    }
}