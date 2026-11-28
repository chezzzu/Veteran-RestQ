
using UnityEngine;
using UnityEngine.SceneManagement;

public class MissionCompleteUI : MonoBehaviour
{
    public GameObject missionCompletePanel;

    void Start()
    {
        Time.timeScale = 1f;

        if (missionCompletePanel != null)
            missionCompletePanel.SetActive(false);
    }

    public void TampilkanMissionComplete()
    {
        if (missionCompletePanel != null)
        {
            missionCompletePanel.SetActive(true);

            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayStageCompleteSFX();
        }

        Time.timeScale = 0f;

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayStageCompleteBGM();
    }

    public void ReplayStage()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
