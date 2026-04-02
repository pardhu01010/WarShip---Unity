using UnityEngine;

public class EnemyWeaponSystem : MonoBehaviour
{
    [Header("Missile References")]
    public GameObject missilePrefab; 
    public Transform firePoint;      

    [Header("Firing Properties")]
    public float fireCooldown = 4.0f; // Missile launch cooldown
    private float nextFireTime;
    
    // The target is provided by the EnemyShipAI script
    private Transform currentTarget;

    void Start()
    {
        if (missilePrefab == null || firePoint == null)
        {
            Debug.LogError("Missile Prefab or Fire Point is missing on Enemy Weapon System!");
            enabled = false;
        }
    }

    // Called by EnemyShipAI to set the target and initiate a launch
    public void ManualLaunch(Transform target)
    {
        currentTarget = target;
        
        if (Time.time < nextFireTime) return;

        // 1. Instantiate the missile
        GameObject missileGO = Instantiate(missilePrefab, firePoint.position, firePoint.rotation);
        
        // 2. Set the target for the homing script
        EnemyMissile missileScript = missileGO.GetComponent<EnemyMissile>();
        if (missileScript != null)
        {
            missileScript.SetTarget(currentTarget);
        }
        
        // 3. Reset the cooldown
        nextFireTime = Time.time + fireCooldown;
    }
}