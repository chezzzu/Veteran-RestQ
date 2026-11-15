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

    CharacterController controller;
    Animator animator;
    Vector3 velocity;
    Camera mainCamera;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponentInChildren<Animator>();
        mainCamera = Camera.main;
    }

    public bool canMove = true;

    void Update()
    {
        if (!canMove || controller == null || !controller.enabled)
        {
            if (animator != null)
                animator.SetFloat("Speed", 0f);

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

    void OnDisable()
    {
        if (animator != null)
        {
            animator.SetFloat("Speed", 0f);
        }

        velocity = Vector3.zero;
    }
}
