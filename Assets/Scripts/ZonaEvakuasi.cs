using UnityEngine;

public class ZonaEvakuasi : MonoBehaviour
{
    public MissionManager missionManager;

    private bool rescueSelesai;

    public bool CekKorban(Victim victim)
    {
        if (victim == null || rescueSelesai)
            return false;

        if (victim.sudahDievakuasi)
            return false;

        Collider zonaCollider = GetComponent<Collider>();
        Collider korbanCollider = victim.GetComponent<Collider>();

        if (zonaCollider == null || korbanCollider == null)
            return false;

        Debug.Log("Korban di-drop!");

        if (zonaCollider.bounds.Intersects(korbanCollider.bounds))
        {
            victim.sudahDievakuasi = true;
            rescueSelesai = true;

            Debug.Log("Korban berhasil dievakuasi!");

            if (missionManager != null)
                missionManager.SelesaikanRescue();

            return true;
        }

        Debug.Log("Korban di-drop di luar zona.");
        return false;
    }
}
