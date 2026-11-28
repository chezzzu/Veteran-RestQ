
using UnityEngine;
using Unity.Cinemachine;

public class CharacterSwitcher : MonoBehaviour
{
    [Header("Characters")]
    public GameObject arthur;
    public GameObject elliot;
    public GameObject claire;

    [Header("Character Controllers")]
    public PlayerController arthurController;
    public PlayerController elliotController;
    public PlayerController claireController;

    [Header("Character Carry")]
    public PlayerCarry arthurCarry;
    public PlayerCarry elliotCarry;
    public PlayerCarry claireCarry;

    [Header("Camera")]
    public CinemachineCamera followCamera;
    public Transform arthurCameraTarget;
    public Transform elliotCameraTarget;
    public Transform claireCameraTarget;

    [Header("Vehicle")]
    public VehicleInteraction vehicleInteraction;

    void Start()
    {
        GantiKeArthur();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F9))
            GantiKeArthur();

        if (Input.GetKeyDown(KeyCode.F10))
            GantiKeElliot();

        if (Input.GetKeyDown(KeyCode.F11))
            GantiKeClaire();
    }

    public void GantiKeArthur()
    {
        AktifkanKarakter(arthur);
    }

    public void GantiKeElliot()
    {
        AktifkanKarakter(elliot);
    }

    public void GantiKeClaire()
    {
        AktifkanKarakter(claire);
    }

    void AktifkanKarakter(GameObject karakter)
    {
        if (karakter == null)
        {
            Debug.LogWarning("Karakter belum diatur di CharacterSwitcher!");
            return;
        }

        AturKarakter(arthur, arthurController, arthurCarry, karakter);
        AturKarakter(elliot, elliotController, elliotCarry, karakter);
        AturKarakter(claire, claireController, claireCarry, karakter);

        Transform target = null;

        if (karakter == arthur)
            target = arthurCameraTarget;
        else if (karakter == elliot)
            target = elliotCameraTarget;
        else if (karakter == claire)
            target = claireCameraTarget;

        if (followCamera != null && target != null)
        {
            followCamera.Follow = target;
            followCamera.LookAt = target;
        }

        if (vehicleInteraction != null && karakter != claire)
            vehicleInteraction.GantiPlayer(karakter);

        Debug.Log("Karakter aktif: " + karakter.name);
    }

    void AturKarakter(
        GameObject objek,
        PlayerController controller,
        PlayerCarry carry,
        GameObject karakterAktif)
    {
        bool aktif = objek == karakterAktif;

        if (objek != null)
            objek.SetActive(aktif);

        if (controller != null)
            controller.enabled = aktif;

        if (carry != null)
            carry.enabled = aktif;
    }

    public Transform ActiveCharacter
    {
        get
        {
            if (arthur != null && arthur.activeSelf)
                return arthur.transform;

            if (elliot != null && elliot.activeSelf)
                return elliot.transform;

            if (claire != null && claire.activeSelf)
                return claire.transform;

            return null;
        }
    }
}
