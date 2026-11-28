
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PageNavigation : MonoBehaviour
{
    [Header("Panel")]
    public GameObject panelPanduan;
    public GameObject mainMenuPanel;

    [Header("Main Menu Control")]
    public CanvasGroup mainMenuCanvasGroup;

    [Header("Pages")]
    public GameObject[] pages;

    [Header("Navigation")]
    public Button buttonPrevious;
    public Button buttonNext;
    public TMP_Text pageIndicator;

    private int currentPage = 0;

    void Start()
    {
        panelPanduan.SetActive(false);
    }

    public void OpenGuide()
    {
        currentPage = 0;

        if (mainMenuCanvasGroup != null)
        {
            mainMenuCanvasGroup.interactable = false;
            mainMenuCanvasGroup.blocksRaycasts = false;
        }

        panelPanduan.SetActive(true);
        TampilkanHalaman();
    }

    public void CloseGuide()
    {
        panelPanduan.SetActive(false);

        if (mainMenuCanvasGroup != null)
        {
            mainMenuCanvasGroup.interactable = true;
            mainMenuCanvasGroup.blocksRaycasts = true;
        }
    }

    public void NextPage()
    {
        if (currentPage < pages.Length - 1)
        {
            currentPage++;
            TampilkanHalaman();
        }
    }

    public void PreviousPage()
    {
        if (currentPage > 0)
        {
            currentPage--;
            TampilkanHalaman();
        }
    }

    void TampilkanHalaman()
    {
        for (int i = 0; i < pages.Length; i++)
        {
            pages[i].SetActive(i == currentPage);
        }

        buttonPrevious.interactable = currentPage > 0;
        buttonNext.interactable = currentPage < pages.Length - 1;

        pageIndicator.text = (currentPage + 1) + " / " + pages.Length;
    }
}
