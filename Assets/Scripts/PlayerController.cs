
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] float moveSpeed = 5f;
    [SerializeField] float rotationSpeed = 10f;

    [Header("Jump")]
    [SerializeField] float jumpHeight = 1.5f;

    [Header("Gravity")]
    [SerializeField] float gravity = -9.81f;

    [Header("Footstep SFX")]
    public AudioSource footstepsSource;

    CharacterController controller;
    Animator animator;
    Vector3 velocity;
    Camera mainCamera;

    public bool canMove = true;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponentInChildren<Animator>();
        mainCamera = Camera.main;
    }

    void Update()
    {
        if (!canMove || controller == null || !controller.enabled)
        {
            if (animator != null)
                animator.SetFloat("Speed", 0f);

            StopFootsteps();
            return;
        }

        Move();
    }

    void Move()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        Vector3 cameraForward = mainCamera.transform.forward;
        Vector3 cameraRight = mainCamera.transform.right;

        cameraForward.y = 0f;
        cameraRight.y = 0f;

        cameraForward.Normalize();
        cameraRight.Normalize();

        Vector3 movement =
            cameraForward * vertical +
            cameraRight * horizontal;

        movement = Vector3.ClampMagnitude(movement, 1f);

        if (controller.isGrounded)
        {
            if (velocity.y < 0f)
                velocity.y = -2f;

            if (Input.GetKeyDown(KeyCode.Space))
                velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        velocity.y += gravity * Time.deltaTime;

        Vector3 finalMovement = movement * moveSpeed;
        finalMovement.y = velocity.y;

        controller.Move(finalMovement * Time.deltaTime);

        UpdateFootsteps();

        if (movement.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(movement);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
        }

        if (animator != null)
            animator.SetFloat("Speed", movement.magnitude);
    }

    void UpdateFootsteps()
    {
        if (footstepsSource == null || AudioManager.Instance == null)
            return;

        Vector3 horizontalVelocity = controller.velocity;
        horizontalVelocity.y = 0f;

        bool sedangBerjalan =
            controller.isGrounded &&
            horizontalVelocity.sqrMagnitude > 0.04f;

        if (sedangBerjalan)
        {
            AudioManager.Instance.PlayLoopSFX(
                footstepsSource,
                AudioManager.Instance.footstepsSFX
            );
        }
        else
        {
            StopFootsteps();
        }
    }

    void StopFootsteps()
    {
        if (footstepsSource != null && AudioManager.Instance != null)
            AudioManager.Instance.StopLoopSFX(footstepsSource);
    }

    void OnDisable()
    {
        StopFootsteps();

        if (animator != null)
            animator.SetFloat("Speed", 0f);

        velocity = Vector3.zero;
    }
}
