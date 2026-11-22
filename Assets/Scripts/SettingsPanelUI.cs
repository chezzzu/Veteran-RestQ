
using UnityEngine;
using UnityEngine.UI;

public class SettingsPanelUI : MonoBehaviour
{
    public Slider masterSlider;
    public Slider bgmSlider;
    public Slider sfxSlider;

    public GameObject mainMenuPanel;
    public GameObject pausePanel;
    public GameObject previousPanel;

    public CanvasGroup previousCanvasGroup;
    public bool hidePreviousPanel = false;

    private void OnEnable()
    {
        if (AudioManager.Instance == null) return;

        masterSlider.SetValueWithoutNotify(AudioManager.Instance.masterVolume);
        bgmSlider.SetValueWithoutNotify(AudioManager.Instance.bgmVolume);
        sfxSlider.SetValueWithoutNotify(AudioManager.Instance.sfxVolume);
    }

    public void OpenSettingsFromMainMenu()
    {
        previousPanel = mainMenuPanel;
        hidePreviousPanel = false;

        if (previousPanel != null)
        {
            previousCanvasGroup = previousPanel.GetComponent<CanvasGroup>();

            if (previousCanvasGroup != null)
            {
                previousCanvasGroup.interactable = false;
                previousCanvasGroup.blocksRaycasts = false;
            }
        }

        gameObject.SetActive(true);
    }

    public void OpenSettingsFromPause()
    {
        previousPanel = pausePanel;
        hidePreviousPanel = true;

        if (previousPanel != null)
            previousPanel.SetActive(false);

        gameObject.SetActive(true);
    }

    public void CloseSettings()
    {
        gameObject.SetActive(false);

        if (hidePreviousPanel && previousPanel != null)
        {
            previousPanel.SetActive(true);
        }
        else if (previousCanvasGroup != null)
        {
            previousCanvasGroup.interactable = true;
            previousCanvasGroup.blocksRaycasts = true;
        }

        previousPanel = null;
        previousCanvasGroup = null;
        hidePreviousPanel = false;
    }

    public void ChangeMasterVolume(float value)
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.SetMasterVolume(value);
    }

    public void ChangeBGMVolume(float value)
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.SetBGMVolume(value);
    }

    public void ChangeSFXVolume(float value)
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.SetSFXVolume(value);
    }
}
