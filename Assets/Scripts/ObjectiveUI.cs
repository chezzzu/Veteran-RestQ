
using UnityEngine;
using TMPro;

public class ObjectiveUI : MonoBehaviour
{
    [Header("References")]
    public MissionManager missionManager;
    public TMP_Text objectiveText;
    public AutoScrollObjective autoScrollObjective;

    private MissionManager.MissionPhase faseTerakhir;
    private MissionManager.TransportStep transportStepTerakhir;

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

        if (faseTerakhir != missionManager.currentPhase ||
            transportStepTerakhir != missionManager.currentTransportStep)
        {
            UpdateObjective();
        }
    }

    void UpdateObjective()
    {
        faseTerakhir = missionManager.currentPhase;
        transportStepTerakhir = missionManager.currentTransportStep;

        switch (faseTerakhir)
        {
            case MissionManager.MissionPhase.Rescue:
                objectiveText.text = "Selamatkan korban dan bawa ke Zona Evakuasi";
                break;

            case MissionManager.MissionPhase.Transport:
                switch (transportStepTerakhir)
                {
                    case MissionManager.TransportStep.PickupVictim:
                        objectiveText.text = "Jemput korban di Zona Evakuasi dan masukkan ke kendaraan";
                        break;

                    case MissionManager.TransportStep.DeliverVictim:
                        objectiveText.text = "Antarkan korban ke Pos Medis Dan Letakkan Korban di Kasur Medis";
                        break;
                }
                break;

            case MissionManager.MissionPhase.Medical:
                objectiveText.text = "Lakukan pertolongan medis kepada korban";
                break;

            case MissionManager.MissionPhase.Complete:
                objectiveText.text = "Misi penyelamatan berhasil!";
                break;
        }

        if (autoScrollObjective != null)
            autoScrollObjective.UpdateScroll();

        Debug.Log("Objective diperbarui: " + objectiveText.text);
    }
}
