
using UnityEngine;

public class VehicleController : MonoBehaviour
{
    [Header("Wheels")]
    public WheelCollider frontLeftWheel;
    public WheelCollider frontRightWheel;
    public WheelCollider rearLeftWheel;
    public WheelCollider rearRightWheel;

    public Transform frontLeftMesh;
    public Transform frontRightMesh;
    public Transform rearLeftMesh;
    public Transform rearRightMesh;

    [Header("Vehicle Settings")]
    public float acceleration = 18f;
    public float maxSpeed = 18f;
    public float reverseSpeed = 8f;
    public float turnSpeed = 80f;
    public float centerOfMassHeight = -0.5f;

    [Header("Engine SFX")]
    public AudioSource engineAudioSource;

    private Rigidbody rb;
    private bool canDrive;
    private float moveInput;
    private float turnInput;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.centerOfMass = new Vector3(0f, centerOfMassHeight, 0f);
        rb.interpolation = RigidbodyInterpolation.Interpolate;
    }

    void Update()
    {
        if (canDrive && Input.GetKeyDown(KeyCode.R))
            FlipVehicle();

        if (canDrive && !IsUpsideDown())
        {
            moveInput = Input.GetAxisRaw("Vertical");
            turnInput = Input.GetAxisRaw("Horizontal");
        }
        else
        {
            moveInput = 0f;
            turnInput = 0f;
        }

        UpdateWheelMesh(frontLeftWheel, frontLeftMesh);
        UpdateWheelMesh(frontRightWheel, frontRightMesh);
        UpdateWheelMesh(rearLeftWheel, rearLeftMesh);
        UpdateWheelMesh(rearRightWheel, rearRightMesh);
    }

    void FixedUpdate()
    {
        if (rb == null) return;

        float forwardSpeed = Vector3.Dot(rb.linearVelocity, transform.forward);
        bool upsideDown = IsUpsideDown();

        if (canDrive && !upsideDown)
        {
            float targetSpeed = moveInput >= 0f
                ? moveInput * maxSpeed
                : moveInput * reverseSpeed;

            float speedDifference = targetSpeed - forwardSpeed;
            float accelerationStep = acceleration * Time.fixedDeltaTime;

            float newSpeed = Mathf.MoveTowards(
                forwardSpeed,
                targetSpeed,
                accelerationStep
            );

            Vector3 velocity = rb.linearVelocity;
            velocity += transform.forward * (newSpeed - forwardSpeed);
            rb.linearVelocity = velocity;

            if (Mathf.Abs(moveInput) > 0.01f)
            {
                float steeringFactor = Mathf.Clamp01(
                    Mathf.Abs(forwardSpeed) / 2f
                );

                float direction = forwardSpeed >= 0f ? 1f : -1f;
                float turn = turnInput * turnSpeed * steeringFactor
                    * direction * Time.fixedDeltaTime;

                Quaternion rotation = Quaternion.Euler(0f, turn, 0f);
                rb.MoveRotation(rb.rotation * rotation);
            }
        }

        frontLeftWheel.motorTorque = 0f;
        frontRightWheel.motorTorque = 0f;
        rearLeftWheel.motorTorque = 0f;
        rearRightWheel.motorTorque = 0f;

        frontLeftWheel.steerAngle = turnInput * 30f;
        frontRightWheel.steerAngle = turnInput * 30f;
    }

    bool IsUpsideDown()
    {
        return Vector3.Dot(transform.up, Vector3.up) < 0.2f;
    }

    void UpdateWheelMesh(WheelCollider wheel, Transform wheelMesh)
    {
        if (wheel == null || wheelMesh == null) return;

        wheel.GetWorldPose(out Vector3 position, out Quaternion rotation);
        wheelMesh.SetPositionAndRotation(position, rotation);
    }

    public void SetDriving(bool driving)
    {
        canDrive = driving;

        if (AudioManager.Instance != null && engineAudioSource != null)
        {
            if (driving)
            {
                AudioManager.Instance.PlayLoopSFX(
                    engineAudioSource,
                    AudioManager.Instance.carEngineSFX
                );
            }
            else
            {
                AudioManager.Instance.StopLoopSFX(engineAudioSource);
            }
        }

        if (!driving)
        {
            moveInput = 0f;
            turnInput = 0f;

            if (rb != null)
            {
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }

            if (frontLeftWheel != null)
                frontLeftWheel.brakeTorque = 10000f;

            if (frontRightWheel != null)
                frontRightWheel.brakeTorque = 10000f;

            if (rearLeftWheel != null)
                rearLeftWheel.brakeTorque = 10000f;

            if (rearRightWheel != null)
                rearRightWheel.brakeTorque = 10000f;
        }
        else
        {
            if (frontLeftWheel != null)
                frontLeftWheel.brakeTorque = 0f;

            if (frontRightWheel != null)
                frontRightWheel.brakeTorque = 0f;

            if (rearLeftWheel != null)
                rearLeftWheel.brakeTorque = 0f;

            if (rearRightWheel != null)
                rearRightWheel.brakeTorque = 0f;
        }
    }

    public void FlipVehicle()
    {
        if (rb == null || !canDrive) return;

        Vector3 angles = rb.rotation.eulerAngles;
        angles.x = 0f;
        angles.z = 0f;

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.position += Vector3.up * 0.5f;
        rb.rotation = Quaternion.Euler(angles);
    }
}
