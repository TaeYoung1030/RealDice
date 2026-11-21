using TMPro;
using UnityEngine;

public class PromptUI : MonoBehaviour
{
    [SerializeField] private CanvasGroup promptGroup;
    [SerializeField] private TextMeshProUGUI promptText;

    private bool hasPrompt;
    private KeyCode lastKey;
    private string lastActionText;

    private void Awake()
    {
        promptGroup.alpha = 0f;
    }

    public void Show(KeyCode key, string actionText)
    {
        if (!hasPrompt || lastKey != key || lastActionText != actionText)
        {
            promptText.text = $"[{GetKeyName(key)}] {actionText}";
            lastKey = key;
            lastActionText = actionText;
            hasPrompt = true;
        }

        if (promptGroup.alpha != 1f)
            promptGroup.alpha = 1f;
    }

    public void Hide()
    {
        if (promptGroup.alpha != 0f)
            promptGroup.alpha = 0f;
    }

    private static string GetKeyName(KeyCode key)
    {
        if (key == KeyCode.Mouse0)
            return "ÁÂÅ¬¸¯";

        return key.ToString();
    }
}