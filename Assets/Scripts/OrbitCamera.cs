using UnityEngine;

public class OrbitCamera : MonoBehaviour
{
    [Header("Follow Target")]
    public Transform orbitTarget;

    [Header("Offsets")]
    public Vector3 pivotOffset = new Vector3(0f, 12f, 0f);
    public float startingDistance = 55f;
    public float minZoomDistance = 25f;
    public float maxZoomDistance = 90f;

    [Header("Look Angles")]
    public float startingPitch = 8f;
    public float minPitch = -5f;
    public float maxPitch = 25f;
    public float yawSensitivity = 90f;
    public float pitchSensitivity = 60f;
    public bool invertYAxis = false;

    [Header("Smoothing")]
    public float positionSmoothTime = 0.1f;
    public float rotationSmoothTime = 0.08f;
    public float targetFollowSmoothTime = 0.05f;
    public float zoomSpeed = 15f;

    [Header("FOV Kick")]
    public float baseFOV = 60f;
    public float accelerationFOVKick = 10f;
    public float fovChangeSpeed = 4f;

    private Camera cam;
    private float targetYaw;
    private float targetPitch;
    private float currentYaw;
    private float currentPitch;
    private float yawVelocity;
    private float pitchVelocity;
    private Vector3 positionVelocity;
    private Vector3 targetPositionVelocity;
    private Vector3 smoothedTargetPosition;
    private float targetDistance;
    private float currentDistance;
    private float targetFOV;

    void Start()
    {
        cam = GetComponent<Camera>();
        if (cam == null)
        {
            Debug.LogError("OrbitCamera needs to be on a Camera object.");
            enabled = false;
            return;
        }

        if (orbitTarget == null)
        {
            Debug.LogError("OrbitCamera: orbitTarget not set.");
            enabled = false;
            return;
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        targetYaw = orbitTarget.eulerAngles.y;
        targetPitch = Mathf.Clamp(startingPitch, minPitch, maxPitch);
        currentYaw = targetYaw;
        currentPitch = targetPitch;
        targetDistance = currentDistance = Mathf.Clamp(startingDistance, minZoomDistance, maxZoomDistance);
        smoothedTargetPosition = orbitTarget.position;
        cam.fieldOfView = targetFOV = baseFOV;
    }

    void LateUpdate()
    {
        if (orbitTarget == null) return;

        HandleInput();
        UpdateDistance();
        UpdateRotation();
        UpdatePosition();
        UpdateFOVKick();
    }

    void HandleInput()
    {
        float mouseX = Input.GetAxis("Mouse X");
        float mouseY = Input.GetAxis("Mouse Y");

        targetYaw += mouseX * yawSensitivity * Time.deltaTime;
        float pitchDelta = (invertYAxis ? mouseY : -mouseY) * pitchSensitivity * Time.deltaTime;
        targetPitch = Mathf.Clamp(targetPitch + pitchDelta, minPitch, maxPitch);

        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (Mathf.Abs(scroll) > 0.0001f)
        {
            targetDistance = Mathf.Clamp(targetDistance - scroll * zoomSpeed, minZoomDistance, maxZoomDistance);
        }
    }

    void UpdateDistance()
    {
        currentDistance = Mathf.Lerp(currentDistance, targetDistance, Time.deltaTime * 8f);
    }

    void UpdateRotation()
    {
        currentYaw = Mathf.SmoothDampAngle(currentYaw, targetYaw, ref yawVelocity, rotationSmoothTime);
        currentPitch = Mathf.SmoothDamp(currentPitch, targetPitch, ref pitchVelocity, rotationSmoothTime);
    }

    void UpdatePosition()
    {
        smoothedTargetPosition = Vector3.SmoothDamp(smoothedTargetPosition, orbitTarget.position, ref targetPositionVelocity, targetFollowSmoothTime);

        Quaternion rotation = Quaternion.Euler(currentPitch, currentYaw, 0f);
        Vector3 desiredPosition = smoothedTargetPosition + pivotOffset - rotation * Vector3.forward * currentDistance;
        transform.position = Vector3.SmoothDamp(transform.position, desiredPosition, ref positionVelocity, positionSmoothTime);
        transform.rotation = rotation;
    }

    void UpdateFOVKick()
    {
        float accel = Mathf.Clamp01(Input.GetAxis("Vertical"));
        targetFOV = Mathf.Lerp(baseFOV, baseFOV + accelerationFOVKick, accel);
        cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, targetFOV, Time.deltaTime * fovChangeSpeed);
    }
}