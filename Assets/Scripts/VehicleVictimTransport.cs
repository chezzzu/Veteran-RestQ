using UnityEngine;

public class VehicleVictimTransport : MonoBehaviour
{
    public Transform titikMuatKorban;
    public float jarakInteraksi = 2f;
    public MissionManager missionManager;
    public PlayerCarry playerCarry;
    public ZonaPenurunan zonaPenurunan;

    private Victim korban;
    private bool korbanSudahDimuat;

    void Update()
    {
        if (missionManager == null || playerCarry == null)
            return;

        if (missionManager.currentPhase !=
            MissionManager.MissionPhase.Transport)
            return;

        if (Input.GetKeyDown(KeyCode.F))
        {
            if (korbanSudahDimuat)
                CobaKeluarkanKorban();
            else
                CobaMuatKorban();
        }
    }

    bool ElliotDiBelakangVan()
    {
        if (titikMuatKorban == null)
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
        {
            Debug.Log("Elliot belum membawa korban!");
            return;
        }

        korban = victim;
        korbanSudahDimuat = true;
        korban.gameObject.SetActive(false);

        Debug.Log("Korban berhasil dimuat ke van!");
    }

    void CobaKeluarkanKorban()
    {
        if (korban == null)
            return;

        if (zonaPenurunan == null || !zonaPenurunan.VanDiZona())
        {
            Debug.Log("Van belum berada di ZonaPenurunan!");
            return;
        }

        if (!ElliotDiBelakangVan())
        {
            Debug.Log("Elliot harus berdiri di belakang van!");
            return;
        }

        if (playerCarry.TerimaKorbanDariVan(korban))
        {
            korban = null;
            korbanSudahDimuat = false;

            Debug.Log("Korban berhasil dikeluarkan dan digendong Elliot!");
        }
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
