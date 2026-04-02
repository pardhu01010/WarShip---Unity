using UnityEngine;

/// <summary>
/// Handles Aiming, Ballistic Velocity Calculation, and Firing.
/// This script handles the cannon for both the Player (via mouse click) and the AI (via ManualFire API).
/// </summary>
public class ShootCannon : MonoBehaviour
{
    [Header("Aiming & Visuals")]
    public Camera mainCamera; // Used for player aiming only
    public Transform reticle3D;
    public LayerMask targetLayerMask;

    [Header("Firing Properties")]
    public GameObject shellPrefab; 
    public Transform firePoint;      
    [Tooltip("The max speed the shell can reach (BOOSTED for speed).")]
    public float maxShellSpeed = 400f; 
    [Tooltip("The initial angle (in radians) to lob the shell.")]
    public float lobAngleRadians = 0.35f; // Approx 20 degrees

    [Header("Ballistics")]
    public float gravity = 9.81f; 

    [Header("Audio")]
    [Tooltip("Cannon/missile launch SFX")]
    public AudioClip fireSfx;
    [Range(0f, 1f)]
    public float fireSfxVolume = 1f;
    [Range(0f, 1f)]
    public float fireSfxSpatialBlend = 0f;

    // Internal state
    private Vector3 aimPoint = Vector3.zero;
    [Tooltip("Used when no target point is provided (free-fire).")]
    public float defaultAimDistance = 250f;

    void Start()
    {
        // ... (Initialization logic is fine)
        int playerLayer = LayerMask.NameToLayer("Player");
        targetLayerMask = ~ (1 << playerLayer);

        if (reticle3D != null) {
            reticle3D.gameObject.SetActive(false);
        }
    }

    void Update()
    {
        // Player Input/Aiming only runs if the main camera is assigned
        if (mainCamera != null) 
        {
            HandlePlayerAiming();
            // Player uses the mouse button to fire
            if (Input.GetButtonDown("Jump")) 
            {
                ManualFire(); // Player fires using the public method
            }
        }
    }
    
    // Original HandleAiming, renamed for clarity
    void HandlePlayerAiming()
    {
        Ray ray = mainCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, 5000f, targetLayerMask))
        {
            aimPoint = hit.point;
            
            if (reticle3D != null)
            {
                reticle3D.position = aimPoint + Vector3.up * 0.1f;
                reticle3D.gameObject.SetActive(true);
            }
        }
        else
        {
            aimPoint = Vector3.zero; 
            if (reticle3D != null)
            {
                reticle3D.gameObject.SetActive(false);
            }
        }
    }

    // --- PUBLIC API FOR AI ---

    // 1. AI uses this to set the target position
    public void AimAt(Vector3 targetPosition)
    {
        aimPoint = targetPosition;
    }

    // 2. Both Player and AI use this to fire
    public void ManualFire()
    {
        Vector3 finalAimPoint = aimPoint;
        if (finalAimPoint == Vector3.zero)
        {
            if (mainCamera != null)
            {
                Ray cameraRay = mainCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
                finalAimPoint = cameraRay.origin + cameraRay.direction * defaultAimDistance;
            }
            else
            {
                finalAimPoint = firePoint.position + firePoint.forward * defaultAimDistance;
            }
        }
        
        Vector3 launchVelocity;
        
        if (CalculateLaunchVelocity(finalAimPoint, firePoint.position, maxShellSpeed, gravity, out launchVelocity))
        {
            // FIX: Calculate the initial rotation based on the launch direction
            Quaternion launchRotation = Quaternion.LookRotation(launchVelocity.normalized);
            
            // Instantiate the shell with the correct starting rotation
            GameObject shell = Instantiate(shellPrefab, firePoint.position, launchRotation); 
            
            // --- NEW: disable any LineRenderer / TrailRenderer used for debug/trajectory visuals ---
            {
                var lineRenderers = shell.GetComponentsInChildren<LineRenderer>(true);
                foreach (var lr in lineRenderers) lr.enabled = false;

                var trailRenderers = shell.GetComponentsInChildren<TrailRenderer>(true);
                foreach (var tr in trailRenderers) tr.enabled = false;
            }
            
            Rigidbody shellRb = shell.GetComponent<Rigidbody>();
            ShellImpact impact = shell.GetComponent<ShellImpact>();

            if (shellRb != null)
            {
                // Fire the shell using the calculated velocity
                shellRb.linearVelocity = launchVelocity;
            }

            if (impact != null)
            {
                impact.SetOwner(transform);
            }

            PlayFireSfx();
            
            // REMOVED: The call to DrawDebugTrajectory is now gone.
        }
    }

    // --- BALLISTICS CALCULATION ---

    private bool CalculateLaunchVelocity(Vector3 target, Vector3 origin, float speedLimit, float g, out Vector3 launchVelocity)
    {
        // Direction and distance calculation (Arcade Speed Fixed version)
        Vector3 displacementXZ = new Vector3(target.x - origin.x, 0, target.z - origin.z);
        float distXZ = displacementXZ.magnitude;
        float heightY = target.y - origin.y;

        // Use the max speed's horizontal component to determine travel time.
        float maxVxZ = speedLimit * Mathf.Cos(lobAngleRadians); 

        if (maxVxZ <= 0 || distXZ <= 0.001f) {
            launchVelocity = Vector3.zero;
            return false;
        }

        // Time = Distance / Speed
        float timeToTarget = distXZ / maxVxZ;

        // Calculate Vertical Velocity (Vy) needed to hit the heightY target
        // Vy = (deltaY + 0.5 * g * t^2) / t
        float Vy = (heightY + 0.5f * g * timeToTarget * timeToTarget) / timeToTarget;
        
        // Assemble the final launch velocity vector
        Vector3 direction = displacementXZ.normalized;
        launchVelocity = direction * maxVxZ + Vector3.up * Vy;
        return true;
    }

    void PlayFireSfx()
    {
        if (fireSfx == null) return;

        Vector3 position = firePoint != null ? firePoint.position : transform.position;
        AudioHelper.PlayClipAtPoint(fireSfx, position, fireSfxVolume, fireSfxSpatialBlend);
    }

    // DELETED: The DrawDebugTrajectory function is now entirely removed from the file.
}