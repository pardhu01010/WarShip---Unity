using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Tooltip("How many seconds to wait after death before restarting the scene.")]
    public float respawnDelay = 3f;

    // This function will be triggered when the player's Health drops to 0
    public void OnPlayerDeath()
    {
        StartCoroutine(RespawnRoutine());
    }

    IEnumerator RespawnRoutine()
    {
        // Wait for a few seconds so the player can see the explosion
        yield return new WaitForSeconds(respawnDelay);

        // Reload the current scene to respawn the player entirely
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
