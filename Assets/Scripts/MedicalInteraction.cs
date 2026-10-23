
using UnityEngine;
using Unity.Cinemachine;

public class MedicalInteraction : MonoBehaviour
{
    [Header("References")]
    public MissionManager missionManager;
    public MedicalManager medicalManager;
    public Transform titikMedis;
    public Transform claire;
    public PlayerController claireController;
    public PlayerCarry claireCarry;
    public GameObject medicalToolsAnchor;

    [Header("Interaction")]
    public float jarakInteraksi = 10f;

    [Header("Medical Camera")]
    public CinemachineCamera medicalCamera;
    public CinemachineCamera gameplayCamera;

    private bool modeMedisAktif;

    void Start()
    {
        if (gameplayCamera != null)
            gameplayCamera.Priority = 10;

        if (medicalCamera != null)
            medicalCamera.Priority = 0;

        if (medicalToolsAnchor != null)
            medicalToolsAnchor.SetActive(false);
    }

    void Update()
    {
        if (missionManager == null ||
            medicalManager == null ||
            claire == null ||
            titikMedis == null ||
            missionManager.currentPhase != MissionManager.MissionPhase.Medical)
        {
            return;
        }

        if (modeMedisAktif)
        {
            if (Input.GetKeyDown(KeyCode.Escape))
                AkhiriModeMedis();

            return;
        }

        bool dekat = Vector3.Distance(
            claire.position,
            titikMedis.position
        ) <= jarakInteraksi;

        if (dekat && Input.GetKeyDown(KeyCode.E))
        {
            modeMedisAktif = true;

            if (claireController != null)
                claireController.enabled = false;

            if (claireCarry != null)
                claireCarry.enabled = false;

            medicalManager.MulaiModeMedis();

            if (medicalCamera != null)
                medicalCamera.Priority = 30;

            if (medicalToolsAnchor != null)
                medicalToolsAnchor.SetActive(true);

            Debug.Log("Mode medis aktif. Gerakan Claire dikunci.");
        }
    }

    public void AkhiriModeMedis()
    {
        modeMedisAktif = false;

        if (medicalCamera != null)
            medicalCamera.Priority = 0;

        if (claireController != null)
            claireController.enabled = true;

        if (claireCarry != null)
            claireCarry.enabled = true;

        if (medicalManager != null)
            medicalManager.AkhiriModeMedis();

        if (medicalToolsAnchor != null)
            medicalToolsAnchor.SetActive(false);

        Debug.Log("Kembali dari mode medis.");
    }
}
