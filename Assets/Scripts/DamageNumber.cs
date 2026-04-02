using UnityEngine;
using TMPro;
using UnityEngine.Rendering;

/// <summary>
/// Displays a floating damage number that animates upward and fades out.
/// Uses TextMeshPro (3D) for crisp, high-contrast rendering.
/// </summary>
public class DamageNumber : MonoBehaviour
{
    [Header("Animation Settings")]
    public float floatSpeed = 0.6f; // How fast it moves up
    public float lifetime = 3.5f; // How long it stays visible
    public float fadeStartTime = 2f; // When to start fading
    
    [Header("Visual Settings")]
    public float baseFontSize = 50f;
    public Color textColor = Color.white;
    public Color outlineColor = new Color(0f, 0f, 0f, 0.85f);
    [Range(0f, 1f)] public float outlineWidth = 0.25f;
    public int sortingOrder = 600;
    
    private TextMeshPro textMesh;
    private MeshRenderer meshRenderer;
    private float timer = 0f;
    private Vector3 startPosition;
    private Color startColor;
    
    void Awake()
    {
        EnsureTextMesh();
        if (string.IsNullOrEmpty(textMesh.text))
        {
            textMesh.text = "-50"; // default debug text so the prefab isn't blank
        }
        
        startPosition = transform.position;
        startColor = textMesh.color;
    }

    void EnsureTextMesh()
    {
        textMesh = GetComponent<TextMeshPro>();
        if (textMesh == null)
        {
            textMesh = gameObject.AddComponent<TextMeshPro>();
        }

        textMesh.enableWordWrapping = false;
        textMesh.alignment = TextAlignmentOptions.Center;
        textMesh.fontSize = baseFontSize;
        textMesh.color = Color.white;
        textColor = Color.white;
        textMesh.outlineColor = outlineColor;
        textMesh.outlineWidth = outlineWidth;
        textMesh.fontStyle = FontStyles.Bold;

        meshRenderer = textMesh.GetComponent<MeshRenderer>();
        if (meshRenderer != null)
        {
            meshRenderer.sortingOrder = sortingOrder;
            meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
            meshRenderer.receiveShadows = false;
            meshRenderer.motionVectorGenerationMode = MotionVectorGenerationMode.ForceNoMotion;
        }

        transform.localScale = Vector3.one;
    }
    
    public void SetDamage(float damage, Color? color = null)
    {
        if (textMesh == null)
        {
            EnsureTextMesh();
        }
        
        textMesh.text = $"-{Mathf.CeilToInt(damage)}";
        
        if (color.HasValue)
        {
            Color c = color.Value;
            c.a = 1f;
            textMesh.color = c;
            startColor = c;
        }
        else
        {
            textMesh.color = Color.white;
            startColor = Color.white;
        }
    }
    
    void Update()
    {
        timer += Time.deltaTime;
        
        // Move upward
        transform.position = startPosition + Vector3.up * (floatSpeed * timer);
        
        // Fade out
        if (timer >= fadeStartTime)
        {
            float fadeProgress = (timer - fadeStartTime) / Mathf.Max(0.01f, lifetime - fadeStartTime);
            Color currentColor = startColor;
            currentColor.a = Mathf.Lerp(1f, 0f, fadeProgress);
            
            textMesh.color = currentColor;
        }
        
        // Face camera
        if (Camera.main != null)
        {
            transform.LookAt(transform.position + Camera.main.transform.rotation * Vector3.forward,
                Camera.main.transform.rotation * Vector3.up);
        }
        
        // Destroy after lifetime
        if (timer >= lifetime)
        {
            Destroy(gameObject);
        }
    }
}

