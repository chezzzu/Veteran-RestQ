
using UnityEngine;
using UnityEngine.Events;

public class MissionManager : MonoBehaviour
{
    public enum MissionPhase
    {
        Rescue,
        Transport,
        Medical,
        Complete
    }

    public enum TransportStep
    {
        PickupVictim,
        DeliverVictim
    }

    [Header("Mission")]
    public MissionPhase currentPhase = MissionPhase.Rescue;
    public TransportStep currentTransportStep = TransportStep.PickupVictim;

    [Header("Stage Settings")]
    public int currentStageID = 1;

    [Header("Mission Events")]
    public UnityEvent onRescueStarted;
    public UnityEvent onTransportStarted;
    public UnityEvent onMedicalStarted;
    public UnityEvent onMissionCompleted;

    [Header("References")]
    public CharacterSwitcher characterSwitcher;
    public MedicalManager medicalManager;
    public Transform korban;
    public Transform titikKorbanMedis;
    public CharacterSwitchTransition characterSwitchTransition;

    [Header("Testing")]
    public bool enableTestingShortcuts = true;

    void Start()
    {
        MulaiFase(currentPhase);
    }

    void Update()
    {
        if (!enableTestingShortcuts)
            return;

        if (Input.GetKeyDown(KeyCode.F5))
            ResetMisi();

        if (Input.GetKeyDown(KeyCode.F6))
            MulaiFase(MissionPhase.Rescue);

        if (Input.GetKeyDown(KeyCode.F7))
            MulaiFase(MissionPhase.Transport);

        if (Input.GetKeyDown(KeyCode.F8))
            LangsungKeMedical();

        if (Input.GetKeyDown(KeyCode.F9))
            MulaiFase(MissionPhase.Complete);
    }

    public void SelesaikanRescue()
    {
        if (currentPhase != MissionPhase.Rescue)
            return;

        if (characterSwitchTransition != null)
            characterSwitchTransition.SwitchToElliot();

        MulaiFase(MissionPhase.Transport);
    }

    public void SelesaikanMuatKorban()
    {
        if (currentPhase != MissionPhase.Transport)
            return;

        if (currentTransportStep != TransportStep.PickupVictim)
            return;

        currentTransportStep = TransportStep.DeliverVictim;

        Debug.Log("Objective Transport: Antarkan korban ke Pos Medis.");
    }

    public void SelesaikanTransport()
    {
        if (currentPhase != MissionPhase.Transport)
            return;

        if (currentTransportStep != TransportStep.DeliverVictim)
            return;

        if (characterSwitchTransition != null)
            characterSwitchTransition.SwitchToClaire();

        MulaiFase(MissionPhase.Medical);
    }

    public void SelesaikanMedical()
    {
        if (currentPhase != MissionPhase.Medical)
            return;

        MulaiFase(MissionPhase.Complete);
    }

    public void MulaiFase(MissionPhase fase)
    {
        currentPhase = fase;

        switch (fase)
        {
            case MissionPhase.Rescue:
                Debug.Log("Fase Misi: Rescue");
                onRescueStarted?.Invoke();
                break;

            case MissionPhase.Transport:
                currentTransportStep = TransportStep.PickupVictim;
                Debug.Log("Fase Misi: Transport");
                onTransportStarted?.Invoke();
                break;

            case MissionPhase.Medical:
                Debug.Log("Fase Misi: Medical");
                onMedicalStarted?.Invoke();
                break;

            case MissionPhase.Complete:
                Debug.Log("Misi Stage " + currentStageID + " Selesai!");

                StageProgress.UnlockNextStage(currentStageID);

                onMissionCompleted?.Invoke();
                break;
        }
    }

    public void LangsungKeMedical()
    {
        if (korban == null ||
            titikKorbanMedis == null ||
            medicalManager == null ||
            characterSwitcher == null)
        {
            Debug.LogError("Referensi testing Medical belum lengkap di MissionManager.");
            return;
        }

        korban.SetParent(titikKorbanMedis);
        korban.localPosition = Vector3.zero;
        korban.localRotation = Quaternion.identity;

        Victim victim = korban.GetComponent<Victim>();

        if (victim != null)
            victim.sedangDibawa = false;

        Rigidbody rb = korban.GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true;
        }

        medicalManager.korbanSiapDirawat = true;

        characterSwitcher.GantiKeClaire();

        MulaiFase(MissionPhase.Medical);

        Debug.Log("Testing Medical siap: korban di kasur dan Claire aktif.");
    }

    public void ResetMisi()
    {
        if (medicalManager != null)
        {
            medicalManager.korbanSiapDirawat = false;
            medicalManager.AkhiriModeMedis();
        }

        MulaiFase(MissionPhase.Rescue);

        if (characterSwitcher != null)
            characterSwitcher.GantiKeArthur();
    }
}
