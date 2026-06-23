using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class ZombieAI : MonoBehaviour
{
    private NavMeshAgent agent;
    private Transform playerTransform;
    private PlayerHealth playerHealth;

    [Header("Animation")]
    public Animator animator; // Referencia al componente Animator

    [Header("Attack Settings")]
    public float attackRange = 2f;
    public int attackDamage = 10;
    public float attackCooldown = 1.5f;
    private float lastAttackTime;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        if (animator == null) animator = GetComponentInChildren<Animator>();
        
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            playerTransform = player.transform;
            playerHealth = player.GetComponent<PlayerHealth>();
        }
        else
        {
            Debug.LogWarning("Player not found! Make sure the player has the 'Player' tag.");
        }
    }

    void Update()
    {
        if (playerTransform != null)
        {
            // Moverse hacia el jugador
            agent.SetDestination(playerTransform.position);

            // Le decimos al Animator a qué velocidad nos movemos
            if (animator != null)
            {
                animator.SetFloat("Speed", agent.velocity.magnitude);
            }

            // Comprobar la distancia para atacar
            float distanceToPlayer = Vector3.Distance(transform.position, playerTransform.position);
            
            if (distanceToPlayer <= attackRange)
            {
                AttackPlayer();
            }
        }
    }

    void AttackPlayer()
    {
        // Solo atacar si ha pasado el tiempo de enfriamiento
        if (Time.time >= lastAttackTime + attackCooldown)
        {
            // Lanzar la animación de ataque
            if (animator != null)
            {
                animator.SetTrigger("Attack");
            }

            if (playerHealth != null)
            {
                playerHealth.TakeDamage(attackDamage);
                Debug.Log("Zombie atacó al jugador!");
            }
            lastAttackTime = Time.time;
        }
    }
}
