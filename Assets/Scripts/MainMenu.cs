using UnityEngine;

public class MainMenu : MonoBehaviour
{
    [Header("Arrastra aquí el Canvas del Menú")]
    [SerializeField] private GameObject menuUI;

    private void Start()
    {
        // Retrasamos la aparición del menú un instante (0.05 segundos) 
        // para asegurarnos de que sobreescribe las opciones del GameManager y PlayerController
        Invoke("ShowMenu", 0.05f);
    }

    private void ShowMenu()
    {
        Time.timeScale = 0f;
        
        if (menuUI != null)
        {
            menuUI.SetActive(true);
        }

        // Liberamos el ratón para poder hacer clic en los botones
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    // Called when the Play button is clicked
    public void PlayGame()
    {
        Debug.Log("Starting Game...");
        
        // Ocultamos el menú
        if (menuUI != null)
        {
            menuUI.SetActive(false);
        }

        // Reanudamos el tiempo del juego para que los enemigos y el jugador se muevan
        Time.timeScale = 1f;

        // Volvemos a bloquear y ocultar el ratón para poder jugar cómodamente
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Called when the Quit button is clicked
    public void QuitGame()
    {
        Debug.Log("Quitting Game...");
        Application.Quit();
        
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
