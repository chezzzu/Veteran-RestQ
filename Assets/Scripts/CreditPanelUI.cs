using UnityEngine;

public class CreditPanelUI : MonoBehaviour
{
    [Header("Panel")]
    public GameObject panelKredit;
    public GameObject mainMenuPanel;

    [Header("Main Menu Control")]
    public CanvasGroup mainMenuCanvasGroup;

    public void OpenCredits()
    {
        if (mainMenuCanvasGroup != null)
        {
            mainMenuCanvasGroup.interactable = false;
            mainMenuCanvasGroup.blocksRaycasts = false;
        }

        panelKredit.SetActive(true);
    }

    public void CloseCredits()
    {
        panelKredit.SetActive(false);

        if (mainMenuCanvasGroup != null)
        {
            mainMenuCanvasGroup.interactable = true;
            mainMenuCanvasGroup.blocksRaycasts = true;
        }
    }
}
