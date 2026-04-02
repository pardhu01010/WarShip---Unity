using UnityEngine;

public class ShellImpact : MonoBehaviour
{
    [Header("Impact Settings")]
    public GameObject explosionPrefab;
    public float damage = 50f;
    public float maxLifetime = 10f;

    [Header("Damage Effects")] 
    [Tooltip("The persistent fire effect prefab to spawn on the target ship.")]
    public GameObject shipFirePrefab; 

    [Header("Audio")]
    [Tooltip("Explosion sound to play at the point of impact.")]
    public AudioClip explosionSfx;
    [Range(0f, 1f)]
    public float explosionSfxVolume = 1f;
    [Range(0f, 1f)]
    public float explosionSfxSpatialBlend = 0f;

    private Transform owner;
    private Collider shellCollider;

    void Awake()
    {
        shellCollider = GetComponent<Collider>();
    }

    void OnEnable()
    {
        // FIX for: Assets\Scripts\ShellImpact.cs(26,27): error CS0103
        if (maxLifetime > 0f)
        {
            // Ensures the shell destroys itself after maxLifetime
            Invoke(nameof(DestroySelf), maxLifetime); 
        }
    }

    public void SetOwner(Transform ownerTransform)
    {
        owner = ownerTransform != null ? ownerTransform.root : null;

        if (owner == null || shellCollider == null) return;

        Collider[] ownerColliders = owner.GetComponentsInChildren<Collider>();
        foreach (Collider ownerCollider in ownerColliders)
        {
            if (ownerCollider != null)
            {
                Physics.IgnoreCollision(shellCollider, ownerCollider);
            }
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (owner != null && collision.transform.root == owner)
        {
            return;
        }

        // Get the World Position of the impact immediately
        Vector3 impactPoint = collision.contacts[0].point;

        // 2. DAMAGE CHECK: Check for the Health script on the hit object's root
        Health health = collision.transform.root.GetComponent<Health>();
        
        // 1. IMPACT EFFECT: Play the explosion effect
        if (explosionPrefab != null)
        {
            GameObject explosionInstance = Instantiate(explosionPrefab, impactPoint, Quaternion.identity);
            PlayExplosionSfx(impactPoint);
            
            // If hitting a ship, parent the explosion to the ship so it moves with it and gets destroyed with it
            if (health != null)
            {
                Transform shipRoot = collision.transform.root;
                explosionInstance.transform.SetParent(shipRoot);
                
                // Convert the position to local space to anchor it correctly on the ship
                explosionInstance.transform.localPosition = shipRoot.InverseTransformPoint(impactPoint);
                explosionInstance.transform.localRotation = Quaternion.identity;
            }
            // For terrain/rocks, explosion stays at impact point (no parent) - already set above
        }
        
        if (health != null)
        {
            // 3. Deal damage (pass hit point for damage number positioning)
            health.TakeDamage(damage, impactPoint);
            
            // 4. Spawn the persistent fire effect
            if (shipFirePrefab != null)
            {
                Vector3 impactPointWithOffset = impactPoint + Vector3.up * 0.5f;
                GameObject fireInstance = Instantiate(shipFirePrefab, impactPointWithOffset, Quaternion.identity);
                
                Transform shipRoot = collision.transform.root;
                fireInstance.transform.SetParent(shipRoot);
                
                // Convert the position to local space to anchor it correctly on the ship deck
                fireInstance.transform.localPosition = shipRoot.InverseTransformPoint(impactPointWithOffset);
                fireInstance.transform.localRotation = Quaternion.identity;
            }
        }

        // FIX for: Assets\Scripts\ShellImpact.cs(92,9): error CS0103
        DestroySelf();
    }

    /// <summary>
    /// Executes the destruction logic for the shell and its effects.
    /// </summary>
    private void DestroySelf() 
    {
        // Stop the shell's exhaust trail cleanly
        ProjectileController pc = GetComponent<ProjectileController>();
        
        if (pc != null)
        {
            pc.StopExhaust();
            
            if (pc.exhaustEffectRoot != null)
            {
                pc.exhaustEffectRoot.transform.parent = null; 
                Destroy(pc.exhaustEffectRoot, 5f); // Destroy fire/smoke effect after delay
            }
        }
        
        // Destroy the missile projectile itself
        Destroy(gameObject);
    }

    void PlayExplosionSfx(Vector3 position)
    {
        if (explosionSfx == null) return;
        AudioHelper.PlayClipAtPoint(explosionSfx, position, explosionSfxVolume, explosionSfxSpatialBlend);
    }
}