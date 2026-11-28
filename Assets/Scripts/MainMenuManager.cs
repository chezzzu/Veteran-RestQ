using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class MainMenuManager : MonoBehaviour
{
    public GameObject mainMenuPanel;
    public GameObject stageSelectionPanel;
    public Button stage2Button;
    public Button stage3Button;
    public TMP_Text stage2StatusText;
    public TMP_Text stage3StatusText;

    void Start()
    {
        Time.timeScale = 1f;

        if (mainMenuPanel != null)
            mainMenuPanel.SetActive(true);

        if (stageSelectionPanel != null)
            stageSelectionPanel.SetActive(false);
    }

    public void OpenStageSelection()
    {
        mainMenuPanel.SetActive(false);
        stageSelectionPanel.SetActive(true);

        UpdateStageButtons();
    }

    public void BackToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    public void BackFromStageSelection()
    {
        stageSelectionPanel.SetActive(false);
        mainMenuPanel.SetActive(true);
    }

    public void PlayGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Stage1");
    }

    public void PlayStage2()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Stage2");
    }

    public void PlayStage3()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Stage3");
    }


    public void QuitGame()
    {
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }


        void UpdateStageButtons()
    {
        int unlockedStage = StageProgress.UnlockedStage;

        stage2Button.interactable = unlockedStage >= 2;
        stage3Button.interactable = unlockedStage >= 3;

        stage2StatusText.text = unlockedStage >= 2 ? "● TERBUKA" : "● TERKUNCI";
        stage3StatusText.text = unlockedStage >= 3 ? "● TERBUKA" : "● TERKUNCI";

        stage2StatusText.color = unlockedStage >= 2
            ? new Color32(217, 180, 91, 255)
            : new Color32(167, 169, 173, 255);

        stage3StatusText.color = unlockedStage >= 3
            ? new Color32(217, 180, 91, 255)
            : new Color32(167, 169, 173, 255);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F10))
        {
            StageProgress.ResetProgress();
            UpdateStageButtons();
        }

        if (Input.GetKeyDown(KeyCode.F11))
        {
            StageProgress.UnlockAllStages();
            UpdateStageButtons();
        }
    }
}