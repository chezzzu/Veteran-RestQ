using UnityEngine;
using Unity.Cinemachine;

public class CharacterSwitcher : MonoBehaviour
{
    [Header("Characters")]
    public GameObject arthur;
    public GameObject elliot;

    [Header("Character Controllers")]
    public PlayerController arthurController;
    public PlayerController elliotController;

    public PlayerCarry arthurCarry;
    public PlayerCarry elliotCarry;

    [Header("Camera")]
    public CinemachineCamera followCamera;
    public Transform arthurCameraTarget;
    public Transform elliotCameraTarget;

    public VehicleInteraction vehicleInteraction;

    void Start()
    {
        GantiKeArthur();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F9))
        {
            GantiKeArthur();
        }

        if (Input.GetKeyDown(KeyCode.F10))
        {
            GantiKeElliot();
        }
    }

    public void GantiKeArthur()
    {
        AktifkanKarakter(true);
    }

    public void GantiKeElliot()
    {
        AktifkanKarakter(false);
    }

    void AktifkanKarakter(bool gunakanArthur)
    {
        if (arthurController != null)
            arthurController.enabled = gunakanArthur;

        if (arthurCarry != null)
            arthurCarry.enabled = gunakanArthur;

        if (elliotController != null)
            elliotController.enabled = !gunakanArthur;

        if (elliotCarry != null)
            elliotCarry.enabled = !gunakanArthur;

        if (followCamera != null)
        {
            Transform target = gunakanArthur
                ? arthurCameraTarget
                : elliotCameraTarget;

            if (target != null)
            {
                followCamera.Follow = target;
                followCamera.LookAt = target;
            }
        }

        if (vehicleInteraction != null)
        {
            vehicleInteraction.GantiPlayer(
                gunakanArthur ? arthur : elliot
            );
        }

        Debug.Log(
            gunakanArthur
                ? "Karakter aktif: Arthur"
                : "Karakter aktif: Elliot"
        );
    }
}
