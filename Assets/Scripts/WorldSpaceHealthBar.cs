using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Displays a health bar above a ship in world space that follows the ship and faces the camera.
/// </summary>
public class WorldSpaceHealthBar : MonoBehaviour
{
    [Header("References")]
    public Canvas healthBarCanvas;
    public Slider healthSlider;
    public UnityEngine.UI.Text healthText; // Optional: Shows "HP: current/max"
    private Outline healthTextOutline;
    
    [Header("Positioning")]
    public Vector3 offset = new Vector3(0, 20f, 0); // Height above ship
    public bool faceCamera = true;

    [Header("Visual Scale")]
    [Tooltip("Overall scale of the health bar UI in world space.")]
    public float barScale = 6f;

    [Header("Rendering")]
    [Tooltip("Sorting order so the bar renders on top of ship meshes.")]
    public int sortingOrder = 500;
    
    private Health healthComponent;
    private Camera mainCamera;
    private Transform targetTransform; // The ship transform to follow
    
    void Start()
    {
        // Find the Health component on this object or parent
        healthComponent = GetComponentInParent<Health>();
        if (healthComponent == null)
        {
            healthComponent = GetComponent<Health>();
        }
        
        // Get the main camera
        mainCamera = Camera.main;
        if (mainCamera == null)
        {
            mainCamera = FindFirstObjectByType<Camera>();
        }
        
        // Get the target transform (the ship root)
        targetTransform = transform.root;
        
        // Create canvas if not assigned
        if (healthBarCanvas == null)
        {
            CreateHealthBarCanvas();
        }

        // Ensure scale is applied even if canvas is assigned from the scene
        if (healthBarCanvas != null)
        {
            healthBarCanvas.transform.localScale = Vector3.one * barScale;
            healthBarCanvas.overrideSorting = true;
            healthBarCanvas.sortingOrder = sortingOrder;
        }

        ConfigureHealthTextAppearance();
        
        // Initialize health bar
        if (healthComponent != null && healthSlider != null)
        {
            UpdateHealthBar();
        }
    }
    
    void CreateHealthBarCanvas()
    {
        // Create Canvas
        GameObject canvasObj = new GameObject("HealthBarCanvas");
        canvasObj.transform.SetParent(transform);
        canvasObj.transform.localPosition = offset;
        canvasObj.transform.localRotation = Quaternion.identity;
        
        healthBarCanvas = canvasObj.AddComponent<Canvas>();
        healthBarCanvas.renderMode = RenderMode.WorldSpace;
        healthBarCanvas.worldCamera = mainCamera;
        healthBarCanvas.overrideSorting = true;
        healthBarCanvas.sortingOrder = sortingOrder;

        // Apply overall scale
        canvasObj.transform.localScale = Vector3.one * barScale;
        
        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.dynamicPixelsPerUnit = 10;
        
        // Set canvas size for world space (wider & taller)
        RectTransform canvasRect = canvasObj.GetComponent<RectTransform>();
        canvasRect.sizeDelta = new Vector2(4f, 0.4f); // 4 units wide, 0.4 units tall in world space
        
        // Create background (Image automatically adds RectTransform)
        GameObject bgObj = new GameObject("Background");
        bgObj.transform.SetParent(canvasObj.transform, false);
        Image bgImage = bgObj.AddComponent<Image>();
        bgImage.color = new Color(0, 0, 0, 0.5f);
        RectTransform bgRect = bgObj.GetComponent<RectTransform>();
        bgRect.sizeDelta = new Vector2(4f, 0.4f);
        bgRect.anchoredPosition = Vector2.zero;
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        
        // Create fill area (Image automatically adds RectTransform)
        GameObject fillAreaObj = new GameObject("Fill Area");
        fillAreaObj.transform.SetParent(canvasObj.transform, false);
        Image fillAreaImage = fillAreaObj.AddComponent<Image>(); // Add Image to get RectTransform
        fillAreaImage.color = new Color(0, 0, 0, 0); // Make it transparent
        RectTransform fillAreaRect = fillAreaObj.GetComponent<RectTransform>();
        fillAreaRect.sizeDelta = new Vector2(3.6f, 0.3f);
        fillAreaRect.anchoredPosition = Vector2.zero;
        fillAreaRect.anchorMin = new Vector2(0.05f, 0.25f);
        fillAreaRect.anchorMax = new Vector2(0.95f, 0.75f);
        
        // Create fill (Image automatically adds RectTransform)
        GameObject fillObj = new GameObject("Fill");
        fillObj.transform.SetParent(fillAreaObj.transform, false);
        Image fillImage = fillObj.AddComponent<Image>();
        fillImage.color = Color.red;
        RectTransform fillRect = fillObj.GetComponent<RectTransform>();
        fillRect.sizeDelta = Vector2.zero;
        fillRect.anchorMin = Vector2.zero;
        fillRect.anchorMax = new Vector2(0, 1);
        fillRect.anchoredPosition = Vector2.zero;
        
        // Create slider
        GameObject sliderObj = new GameObject("HealthSlider");
        sliderObj.transform.SetParent(canvasObj.transform, false);
        healthSlider = sliderObj.AddComponent<Slider>();
        healthSlider.fillRect = fillRect;
        healthSlider.targetGraphic = fillImage;
        healthSlider.direction = Slider.Direction.LeftToRight;
        healthSlider.minValue = 0;
        healthSlider.maxValue = 1;
        
        RectTransform sliderRect = sliderObj.GetComponent<RectTransform>();
        sliderRect.sizeDelta = new Vector2(4f, 0.4f);
        sliderRect.anchoredPosition = Vector2.zero;
        sliderRect.anchorMin = Vector2.zero;
        sliderRect.anchorMax = Vector2.one;
        
        // Create health text (Text automatically adds RectTransform)
        GameObject textObj = new GameObject("HealthText");
        textObj.transform.SetParent(canvasObj.transform, false);
        healthText = textObj.AddComponent<UnityEngine.UI.Text>();
        ConfigureHealthTextAppearance();
        
        RectTransform textRect = textObj.GetComponent<RectTransform>();
        textRect.sizeDelta = new Vector2(4f, 0.4f);
        textRect.anchoredPosition = Vector2.zero;
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
    }
    
    void LateUpdate()
    {
        if (targetTransform == null || healthBarCanvas == null)
        {
            return;
        }
        
        // Update position to follow the ship
        Vector3 worldPos = targetTransform.position + offset;

        // Nudge the bar slightly toward the camera so it doesn't clip into the ship
        if (mainCamera != null)
        {
            worldPos += mainCamera.transform.rotation * Vector3.forward * -2f;
        }

        healthBarCanvas.transform.position = worldPos;
        
        // Face the camera
        if (faceCamera && mainCamera != null)
        {
            healthBarCanvas.transform.LookAt(healthBarCanvas.transform.position + mainCamera.transform.rotation * Vector3.forward,
                mainCamera.transform.rotation * Vector3.up);
        }
        
        // Update health bar value
        if (healthComponent != null)
        {
            UpdateHealthBar();
        }
    }
    
    void UpdateHealthBar()
    {
        if (healthComponent == null || healthSlider == null)
        {
            return;
        }
        
        float healthPercent = healthComponent.currentHealth / healthComponent.maxHealth;
        healthSlider.value = healthPercent;
        
        // Update text if available
        if (healthText != null)
        {
            healthText.text = $"HP: {Mathf.CeilToInt(healthComponent.currentHealth)} / {Mathf.CeilToInt(healthComponent.maxHealth)}";
        }
    }
    
    void ConfigureHealthTextAppearance()
    {
        if (healthText == null)
        {
            return;
        }

        if (string.IsNullOrEmpty(healthText.text))
        {
            healthText.text = "HP: 0 / 0";
        }

        healthText.fontSize = 32;
        healthText.alignment = TextAnchor.MiddleCenter;
        healthText.color = Color.white;

        if (healthText.font == null)
        {
            healthText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        }

        if (healthTextOutline == null)
        {
            healthTextOutline = healthText.GetComponent<Outline>();
            if (healthTextOutline == null)
            {
                healthTextOutline = healthText.gameObject.AddComponent<Outline>();
            }
        }

        healthTextOutline.effectColor = new Color(0f, 0f, 0f, 0.85f);
        healthTextOutline.effectDistance = new Vector2(0.12f, -0.12f);
    }
    
    void OnDestroy()
    {
        // Clean up canvas when ship is destroyed
        if (healthBarCanvas != null)
        {
            Destroy(healthBarCanvas.gameObject);
        }
    }
}

