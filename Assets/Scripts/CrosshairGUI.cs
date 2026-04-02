using UnityEngine;

public class CrosshairGUI : MonoBehaviour
{
    [Header("Crosshair Settings")]
    public float crosshairSize = 20f;
    public Color crosshairColor = Color.white;

    private GUIStyle crosshairStyle;

    void Start()
    {
        // Create a new GUIStyle to control the text appearance
        crosshairStyle = new GUIStyle();
        crosshairStyle.fontSize = (int)crosshairSize;
        crosshairStyle.normal.textColor = crosshairColor;
        crosshairStyle.alignment = TextAnchor.MiddleCenter; // This centers the text
    }

    // OnGUI is a special function for drawing classic UI elements
    void OnGUI()
    {
        // Get the center of the screen
        float xMin = (Screen.width / 2f) - (crosshairSize / 2f);
        float yMin = (Screen.height / 2f) - (crosshairSize / 2f);

        // Draw a simple "+" as the crosshair
        // We use GUI.Label, which is a simple text element
        GUI.Label(new Rect(xMin, yMin, crosshairSize, crosshairSize), "+", crosshairStyle);
    }
}
