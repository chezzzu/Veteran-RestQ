
using UnityEngine;
using TMPro;

public class ObjectiveUI : MonoBehaviour
{
    [Header("References")]
    public MissionManager missionManager;
    public TMP_Text objectiveText;

    private MissionManager.MissionPhase faseTerakhir;

    void Start()
    {
        if (missionManager == null || objectiveText == null)
        {
            Debug.LogError("Referensi ObjectiveUI belum lengkap.");
            return;
        }

        UpdateObjective();
    }

    void Update()
    {
        if (missionManager == null || objectiveText == null)
            return;

        if (faseTerakhir != missionManager.currentPhase)
            UpdateObjective();
    }

    void UpdateObjective()
    {
        faseTerakhir = missionManager.currentPhase;

        switch (faseTerakhir)
        {
            case MissionManager.MissionPhase.Rescue:
                objectiveText.text = "Bawa korban ke zona evakuasi";
                break;

            case MissionManager.MissionPhase.Transport:
                objectiveText.text = "Antar korban ke pos medis";
                break;

            case MissionManager.MissionPhase.Medical:
                objectiveText.text = "Rawat korban hingga selesai";
                break;

            case MissionManager.MissionPhase.Complete:
                objectiveText.text = "Misi penyelamatan berhasil!";
                break;
        }

        Debug.Log("Objective diperbarui: " + objectiveText.text);
    }
}
