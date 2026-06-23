using UnityEngine;
using TMPro;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 100;
    private int currentHealth;
    private bool isDead = false; // Añadido para evitar que muera múltiples veces

    [Header("UI Elements")]
    public TextMeshProUGUI healthText;

    void Start()
    {
        currentHealth = maxHealth;
        isDead = false;
        UpdateHealthUI();
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return; // Si ya está muerto, ignorar daño

        currentHealth -= damage;
        Debug.Log("Player Health: " + currentHealth);
        UpdateHealthUI();

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void UpdateHealthUI()
    {
        if (healthText != null)
        {
            healthText.text = "Salud: " + currentHealth;
        }
    }

    void Die()
    {
        if (isDead) return;
        isDead = true;
        
        Debug.Log("Player Died!");
        
        // NO destruimos ni desactivamos el gameObject para no perder la cámara principal.
        // Desactivamos los controles (opcional, pero buena práctica) para que no dispare o se mueva en el Game Over.
        PlayerController controller = GetComponent<PlayerController>();
        if (controller != null) controller.enabled = false;
        
        PlayerShoot shoot = GetComponent<PlayerShoot>();
        if (shoot != null) shoot.enabled = false;

        // Llamamos al GameManager que se encarga de mostrar el panel, pausar (Time.timeScale = 0) y desbloquear cursor
        if (GameManager.Instance != null)
        {
            GameManager.Instance.TriggerGameOver();
        }
    }
}
