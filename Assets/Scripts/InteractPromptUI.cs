using UnityEngine;
using TMPro;

public class InteractPromptUI : MonoBehaviour
{
    public GameObject promptPanel;
    public TMP_Text promptText;
    public TMP_Text keyText;

    private Object currentOwner;
    private int currentPriority = -1;

    void Start()
    {
        HidePrompt();
    }

    public void ShowPrompt(Object owner, string message, string key = "E", int priority = 0)
    {
        if (owner == null || promptPanel == null || promptText == null)
            return;

        if (currentOwner != null && currentOwner != owner && priority < currentPriority)
            return;

        currentOwner = owner;
        currentPriority = priority;
        promptText.text = message;

        if (keyText != null)
            keyText.text = key;

        promptPanel.SetActive(true);
    }

    public void HidePrompt(Object owner)
    {
        if (currentOwner != owner)
            return;

        HidePrompt();
    }

    public void HidePrompt()
    {
        currentOwner = null;
        currentPriority = -1;

        if (promptPanel != null)
            promptPanel.SetActive(false);
    }
}
