
using UnityEngine;

public class MedicalToolDrag : MonoBehaviour
{
    public enum JenisAlat
    {
        Alkohol = 0,
        KainKasa = 1,
        Bandage = 2
    }

    public JenisAlat jenisAlat;
    public Camera mainCamera;
    public MedicalManager medicalManager;
    public Collider colliderKorban;
    public LayerMask layerAlat = 0;

    private bool sedangDrag;
    private Vector3 posisiAwal;
    private Quaternion rotasiAwal;
    private Plane bidangDrag;
    private Collider colliderAlat;

    void Start()
    {
        posisiAwal = transform.localPosition;
        rotasiAwal = transform.localRotation;
        colliderAlat = GetComponent<Collider>();

        if (mainCamera == null)
            mainCamera = Camera.main;

        if (layerAlat.value == 0)
            layerAlat = LayerMask.GetMask("MedicalItem");
    }

    void Update()
    {
        if (mainCamera == null || medicalManager == null)
            return;

        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);

            if (Physics.Raycast(ray, out RaycastHit hit, 100f, layerAlat))
            {
                MedicalToolDrag alat =
                    hit.collider.GetComponentInParent<MedicalToolDrag>();

                if (alat == this)
                {
                    sedangDrag = true;
                    bidangDrag = new Plane(
                        mainCamera.transform.forward,
                        transform.position
                    );
                }
            }
        }

        if (sedangDrag && Input.GetMouseButton(0))
        {
            Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);

            if (bidangDrag.Raycast(ray, out float jarak))
                transform.position = ray.GetPoint(jarak);
        }

        if (sedangDrag && Input.GetMouseButtonUp(0))
        {
            sedangDrag = false;

            bool mengenaiKorban =
                colliderAlat != null &&
                colliderKorban != null &&
                colliderAlat.bounds.Intersects(colliderKorban.bounds);

            if (mengenaiKorban &&
                medicalManager.ProsesTindakanMedis((int)jenisAlat))
            {

                gameObject.SetActive(false);
                return;
            }

            Debug.Log("Mengenai korban: " + mengenaiKorban);
            Debug.Log("Jenis alat: " + jenisAlat);

            transform.localPosition = posisiAwal;
            transform.localRotation = rotasiAwal;
        }
    }

    void PlayMedicalSFX()
    {
        if (AudioManager.Instance == null)
            return;

        switch (jenisAlat)
        {
            case JenisAlat.Alkohol:
                AudioManager.Instance.PlaySFX(
                    AudioManager.Instance.alcoholSFX
                );
                break;

            case JenisAlat.KainKasa:
                AudioManager.Instance.PlaySFX(
                    AudioManager.Instance.gauzeSFX
                );
                break;

            case JenisAlat.Bandage:
                AudioManager.Instance.PlaySFX(
                    AudioManager.Instance.bandageSFX
                );
                break;
        }
    }
}
