using UnityEngine;

public class EnemyMissile : MonoBehaviour
{
    [Header("Movement")]
    public float launchSpeed = 200f; // Initial speed
    public float homingStrength = 0.5f; // How quickly the missile turns toward the target
    public float maxLifetime = 5f; // Prevents stray missiles
    private Transform target;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            // Initial push forward
            rb.linearVelocity = transform.forward * launchSpeed;
        }
        Destroy(gameObject, maxLifetime);
    }

    void FixedUpdate()
    {
        if (target != null && rb != null)
        {
            // Calculate the direction to the target
            Vector3 directionToTarget = (target.position - transform.position).normalized;
            
            // Calculate a new rotation that slowly turns towards the target direction
            Quaternion targetRotation = Quaternion.LookRotation(directionToTarget);
            
            // Slerp the rotation for a smooth turn (homing effect)
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.fixedDeltaTime * homingStrength);

            // Apply forward velocity based on the new direction
            rb.linearVelocity = transform.forward * launchSpeed;
        }
    }

    // Called by EnemyWeaponSystem to initialize the target
    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }

    // Optional: Collision/Damage logic (add your impact code here later)
    void OnCollisionEnter(Collision collision)
    {
        // Add damage logic here
        // Example: if (collision.gameObject.CompareTag("Player")) { ... }
        Destroy(gameObject); 
    }
}