using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class ShipController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 500f;     // Forward/Backward speed
    public float turnSpeed = 200f;     // How fast A/D turns the ship

    [Header("Audio")]
    [Tooltip("Looping clip for ship movement. Leave empty if you don't want engine audio.")]
    public AudioClip engineLoopClip;
    [Range(0f, 1f)]
    public float engineLoopVolume = 0.7f;
    [Tooltip("Smoothing applied when fading engine audio in/out.")]
    public float engineVolumeSmoothing = 5f;
    [Range(0f, 1f)]
    public float engineSpatialBlend = 0f;
    public float engineMinDistance = 3f;
    public float engineMaxDistance = 75f;

    private Rigidbody rb;
    private float moveInput;
    private float turnInput;
    private AudioSource movementAudioSource;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        InitMovementAudio();
    }

    void Update()
    {
        moveInput = Input.GetAxis("Vertical");
        turnInput = Input.GetAxis("Horizontal");
    }

    void FixedUpdate()
    {
        if (rb == null) return;

        rb.AddForce(transform.forward * moveInput * moveSpeed * Time.fixedDeltaTime, ForceMode.Acceleration);
        rb.AddTorque(transform.up * turnInput * turnSpeed * Time.fixedDeltaTime, ForceMode.Acceleration);

        UpdateMovementAudio();
    }

    void InitMovementAudio()
    {
        if (engineLoopClip == null)
        {
            return;
        }

        movementAudioSource = gameObject.AddComponent<AudioSource>();
        movementAudioSource = gameObject.AddComponent<AudioSource>();
        movementAudioSource.loop = true;
        movementAudioSource.clip = engineLoopClip;
        movementAudioSource.volume = 0f;
        movementAudioSource.spatialBlend = Mathf.Clamp01(engineSpatialBlend);
        movementAudioSource.minDistance = engineMinDistance;
        movementAudioSource.maxDistance = Mathf.Max(engineMinDistance + 0.1f, engineMaxDistance);
        movementAudioSource.Play();
    }

    void UpdateMovementAudio()
    {
        if (movementAudioSource == null) return;

        float movementAmount = Mathf.Max(Mathf.Abs(moveInput), Mathf.Abs(turnInput));
        float targetVolume = movementAmount > 0.05f ? engineLoopVolume : 0f;
        movementAudioSource.volume = Mathf.Lerp(movementAudioSource.volume, targetVolume, Time.fixedDeltaTime * engineVolumeSmoothing);
    }
}