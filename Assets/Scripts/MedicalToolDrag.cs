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
    public Collider areaLuka;
    public LayerMask layerAlat = 0;

    private bool sedangDrag;
    private Vector3 posisiAwal;
    private Quaternion rotasiAwal;
    private Plane bidangDrag;

    void Start()
    {
        posisiAwal = transform.localPosition;
        rotasiAwal = transform.localRotation;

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
                MedicalToolDrag alat = hit.collider.GetComponentInParent<MedicalToolDrag>();

                if (alat == this)
                {
                    sedangDrag = true;
                    bidangDrag = new Plane(mainCamera.transform.forward, transform.position);
                    Debug.Log("Alat diklik: " + gameObject.name);
                }
            }
            else
            {
                Debug.Log("Raycast tidak mengenai alat medis");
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

            bool mengenaiLuka = false;

            if (areaLuka != null)
            {
                Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);

                if (Physics.Raycast(ray, out RaycastHit hit, 100f))
                    mengenaiLuka = hit.collider == areaLuka;
            }

            if (mengenaiLuka && medicalManager.ProsesTindakanMedis((int)jenisAlat))
            {
                gameObject.SetActive(false);
                return;
            }

            transform.localPosition = posisiAwal;
            transform.localRotation = rotasiAwal;
        }
    }
}
