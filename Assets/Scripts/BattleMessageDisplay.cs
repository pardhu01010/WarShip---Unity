using System.Collections;
using TMPro;
using UnityEngine;

/// <summary>
/// Simple singleton-style HUD message display. Attach to a persistent UI GameObject and
/// assign a TextMeshProUGUI element to show short status messages.
/// </summary>
public class BattleMessageDisplay : MonoBehaviour
{
    public static BattleMessageDisplay Instance { get; private set; }

    [Header("References")]
    public TextMeshProUGUI messageText;

    [Header("Display Settings")]
    public float visibleDuration = 3f;
    public AnimationCurve fadeCurve = AnimationCurve.EaseInOut(0f, 1f, 1f, 0f);

    Coroutine showRoutine;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        HideImmediate();
    }

    void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    public void ShowMessage(string message)
    {
        if (messageText == null)
        {
            return;
        }

        if (showRoutine != null)
        {
            StopCoroutine(showRoutine);
        }

        showRoutine = StartCoroutine(ShowRoutine(message));
    }

    IEnumerator ShowRoutine(string message)
    {
        messageText.text = message;
        float timer = 0f;

        while (timer < visibleDuration)
        {
            timer += Time.deltaTime;
            float t = Mathf.Clamp01(timer / visibleDuration);
            SetTextAlpha(fadeCurve.Evaluate(t));
            yield return null;
        }

        HideImmediate();
    }

    public void HideImmediate()
    {
        if (messageText == null) return;
        SetTextAlpha(0f);
    }

    void SetTextAlpha(float alpha)
    {
        Color c = messageText.color;
        c.a = alpha;
        messageText.color = c;
    }
}

