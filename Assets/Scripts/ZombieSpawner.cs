using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ZombieSpawner : MonoBehaviour
{
    [Header("Spawner Settings")]
    public GameObject zombiePrefab;
    public Transform[] spawnPoints;
    
    [Header("Wave Settings")]
    public int zombiesPerRound = 5;
    public float spawnDelay = 2f;
    public float timeBetweenRounds = 5f;

    private int currentZombiesAlive = 0;
    private int zombiesSpawnedThisRound = 0;
    private bool isSpawning = false;

    void Start()
    {
        // Comenzamos la primera ronda
        StartCoroutine(StartNextRound());
    }

    void Update()
    {
        // Si ya aparecieron todos los zombies de la ronda y ya no queda ninguno vivo
        if (!isSpawning && zombiesSpawnedThisRound >= zombiesPerRound && currentZombiesAlive == 0)
        {
            StartCoroutine(StartNextRound());
        }
    }

    IEnumerator StartNextRound()
    {
        isSpawning = true;
        
        // Avisamos al GameManager (opcional)
        if (GameManager.Instance != null && zombiesSpawnedThisRound > 0)
        {
            GameManager.Instance.NextRound();
        }

        Debug.Log("Siguiente ronda empieza en " + timeBetweenRounds + " segundos...");
        yield return new WaitForSeconds(timeBetweenRounds);

        // Aumentamos la dificultad para la próxima ronda
        if (zombiesSpawnedThisRound > 0)
        {
            zombiesPerRound += 2; // Aparecerán 2 zombies más cada ronda
        }

        zombiesSpawnedThisRound = 0;
        
        // Empezamos a aparecer zombies
        while (zombiesSpawnedThisRound < zombiesPerRound)
        {
            SpawnZombie();
            yield return new WaitForSeconds(spawnDelay);
        }

        isSpawning = false;
    }

    void SpawnZombie()
    {
        if (spawnPoints.Length == 0 || zombiePrefab == null) return;

        // Elegir un punto de aparición al azar
        int randomIndex = Random.Range(0, spawnPoints.Length);
        Transform selectedPoint = spawnPoints[randomIndex];

        // Crear el zombie
        GameObject newZombie = Instantiate(zombiePrefab, selectedPoint.position, selectedPoint.rotation);
        
        // Registrar que hay un zombie más vivo
        currentZombiesAlive++;
        zombiesSpawnedThisRound++;

        // Escuchar cuando el zombie muera para restarlo del contador
        ZombieHealth zombieHealth = newZombie.GetComponent<ZombieHealth>();
        if (zombieHealth != null)
        {
            // Usamos un pequeño truco para saber cuando se destruye
            zombieHealth.StartCoroutine(TrackZombieDeath(newZombie));
        }
    }

    IEnumerator TrackZombieDeath(GameObject zombie)
    {
        // Esperamos hasta que el objeto del zombie sea nulo (es decir, fue destruido por Die())
        while (zombie != null)
        {
            yield return null;
        }
        currentZombiesAlive--;
    }
}
