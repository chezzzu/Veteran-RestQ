
using System.Collections;
using UnityEngine;

public class PlayerCarry : MonoBehaviour
{
    [Header("Carry")]
    public Transform carryPoint;
    public float carryRange = 2f;
    public ZonaEvakuasi zonaEvakuasi;
    public MedicalManager medicalManager;

    [Header("Drop Settings")]
    public float jarakLepasKorban = 5f;

    [Header("Interaction UI")]
    public InteractPromptUI interactPromptUI;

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
        UpdatePrompt();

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

            if (victim != null &&
                !victim.sedangDibawa &&
                !victim.sudahDievakuasi)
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

    void UpdatePrompt()
    {
        if (interactPromptUI == null)
            return;

        MissionManager mission = medicalManager != null
            ? medicalManager.missionManager
            : null;

        bool faseTransport = mission != null &&
            mission.currentPhase == MissionManager.MissionPhase.Transport;

        if (korbanDibawa != null)
        {
            if (faseTransport &&
                medicalManager != null &&
                medicalManager.titikKorbanMedis != null &&
                Vector3.Distance(
                    transform.position,
                    medicalManager.titikKorbanMedis.position
                ) <= medicalManager.jarakInteraksi)
            {
                interactPromptUI.ShowPrompt(
                    this,
                    "Letakkan Korban di Kasur",
                    "E",
                    20
                );

                return;
            }

            if (!faseTransport &&
                zonaEvakuasi != null &&
                zonaEvakuasi.isActiveAndEnabled)
            {
                Collider zonaCollider = zonaEvakuasi.GetComponent<Collider>();

                if (zonaCollider != null &&
                    zonaCollider.bounds.Contains(transform.position))
                {
                    interactPromptUI.ShowPrompt(
                        this,
                        "Letakkan Korban",
                        "E",
                        15
                    );

                    return;
                }
            }

            interactPromptUI.HidePrompt(this);
            return;
        }

        if (korbanTerdekat != null)
        {
            interactPromptUI.ShowPrompt(
                this,
                "Angkat Korban",
                "E",
                5
            );
        }
        else
        {
            interactPromptUI.HidePrompt(this);
        }
    }

    void AmbilKorban()
    {
        if (korbanTerdekat == null || carryPoint == null)
            return;

        PasangKorban(korbanTerdekat);
    }

    void AturColliderKorban(Victim victim, bool aktif)
    {
        Collider[] colliders =
            victim.GetComponentsInChildren<Collider>(true);

        foreach (Collider col in colliders)
        {
            col.enabled = aktif;
        }
    }

    void PlayCarrySFX()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySFX(
                AudioManager.Instance.victimCarrySFX
            );
        }
    }

    void PasangKorban(Victim victim)
    {
        if (victim == null || victim.sudahDievakuasi)
            return;

        korbanDibawa = victim;
        korbanDibawa.sedangDibawa = true;

        Rigidbody rb = korbanDibawa.GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true;
        }

        AturColliderKorban(victim, false);

        korbanDibawa.gameObject.SetActive(true);
        korbanDibawa.SetCarried(true);

        korbanDibawa.transform.SetParent(carryPoint);
        korbanDibawa.transform.localPosition = Vector3.zero;
        korbanDibawa.transform.localRotation = Quaternion.identity;

        if (animator != null)
            animator.SetBool("IsCarrying", true);

        if (interactPromptUI != null)
            interactPromptUI.HidePrompt(this);

        PlayCarrySFX();
    }

    public bool TerimaKorbanDariVan(Victim victim)
    {
        if (victim == null ||
            victim.sudahDievakuasi ||
            korbanDibawa != null ||
            carryPoint == null)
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
        victim.SetCarried(false);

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

        PlayCarrySFX();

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

        victim.SetOnBed();

        Rigidbody rb = victim.GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true;
        }

        AturColliderKorban(victim, true);

        korbanDibawa = null;

        if (animator != null)
            animator.SetBool("IsCarrying", false);

        PlayCarrySFX();

        return victim;
    }

    void LepasKorban()
    {
        if (korbanDibawa == null)
            return;

        Victim victim = korbanDibawa;

        Vector3 posisiJatuh = transform.position +
            transform.forward * jarakLepasKorban;

        posisiJatuh.y = victim.transform.position.y;

        victim.transform.SetParent(null);
        victim.transform.position = posisiJatuh;

        victim.sedangDibawa = false;
        victim.SetCarried(false);
        AturColliderKorban(victim, true);

        Rigidbody rb = victim.GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.isKinematic = false;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        if (animator != null)
            animator.SetBool("IsCarrying", false);

        korbanDibawa = null;

        PlayCarrySFX();

        if (zonaEvakuasi != null)
            zonaEvakuasi.CekKorban(victim);
    }

    public bool SedangMembawaKorban()
    {
        return korbanDibawa != null;
    }

    void OnDisable()
    {
        if (interactPromptUI != null)
            interactPromptUI.HidePrompt(this);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, carryRange);
    }
}
