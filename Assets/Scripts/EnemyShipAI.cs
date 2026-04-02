using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
// [RequireComponent(typeof(ShootCannon))]
public class EnemyShipAI : MonoBehaviour
{
    [Header("References")]
    [Tooltip("The player's ship (Ship_Root)")]
    public Transform target;
    private Rigidbody rb;
    private ShootCannon cannon;
    private EnemyWeaponSystem weaponSystem;
    private Rigidbody targetRigidbody;
    [Tooltip("Name of the player's root object to auto-find if target is not set.")]
    public string playerShipName = "Ship_Root";
    public float targetRefreshInterval = 2f;
    private float nextTargetSearchTime;

    [Header("AI Movement")]
    public float maxSpeed = 10f; // Target speed (m/s)
    public float turnRate = 5f;  // How fast the AI turns
    public float accelerationFactor = 50f;
    public float torqueFactor = 100f;
    public float chaseDistance = 120f; // Start chasing when player is within this range
    [Tooltip("Preferred distance to hold when attacking the player.")]
    public float optimalRange = 60f;
    [Tooltip("How much wiggle room to keep around the optimal range.")]
    public float rangeBuffer = 10f;
    [Tooltip("Additional time to lead targets with rigidbodies.")]
    public float leadPredictionTime = 1.5f;

    [Header("Firing Logic")]
    public float firingRange = 80f; // Max distance to fire cannon
    public float minRange = 20f; // Stop moving closer if within this distance
    [Tooltip("Max angle error (in degrees) to fire. Lower = more accurate.")]
    public float maxTurnAngle = 10f; 
    [Tooltip("Seconds between cannon volleys.")]
    public float fireCooldown = 2.5f;
    [Tooltip("If true, AI can pull the trigger even while turning (debug helper).")]
    public bool allowBlindFire = true;
    private float nextFireTime;

    [Header("Audio")]
    public AudioClip engineLoopClip;
    [Range(0f, 1f)] public float engineLoopVolume = 0.7f;
    public float engineVolumeSmoothing = 5f;
    [Range(0f, 1f)] public float engineSpatialBlend = 0f;
    public float engineMinDistance = 3f;
    public float engineMaxDistance = 75f;
    private AudioSource engineAudioSource;
    
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        cannon = GetComponent<ShootCannon>();
        weaponSystem = GetComponent<EnemyWeaponSystem>();
        if (weaponSystem == null) weaponSystem = GetComponentInChildren<EnemyWeaponSystem>();
        
        if (target != null)
        {
            AssignTarget(target);
        }
        else
        {
            TryAcquireTarget(true);
        }
        optimalRange = Mathf.Clamp(optimalRange, minRange, firingRange);
        
        if (cannon == null)
        {
            Debug.LogError("Enemy AI is missing the ShootCannon script!");
            enabled = false;
        }

        InitEngineAudio();
    }

    void FixedUpdate()
    {
        if (target == null)
        {
            TryAcquireTarget();
            return;
        }

        float distance = Vector3.Distance(transform.position, target.position);

        HandleMovement(distance);
        HandleFiring(distance);
        UpdateEngineAudio();
    }

    void HandleMovement(float distance)
    {
        // 1. Calculate direction and angle to target
        Vector3 directionToTarget = (target.position - transform.position).normalized;
        float angleToTarget = Vector3.SignedAngle(transform.forward, directionToTarget, transform.up);

        // 2. Decide Movement (Chasing/Stopping/Fleeing)
        float desiredForwardSpeed = 0f;
        float desiredTurn = 0f;

        float lowerBound = Mathf.Max(minRange, optimalRange - rangeBuffer);
        float upperBound = Mathf.Min(chaseDistance, optimalRange + rangeBuffer);

        if (distance > upperBound)
        {
            desiredForwardSpeed = maxSpeed;
        }
        else if (distance < lowerBound)
        {
            desiredForwardSpeed = -maxSpeed * 0.5f; // Back away if too close
        }
        else
        {
            desiredForwardSpeed = 0f; // Hold position in the sweet spot
        }

        // 3. Decide Steering (Turning)
        if (Mathf.Abs(angleToTarget) > 2f)
        {
            desiredTurn = Mathf.Clamp(angleToTarget / turnRate, -1f, 1f);
        }

        // 4. Apply Forces using ForceMode.Acceleration (Mass-independent)
        float forwardScale = Mathf.Clamp(desiredForwardSpeed / maxSpeed, -1f, 1f);
        rb.AddForce(transform.forward * forwardScale * accelerationFactor * Time.fixedDeltaTime, ForceMode.Acceleration);
        rb.AddTorque(transform.up * desiredTurn * turnRate * torqueFactor * Time.fixedDeltaTime, ForceMode.Acceleration);
    }
    
    void HandleFiring(float distance)
    {
        if (distance > firingRange) return;

        Vector3 directionToTarget = target != null
            ? (target.position - transform.position).normalized
            : transform.forward;

        float alignmentThreshold = Mathf.Cos(maxTurnAngle * Mathf.Deg2Rad);
        float alignment = Vector3.Dot(transform.forward, directionToTarget);
        bool hasAlignment = alignment >= alignmentThreshold;

        if (!hasAlignment && !allowBlindFire)
        {
            return;
        }

        if (weaponSystem != null && target != null)
        {
            weaponSystem.ManualLaunch(target);
        }

        if (Time.time < nextFireTime) return;

        Vector3 aimPoint;
        if (target != null)
        {
            aimPoint = target.position;
            if (targetRigidbody != null && leadPredictionTime > 0f)
            {
                aimPoint += targetRigidbody.linearVelocity * leadPredictionTime;
            }
        }
        else
        {
            aimPoint = transform.position + transform.forward * optimalRange;
        }

        if (!hasAlignment && allowBlindFire)
        {
            aimPoint = transform.position + transform.forward * Mathf.Max(optimalRange, minRange + 10f);
        }

        cannon.AimAt(aimPoint); 
        cannon.ManualFire();
        nextFireTime = Time.time + fireCooldown;
    }

    void TryAcquireTarget(bool logFailure = false)
    {
        if (Time.time < nextTargetSearchTime && !logFailure) return;

        nextTargetSearchTime = Time.time + targetRefreshInterval;

        if (target != null) return;

        if (!string.IsNullOrEmpty(playerShipName))
        {
            GameObject playerShip = GameObject.Find(playerShipName);
            if (playerShip != null)
            {
                AssignTarget(playerShip.transform);
                return;
            }
        }

        GameObject taggedPlayer = GameObject.FindGameObjectWithTag("Player");
        if (taggedPlayer != null)
        {
            AssignTarget(taggedPlayer.transform);
            return;
        }

        if (logFailure)
        {
            Debug.LogWarning($"EnemyShipAI on {gameObject.name} could not find a player ship named '{playerShipName}'. Assign the target manually or update the name.");
        }
    }

    void AssignTarget(Transform newTarget)
    {
        target = newTarget;
        targetRigidbody = target != null ? target.GetComponent<Rigidbody>() : null;
    }

    void InitEngineAudio()
    {
        if (engineLoopClip == null) return;
        engineAudioSource = gameObject.AddComponent<AudioSource>();
        engineAudioSource.loop = true;
        engineAudioSource.clip = engineLoopClip;
        engineAudioSource.volume = 0f;
        engineAudioSource.spatialBlend = Mathf.Clamp01(engineSpatialBlend);
        engineAudioSource.minDistance = engineMinDistance;
        engineAudioSource.maxDistance = Mathf.Max(engineMinDistance + 0.1f, engineMaxDistance);
        engineAudioSource.Play();
    }

    void UpdateEngineAudio()
    {
        if (engineAudioSource == null || rb == null) return;
        float speed = rb.linearVelocity.magnitude;
        float speedNorm = Mathf.Clamp01(speed / Mathf.Max(0.1f, maxSpeed));
        float targetVolume = speedNorm * engineLoopVolume;
        engineAudioSource.volume = Mathf.Lerp(engineAudioSource.volume, targetVolume, Time.fixedDeltaTime * engineVolumeSmoothing);
    }
}