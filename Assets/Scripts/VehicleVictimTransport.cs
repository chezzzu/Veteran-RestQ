using UnityEngine;

public class VehicleVictimTransport : MonoBehaviour
{
    [Header("Vehicle")]
    public Transform titikMuatKorban;
    public float jarakInteraksi = 2f;
    public ZonaPenurunan zonaPenurunan;

    [Header("Mission")]
    public MissionManager missionManager;

    [Header("Player")]
    public PlayerCarry playerCarry;

    [Header("UI")]
    public InteractPromptUI interactPromptUI;

    private Victim korban;
    private bool korbanSudahDimuat;

    void Update()
    {
        if (missionManager == null ||
            playerCarry == null ||
            missionManager.currentPhase != MissionManager.MissionPhase.Transport)
        {
            SembunyikanPrompt();
            return;
        }

        PerbaruiPrompt();

        if (Input.GetKeyDown(KeyCode.F) && ElliotDiBelakangVan())
        {
            if (korbanSudahDimuat)
                CobaKeluarkanKorban();
            else
                CobaMuatKorban();
        }
    }

    
    void PerbaruiPrompt()
    {
        if (interactPromptUI == null)
            return;

        if (!ElliotDiBelakangVan())
        {
            SembunyikanPrompt();
            return;
        }

        if (korbanSudahDimuat)
        {
            if (zonaPenurunan != null && zonaPenurunan.VanDiZona())
            {
                interactPromptUI.ShowPrompt(
                    this,
                    "Keluarkan Korban dari Van",
                    "F",
                    30
                );
            }
            else
            {
                interactPromptUI.ShowPrompt(
                    this,
                    "Bawa Van ke Zona Penurunan",
                    "F",
                    30
                );
            }

            return;
        }

        if (playerCarry.SedangMembawaKorban())
        {
            interactPromptUI.ShowPrompt(
                this,
                "Masukkan Korban ke Van",
                "F",
                30
            );
        }
        else
        {
            SembunyikanPrompt();
        }
    }


    bool ElliotDiBelakangVan()
    {
        if (titikMuatKorban == null || playerCarry == null)
            return false;

        return Vector3.Distance(
            playerCarry.transform.position,
            titikMuatKorban.position
        ) <= jarakInteraksi;
    }

    void CobaMuatKorban()
    {
        if (!ElliotDiBelakangVan())
            return;

        Victim victim = playerCarry.AmbilKorbanUntukVan();

        if (victim == null)
            return;

        korban = victim;
        korbanSudahDimuat = true;
        korban.gameObject.SetActive(false);
        missionManager.SelesaikanMuatKorban();

        Debug.Log("Korban berhasil dimuat ke van.");
    }

    void CobaKeluarkanKorban()
    {
        if (korban == null)
            return;

        if (zonaPenurunan == null || !zonaPenurunan.VanDiZona())
        {
            Debug.Log("Van belum berada di ZonaPenurunan.");
            return;
        }

        if (!ElliotDiBelakangVan())
        {
            Debug.Log("Elliot harus berdiri di belakang van.");
            return;
        }

        if (playerCarry.TerimaKorbanDariVan(korban))
        {
            korban = null;
            korbanSudahDimuat = false;

            Debug.Log("Korban berhasil dikeluarkan dari van.");
        }
    }

    void SembunyikanPrompt()
    {
        if (interactPromptUI != null)
            interactPromptUI.HidePrompt(this);
    }

    void OnDisable()
    {
        SembunyikanPrompt();
    }

    void OnDrawGizmosSelected()
    {
        if (titikMuatKorban == null)
            return;

        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(
            titikMuatKorban.position,
            jarakInteraksi
        );
    }
}
