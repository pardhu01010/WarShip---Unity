using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Keeps a constant number of EnemyShipAI instances alive by spawning new ones
/// within a defined range whenever one is destroyed.
/// </summary>
public class EnemyShipSpawner : MonoBehaviour
{
    [Header("Spawning")]
    [Tooltip("Enemy prefab that contains EnemyShipAI + Health.")]
    public GameObject enemyPrefab;
    [Tooltip("Number of enemy ships to keep alive at all times.")]
    public int maxEnemies = 3;
    [Tooltip("Radius around the spawn center used when placing enemies.")]
    public float spawnRadius = 200f;
    [Tooltip("Vertical offset applied to the spawn position.")]
    public float spawnHeightOffset = 0f;
    [Tooltip("Delay before a new wave of respawns begins.")]
    public float respawnDelay = 3f;

    [Header("References")]
    [Tooltip("Optional center point for spawning. Defaults to this transform.")]
    public Transform spawnCenter;
    [Tooltip("Optional player target assigned to each EnemyShipAI.")]
    public Transform playerShip;

    private readonly List<EnemyShipAI> activeEnemies = new List<EnemyShipAI>();
    private bool respawnRoutineRunning;

    void Start()
    {
        if (spawnCenter == null)
        {
            spawnCenter = transform;
        }

        SpawnUntilFull();
    }

    void SpawnUntilFull()
    {
        while (activeEnemies.Count < maxEnemies)
        {
            SpawnEnemy();
        }
    }

    void SpawnEnemy()
    {
        if (enemyPrefab == null) return;

        Vector3 spawnPos = GetRandomSpawnPosition();
        Quaternion spawnRot = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
        GameObject clone = Instantiate(enemyPrefab, spawnPos, spawnRot);

        EnemyShipAI ai = clone.GetComponent<EnemyShipAI>();
        if (ai != null && playerShip != null)
        {
            ai.target = playerShip;
        }

        Health health = clone.GetComponent<Health>();
        if (health != null)
        {
            if (health.OnDeath == null)
            {
                health.OnDeath = new UnityEvent();
            }
            health.OnDeath.AddListener(() => HandleEnemyDeath(ai));
        }

        if (ai != null)
        {
            activeEnemies.Add(ai);
        }
    }

    void HandleEnemyDeath(EnemyShipAI enemy)
    {
        activeEnemies.Remove(enemy);

        if (!respawnRoutineRunning)
        {
            StartCoroutine(RespawnRoutine());
        }
    }

    IEnumerator RespawnRoutine()
    {
        respawnRoutineRunning = true;
        yield return new WaitForSeconds(respawnDelay);

        SpawnUntilFull();
        respawnRoutineRunning = false;
    }

    Vector3 GetRandomSpawnPosition()
    {
        Vector2 offset2D = Random.insideUnitCircle * spawnRadius;
        Vector3 result = spawnCenter.position + new Vector3(offset2D.x, 0f, offset2D.y);
        result.y += spawnHeightOffset;
        return result;
    }
}

