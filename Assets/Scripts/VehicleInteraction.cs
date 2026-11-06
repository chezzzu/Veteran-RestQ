using UnityEngine;
using Unity.Cinemachine;

public class VehicleInteraction : MonoBehaviour
{
    [Header("Vehicle")]
    public Transform seatPoint;
    public Transform exitPoint;
    public CinemachineCamera cinemachineCamera;
    public Transform vehicleCameraTarget;
    public VehicleController vehicleController;

    [Header("Player")]
    public GameObject player;
    public Transform playerCameraTarget;

    [Header("Interaction UI")]
    public InteractPromptUI interactPromptUI;

    private bool playerNearby;
    private bool insideVehicle;

    private PlayerController playerController;
    private CharacterController characterController;
    private Animator animator;
    private PlayerCarry playerCarry;

    void Start()
    {
        SetPlayer(player);
    }

    void Update()
    {
        PerbaruiPrompt();

        if (playerNearby && Input.GetKeyDown(KeyCode.E))
        {
            if (insideVehicle)
                ExitVehicle();
            else
                EnterVehicle();
        }

        if (insideVehicle && player != null && seatPoint != null)
        {
            player.transform.SetPositionAndRotation(
                seatPoint.position,
                seatPoint.rotation
            );
        }
    }

   
    void PerbaruiPrompt()
    {
        if (interactPromptUI == null)
            return;

        if (insideVehicle)
        {
            interactPromptUI.ShowPrompt(
                this,
                "Keluar dari Van",
                "E",
                10
            );

            return;
        }

        if (playerNearby)
        {
            if (playerCarry != null && playerCarry.SedangMembawaKorban())
            {
                interactPromptUI.HidePrompt(this);
                return;
            }

            interactPromptUI.ShowPrompt(
                this,
                "Masuk ke Van",
                "E",
                10
            );

            return;
        }

        interactPromptUI.HidePrompt(this);
    }


    public void GantiPlayer(GameObject karakterBaru)
    {
        if (insideVehicle)
            ExitVehicle();

        SembunyikanPrompt();
        playerNearby = false;
        SetPlayer(karakterBaru);
    }

    void SetPlayer(GameObject karakter)
    {
        player = karakter;

        playerController = null;
        characterController = null;
        animator = null;
        playerCarry = null;
        playerCameraTarget = null;

        if (player == null)
            return;

        playerController = player.GetComponent<PlayerController>();
        characterController = player.GetComponent<CharacterController>();
        playerCarry = player.GetComponent<PlayerCarry>();
        animator = player.GetComponentInChildren<Animator>();

        Transform[] semuaTransform =
            player.GetComponentsInChildren<Transform>(true);

        foreach (Transform t in semuaTransform)
        {
            if (t.name == "mixamorig:Head")
            {
                playerCameraTarget = t;
                break;
            }
        }
    }

    void AturTargetKamera(Transform target)
    {
        if (cinemachineCamera == null || target == null)
            return;

        cinemachineCamera.Target.TrackingTarget = target;
        cinemachineCamera.Target.LookAtTarget = target;
    }

    void EnterVehicle()
    {
        if (player == null || seatPoint == null)
            return;

        if (playerCarry != null && playerCarry.SedangMembawaKorban())
        {
            Debug.Log("Masukkan korban ke van terlebih dahulu.");
            return;
        }

        insideVehicle = true;
        SembunyikanPrompt();

        if (playerController != null)
            playerController.enabled = false;

        if (characterController != null)
            characterController.enabled = false;

        if (animator != null)
            animator.enabled = false;

        player.transform.SetParent(null);
        player.transform.SetPositionAndRotation(
            seatPoint.position,
            seatPoint.rotation
        );
        player.transform.SetParent(seatPoint, true);

        AturTargetKamera(vehicleCameraTarget);

        if (vehicleController != null)
            vehicleController.SetDriving(true);

        Debug.Log("Kamera mengikuti van.");
    }

    void ExitVehicle()
    {
        if (player == null || exitPoint == null)
            return;

        player.transform.SetParent(null);

        if (characterController != null)
            characterController.enabled = false;

        player.transform.SetPositionAndRotation(
            exitPoint.position,
            exitPoint.rotation
        );

        insideVehicle = false;
        playerNearby = false;

        if (animator != null)
            animator.enabled = true;

        if (characterController != null)
            characterController.enabled = true;

        if (playerController != null)
            playerController.enabled = true;

        AturTargetKamera(playerCameraTarget);

        if (vehicleController != null)
            vehicleController.SetDriving(false);

        Debug.Log(
            playerCameraTarget != null
                ? "Kamera kembali mengikuti " + player.name
                : "Target kepala pemain tidak ditemukan."
        );
    }

    void OnTriggerEnter(Collider other)
    {
        if (player == null || insideVehicle)
            return;

        if (other.gameObject == player ||
            other.transform.IsChildOf(player.transform))
        {
            playerNearby = true;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (player == null || insideVehicle)
            return;

        if (other.gameObject == player ||
            other.transform.IsChildOf(player.transform))
        {
            playerNearby = false;
            SembunyikanPrompt();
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
}
