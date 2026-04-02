using System.Collections;
using UnityEngine;
using UnityEngine.Events; // Needed for the OnDeath event

public class Health : MonoBehaviour
{
    // Existing variables
    public float currentHealth = 100f;
    public float maxHealth = 100f;
    
    // NEW: Event to trigger on death
    public UnityEvent OnDeath; 
    
    [Header("Damage Display")]
    [Tooltip("Prefab for floating damage numbers. If null, will try to create one automatically.")]
    public GameObject damageNumberPrefab;

    [Tooltip("Offset above the ship or hit point to show damage numbers")]
    public Vector3 damageNumberOffset = new Vector3(0, 12f, 0);

    [Tooltip("Overall scale of the damage number text")]
    public float damageNumberScale = 4f;

    [Tooltip("Minimum vertical height (in world units) to spawn damage numbers above the ship.")]
    public float damageNumberMinHeight = 10f;

    [Header("Damage Number Debug")]
    [Tooltip("How many damage numbers to spawn per hit (set >1 for debugging visibility).")]
    public int damageNumberBurstCount = 3;
    [Tooltip("Seconds between repeated damage numbers in the burst.")]
    public float damageNumberBurstInterval = 0.1f;

    void Start()
    {
        // Initialize max health if not set
        maxHealth = currentHealth; 
    }

    public void TakeDamage(float damageAmount, Vector3? hitPoint = null)
    {
        currentHealth -= damageAmount;
        
        // Show damage number
        ShowDamageNumber(damageAmount, hitPoint);

        if (currentHealth <= 0)
        {
            Die();
        }
    }
    
    void ShowDamageNumber(float damage, Vector3? hitPoint)
    {
        // Determine spawn position (always above the ship so it's easy to see)
        Vector3 adjustedOffset = damageNumberOffset;
        adjustedOffset.y = Mathf.Max(adjustedOffset.y, damageNumberMinHeight);
        Vector3 spawnPosition = transform.position + adjustedOffset;

        if (gameObject.activeInHierarchy)
        {
            StartCoroutine(SpawnDamageNumberBurst(damage, spawnPosition));
        }
    }

    IEnumerator SpawnDamageNumberBurst(float damage, Vector3 spawnPosition)
    {
        int count = Mathf.Max(1, damageNumberBurstCount);
        for (int i = 0; i < count; i++)
        {
            SpawnSingleDamageNumber(damage, spawnPosition);

            if (i < count - 1 && damageNumberBurstInterval > 0f)
            {
                yield return new WaitForSeconds(damageNumberBurstInterval);
            }
            else
            {
                yield return null;
            }
        }
    }

    void SpawnSingleDamageNumber(float damage, Vector3 spawnPosition)
    {
        GameObject damageObj = null;

        if (damageNumberPrefab != null)
        {
            damageObj = Instantiate(damageNumberPrefab, spawnPosition, Quaternion.identity);
        }
        else
        {
            // Create a simple damage number if no prefab is assigned
            damageObj = new GameObject("DamageNumber");
            damageObj.transform.position = spawnPosition;
            DamageNumber damageNumber = damageObj.AddComponent<DamageNumber>();
            damageNumber.SetDamage(damage);
        }

        if (damageObj != null)
        {
            damageObj.transform.localScale = Vector3.one * damageNumberScale;

            DamageNumber dn = damageObj.GetComponent<DamageNumber>();
            if (dn == null)
            {
                dn = damageObj.AddComponent<DamageNumber>();
            }
            dn.SetDamage(damage);
        }
    }

    void Die()
    {
        // Trigger the OnDeath event (ScoreManager listens here)
        OnDeath.Invoke(); 

        NotifyEnemyDestroyed();

        // Destroy the GameObject (The ship root)
        Destroy(gameObject); 
    }

    void NotifyEnemyDestroyed()
    {
        EnemyShipAI enemyAI = GetComponent<EnemyShipAI>();
        if (enemyAI == null && transform.root != transform)
        {
            enemyAI = transform.root.GetComponent<EnemyShipAI>();
        }

        if (enemyAI != null)
        {
            BattleMessageDisplay.Instance?.ShowMessage("The enemy ship is destroyed!");
            ScoreManager.Instance?.AddScore(100); // Give 100 points per enemy ship
        }
    }
}