using UnityEngine;
using UnityEngine.AI; // Añadido para poder desactivar el NavMeshAgent

public class ZombieHealth : MonoBehaviour
{
    public int maxHealth = 50;
    private int currentHealth;
    public int pointsOnDeath = 10;
    private bool isDead = false;

    [Header("Animation")]
    public Animator animator;

    void Start()
    {
        currentHealth = maxHealth;
        if (animator == null) animator = GetComponentInChildren<Animator>();
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        currentHealth -= damage;
        
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        if (isDead) return;
        isDead = true;

        if (GameManager.Instance != null)
        {
            GameManager.Instance.AddPoints(pointsOnDeath);
        }

        // Lanzar animación de muerte
        if (animator != null)
        {
            animator.SetTrigger("Die");
        }

        // Desactivar componentes para que deje de perseguir y bloquear tiros/jugadores
        if (GetComponent<NavMeshAgent>() != null) GetComponent<NavMeshAgent>().enabled = false;
        if (GetComponent<ZombieAI>() != null) GetComponent<ZombieAI>().enabled = false;
        if (GetComponent<Collider>() != null) GetComponent<Collider>().enabled = false;
        
        // En lugar de destruir inmediatamente, esperamos 3 segundos para que termine su animación de muerte
        Destroy(gameObject, 3f);
    }
}
