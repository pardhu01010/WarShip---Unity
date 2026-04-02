using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class ProjectileController : MonoBehaviour
{
    [Header("Visuals")]
    [Tooltip("Drag the parent GameObject containing FireCore and SmokeTrail here.")]
    public GameObject exhaustEffectRoot; 
    
    [Header("Flight Settings")]
    public float spinSpeed = 1000f;

    private Rigidbody rb;
    private ParticleSystem[] allEffects; // To hold all child Particle Systems

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        
        // Shells must use gravity
        rb.useGravity = true; 
        
        // Find and play all effects on creation
        if (exhaustEffectRoot != null)
        {
            allEffects = exhaustEffectRoot.GetComponentsInChildren<ParticleSystem>();
            PlayExhaust();
        }
    }
    
    // Public method to start all particle systems
    public void PlayExhaust()
    {
        if (allEffects != null)
        {
            foreach (ParticleSystem ps in allEffects)
            {
                ps.Play();
            }
        }
    }
    
    // Public method to stop all particle systems
    public void StopExhaust()
    {
        if (allEffects != null)
        {
            foreach (ParticleSystem ps in allEffects)
            {
                // Stop emitting new particles, but allow existing ones to finish
                ps.Stop(true, ParticleSystemStopBehavior.StopEmitting);
            }
        }
    }

    // FixedUpdate is best for Rigidbody physics
    void FixedUpdate()
    {
        // --- Part 1: Following the parabolic path ---
        
        // Ensure the shell is moving before trying to rotate it
        if (rb.linearVelocity != Vector3.zero)
        {
            // The shell MUST always look in the direction of its current velocity.
            Vector3 moveDirection = rb.linearVelocity;

            // Calculate the rotation needed to "look" in that direction
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);

            // Smoothly apply the rotation
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.fixedDeltaTime * 10f);
        }

        // --- Part 2: Adding the spin (for visual effect) ---

        // Spin the shell around its own forward (Z) axis
        transform.Rotate(Vector3.forward * spinSpeed * Time.fixedDeltaTime, Space.Self);
    }
}