
using System.Collections;
using UnityEngine;

public class MedicalManager : MonoBehaviour
{
    [Header("References")]
    public MissionManager missionManager;
    public Transform titikKorbanMedis;
    public GameObject medicalPanel;
    public Transform claire;

    [Header("Interaction")]
    public float jarakInteraksi = 10f;

    [Header("Medical State")]
    public bool korbanSiapDirawat;

    private bool modeMedisAktif;
    private bool tindakanSedangDiputar;
    private int tahapPerawatan;

    void Start()
    {
        if (medicalPanel != null)
            medicalPanel.SetActive(false);
    }

    void Update()
    {
        if (missionManager == null ||
            missionManager.currentPhase != MissionManager.MissionPhase.Medical ||
            !korbanSiapDirawat ||
            !modeMedisAktif ||
            claire == null ||
            titikKorbanMedis == null)
        {
            return;
        }

        float jarak = Vector3.Distance(
            claire.position,
            titikKorbanMedis.position
        );

        if (jarak <= jarakInteraksi)
            BukaUI();
        else
            TutupUI();
    }

    public void MulaiModeMedis()
    {
        if (missionManager == null ||
            missionManager.currentPhase != MissionManager.MissionPhase.Medical ||
            !korbanSiapDirawat)
        {
            Debug.LogWarning("Mode medis belum dapat dimulai.");
            return;
        }

        modeMedisAktif = true;
        Debug.Log("Mode medis aktif. Claire siap merawat korban.");
    }

    public void AkhiriModeMedis()
    {
        modeMedisAktif = false;
        TutupUI();

        Debug.Log("Mode medis berakhir.");
    }

    public bool CobaLetakkanKorban(PlayerCarry playerCarry)
    {
        if (missionManager == null ||
            missionManager.currentPhase != MissionManager.MissionPhase.Transport)
        {
            return false;
        }

        if (playerCarry == null || titikKorbanMedis == null)
            return false;

        if (Vector3.Distance(
            playerCarry.transform.position,
            titikKorbanMedis.position
        ) > jarakInteraksi)
        {
            return false;
        }

        Victim victim = playerCarry.SerahkanKorbanKeKasur(
            titikKorbanMedis
        );

        if (victim == null)
            return false;

        korbanSiapDirawat = true;
        tahapPerawatan = 0;
        modeMedisAktif = false;
        tindakanSedangDiputar = false;

        Debug.Log("Korban berhasil diletakkan di kasur medis.");

        missionManager.SelesaikanTransport();

        return true;
    }

    public bool ProsesTindakanMedis(int jenisTindakan)
    {
        if (!BolehMerawat())
            return false;

        if (jenisTindakan != tahapPerawatan)
        {
            Debug.Log("Urutan tindakan medis belum benar.");
            return false;
        }

        tahapPerawatan++;

        AudioClip clip = AmbilSFXMedis(jenisTindakan);

        tindakanSedangDiputar = true;

        if (tahapPerawatan == 1)
            Debug.Log("Luka berhasil dibersihkan.");
        else if (tahapPerawatan == 2)
            Debug.Log("Kasa berhasil dipasang.");

        StartCoroutine(TungguSFXMedis(clip));

        return true;
    }

    AudioClip AmbilSFXMedis(int jenisTindakan)
    {
        if (AudioManager.Instance == null)
            return null;

        switch (jenisTindakan)
        {
            case 0:
                return AudioManager.Instance.alcoholSFX;

            case 1:
                return AudioManager.Instance.gauzeSFX;

            case 2:
                return AudioManager.Instance.bandageSFX;

            default:
                return null;
        }
    }

    IEnumerator TungguSFXMedis(AudioClip clip)
    {
        if (clip != null && AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySFX(clip);

            yield return new WaitForSecondsRealtime(clip.length);
        }

        tindakanSedangDiputar = false;

        if (tahapPerawatan == 3)
        {
            Debug.Log("Perawatan medis selesai.");

            modeMedisAktif = false;
            TutupUI();

            missionManager.SelesaikanMedical();
        }
    }

    bool BolehMerawat()
    {
        return missionManager != null &&
               missionManager.currentPhase == MissionManager.MissionPhase.Medical &&
               korbanSiapDirawat &&
               modeMedisAktif &&
               !tindakanSedangDiputar;
    }

    void BukaUI()
    {
        if (medicalPanel != null)
            medicalPanel.SetActive(true);
    }

    void TutupUI()
    {
        if (medicalPanel != null)
            medicalPanel.SetActive(false);
    }
}
