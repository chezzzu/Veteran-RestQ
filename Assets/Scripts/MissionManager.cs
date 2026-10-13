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

    public MissionPhase currentPhase = MissionPhase.Rescue;

    public UnityEvent onRescueStarted;
    public UnityEvent onTransportStarted;
    public UnityEvent onMedicalStarted;
    public UnityEvent onMissionCompleted;

    void Start()
    {
        onRescueStarted?.Invoke();
        Debug.Log("Fase Misi: Rescue");
    }

    public void SelesaikanRescue()
    {
        if (currentPhase != MissionPhase.Rescue) return;

        currentPhase = MissionPhase.Transport;
        Debug.Log("Fase Misi: Transport");
        onTransportStarted?.Invoke();
    }

    public void SelesaikanTransport()
    {
        if (currentPhase != MissionPhase.Transport) return;

        currentPhase = MissionPhase.Medical;
        Debug.Log("Fase Misi: Medical");
        onMedicalStarted?.Invoke();
    }

    public void SelesaikanMedical()
    {
        if (currentPhase != MissionPhase.Medical) return;

        currentPhase = MissionPhase.Complete;
        Debug.Log("Misi Selesai!");
        onMissionCompleted?.Invoke();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F6))
            SelesaikanRescue();

        if (Input.GetKeyDown(KeyCode.F7))
            SelesaikanTransport();

        if (Input.GetKeyDown(KeyCode.F8))
            SelesaikanMedical();
    }
}
