using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    // Singleton instance
    public static GameManager Instance { get; private set; }

    [Header("Game Stats")]
    public int currentRound = 1;
    public int totalPoints = 0;

    [Header("UI Elements")]
    public TextMeshProUGUI roundText;
    public TextMeshProUGUI pointsText;
    public GameObject gameOverPanel; // Panel para mostrar al perder

    void Awake()
    {
        // Configuramos el Singleton pero quitamos DontDestroyOnLoad
        // Para que las rondas, puntos y la UI se reinicien al recargar la escena
        Instance = this;
    }

    void Start()
    {
        // Asegurarnos de que el panel de Game Over empiece desactivado
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }
        
        // Asegurar que el tiempo fluye normal (por si reiniciamos)
        Time.timeScale = 1f;

        UpdateUI();
    }

    // Method to add points
    public void AddPoints(int pointsToAdd)
    {
        totalPoints += pointsToAdd;
        Debug.Log($"Points added: {pointsToAdd}. Total Points: {totalPoints}");
        UpdateUI();
    }

    // Method to advance to the next round
    public void NextRound()
    {
        currentRound++;
        Debug.Log($"Round advanced! Current Round: {currentRound}");
        UpdateUI();
        // Add logic to spawn more zombies or increase difficulty here
    }

    public void UpdateUI()
    {
        if (roundText != null) roundText.text = "Ronda: " + currentRound;
        if (pointsText != null) pointsText.text = "Puntos: " + totalPoints;
    }

    public void TriggerGameOver()
    {
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }
        
        // Pausar el juego
        Time.timeScale = 0f;
        
        // Liberar el cursor para que el jugador pueda darle click al botón de reiniciar
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    [Header("Scene Management")]
    [Tooltip("Escribe el nombre de la escena de tu mapa aquí. Si lo dejas vacío, recargará la escena actual.")]
    public string sceneToLoadOnRestart = "";

    public void RestartGame()
    {
        Time.timeScale = 1f;
        
        // Si escribiste el nombre de tu mapa en el Inspector, cargará esa escena.
        // Si no, simplemente recargará la escena en la que estás.
        if (string.IsNullOrEmpty(sceneToLoadOnRestart))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
        else
        {
            SceneManager.LoadScene(sceneToLoadOnRestart);
        }
    }
}
