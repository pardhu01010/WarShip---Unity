using UnityEngine;

public class ShellLifetime : MonoBehaviour
{
    // How long the shell will exist for
    public float lifetime = 5f;

    void Start()
    {
        // Tell Unity to destroy this shell after 'lifetime' seconds
        Destroy(gameObject, lifetime);
    }
}