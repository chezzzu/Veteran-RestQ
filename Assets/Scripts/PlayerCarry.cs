using UnityEngine;

public class PlayerCarry : MonoBehaviour
{
    public Transform carryPoint;
    public float carryRange = 2f;
    public ZonaEvakuasi zonaEvakuasi;
    public MedicalManager medicalManager;

    private Victim korbanTerdekat;
    private Victim korbanDibawa;
    private Animator animator;

    void Start()
    {
        animator = GetComponentInChildren<Animator>();
    }

    void Update()
    {
        CariKorban();

        if (Input.GetKeyDown(KeyCode.E))
        {
            if (korbanDibawa == null)
            {
                AmbilKorban();
            }
            else
            {
                if (medicalManager != null &&
                    medicalManager.CobaLetakkanKorban(this))
                {
                    return;
                }

                LepasKorban();
            }
        }
    }

    void CariKorban()
    {
        Collider[] hit = Physics.OverlapSphere(
            transform.position,
            carryRange
        );

        korbanTerdekat = null;
        float jarakTerdekat = Mathf.Infinity;

        foreach (Collider col in hit)
        {
            Victim victim = col.GetComponentInParent<Victim>();

            if (victim != null && !victim.sedangDibawa)
            {
                float jarak = Vector3.Distance(
                    transform.position,
                    victim.transform.position
                );

                if (jarak < jarakTerdekat)
                {
                    jarakTerdekat = jarak;
                    korbanTerdekat = victim;
                }
            }
        }
    }

    void AmbilKorban()
    {
        if (korbanTerdekat == null || carryPoint == null)
            return;

        PasangKorban(korbanTerdekat);
    }

    void PasangKorban(Victim victim)
    {
        korbanDibawa = victim;
        korbanDibawa.sedangDibawa = true;

        Rigidbody rb = korbanDibawa.GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true;
        }

        korbanDibawa.gameObject.SetActive(true);
        korbanDibawa.transform.SetParent(carryPoint);
        korbanDibawa.transform.localPosition = Vector3.zero;
        korbanDibawa.transform.localRotation = Quaternion.identity;

        if (animator != null)
            animator.SetBool("IsCarrying", true);
    }

    public bool TerimaKorbanDariVan(Victim victim)
    {
        if (victim == null || korbanDibawa != null || carryPoint == null)
            return false;

        PasangKorban(victim);
        return true;
    }

    public Victim AmbilKorbanUntukVan()
    {
        if (korbanDibawa == null)
            return null;

        Victim victim = korbanDibawa;

        victim.transform.SetParent(null);
        victim.sedangDibawa = false;

        Rigidbody rb = victim.GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.isKinematic = true;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        if (animator != null)
            animator.SetBool("IsCarrying", false);

        korbanDibawa = null;

        return victim;
    }

    public Victim SerahkanKorbanKeKasur(Transform titikMedis)
    {
        if (korbanDibawa == null || titikMedis == null)
            return null;

        Victim victim = korbanDibawa;

        victim.transform.SetParent(titikMedis);
        victim.transform.localPosition = Vector3.zero;
        victim.transform.localRotation = Quaternion.identity;
        victim.sedangDibawa = false;

        Rigidbody rb = victim.GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true;
        }

        korbanDibawa = null;

        if (animator != null)
            animator.SetBool("IsCarrying", false);

        return victim;
    }

    void LepasKorban()
    {
        if (korbanDibawa == null)
            return;

        Victim victim = korbanDibawa;

        victim.transform.SetParent(null);
        victim.sedangDibawa = false;

        Rigidbody rb = victim.GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.isKinematic = false;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        if (animator != null)
            animator.SetBool("IsCarrying", false);

        if (zonaEvakuasi != null)
            zonaEvakuasi.CekKorban(victim);

        korbanDibawa = null;
    }

    
    public bool SedangMembawaKorban()
    {
        return korbanDibawa != null;
    }


    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, carryRange);
    }
}
