using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class BoatBuoyancy : MonoBehaviour
{
    [Header("Buoyancy Settings")]
    public float waterLevel = 0.0f;
    [Tooltip("The upward force applied. Start around 1500 for a 1000 Mass ship.")]
    public float buoyancyForce = 1500f; // Adjusted for immediate stability
    public float verticalDamping = 20f; // Adjusted for less bobbing

    [Header("Scripted Stability")]
    [Tooltip("Aggressive force to stop pitching/rolling from recoil.")]
    public float angularStabilizationForce = 500f; 
    public float rotationDamping = 10f; 

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (rb == null)
        {
            Debug.LogError("BoatBuoyancy requires a Rigidbody component.");
            enabled = false;
            return;
        }
        rb.useGravity = true; 
    }

    void FixedUpdate()
    {
        float depth = waterLevel - transform.position.y;
        
        // --- 1. Apply Buoyancy (Vertical Force Only) ---
        if (depth > 0)
        {
            // Buoyancy Force: Pushes up based on depth (Mass * Buoyancy)
            Vector3 finalBuoyancyForce = Vector3.up * buoyancyForce * depth;
            rb.AddForce(finalBuoyancyForce, ForceMode.Force);

            // Damping: Stops vertical bouncing
            Vector3 dampingForce = Vector3.up * (-rb.linearVelocity.y * verticalDamping);
            rb.AddForce(dampingForce, ForceMode.Force);
        }

        // --- 2. SCRIPTED ROTATION STABILITY ---
        // Target: Level rotation, but keep current Yaw (Y rotation)
        Quaternion targetRotation = Quaternion.Euler(0, rb.rotation.eulerAngles.y, 0);
        
        // Use Slerp for aggressive stability against pitch/roll
        rb.rotation = Quaternion.Slerp(rb.rotation, targetRotation, Time.fixedDeltaTime * angularStabilizationForce);
        
        // Kill angular velocity from recoil (X/Z axes)
        rb.angularVelocity = new Vector3(rb.angularVelocity.x * (1 - Time.fixedDeltaTime * rotationDamping), 
                                         rb.angularVelocity.y, 
                                         rb.angularVelocity.z * (1 - Time.fixedDeltaTime * rotationDamping));
    }
}